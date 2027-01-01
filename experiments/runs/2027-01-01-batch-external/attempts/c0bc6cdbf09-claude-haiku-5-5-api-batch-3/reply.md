FILE: UserArea.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "UserArea", schema = "{{schema}}")
public class UserArea {
    @Id
    private String UserAreaCode;
    private String Name;
    @OneToMany(mappedBy = "UserArea")
    private List<User> Users = new ArrayList<>();
    @OneToMany(mappedBy = "UserArea")
    private List<PageAccessRule> PageAccessRules = new ArrayList<>();
    @OneToMany(mappedBy = "UserArea")
    private List<PageDirectoryAccessRule> PageDirectoryAccessRules = new ArrayList<>();

    public String getUserAreaCode() { return UserAreaCode; }
    public void setUserAreaCode(String value) { UserAreaCode = value; }
    public String getName() { return Name; }
    public void setName(String value) { Name = value; }
    public List<User> getUsers() { return Users; }
    public void setUsers(List<User> value) { Users = value; }
    public List<PageAccessRule> getPageAccessRules() { return PageAccessRules; }
    public void setPageAccessRules(List<PageAccessRule> value) { PageAccessRules = value; }
    public List<PageDirectoryAccessRule> getPageDirectoryAccessRules() { return PageDirectoryAccessRules; }
    public void setPageDirectoryAccessRules(List<PageDirectoryAccessRule> value) { PageDirectoryAccessRules = value; }
}
```

FILE: EmailDomain.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "EmailDomain", schema = "{{schema}}")
public class EmailDomain {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int EmailDomainId;
    private String Name;
    private byte[] NameHash;
    private LocalDateTime CreateDate;
    @OneToMany(mappedBy = "EmailDomain")
    private List<User> Users = new ArrayList<>();

    public int getEmailDomainId() { return EmailDomainId; }
    public void setEmailDomainId(int value) { EmailDomainId = value; }
    public String getName() { return Name; }
    public void setName(String value) { Name = value; }
    public byte[] getNameHash() { return NameHash; }
    public void setNameHash(byte[] value) { NameHash = value; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { CreateDate = value; }
    public List<User> getUsers() { return Users; }
    public void setUsers(List<User> value) { Users = value; }
}
```

FILE: Role.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "Role", schema = "{{schema}}")
public class Role {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int RoleId;
    private String Title;
    private String RoleCode;
    private String UserAreaCode;
    @ManyToOne
    @JoinColumn(name = "UserAreaCode", insertable = false, updatable = false)
    private UserArea UserArea;
    @OneToMany(mappedBy = "Role")
    private List<RolePermission> RolePermissions = new ArrayList<>();
    @OneToMany(mappedBy = "Role")
    private List<PageAccessRule> PageAccessRules = new ArrayList<>();
    @OneToMany(mappedBy = "Role")
    private List<PageDirectoryAccessRule> PageDirectoryAccessRules = new ArrayList<>();

    public int getRoleId() { return RoleId; }
    public void setRoleId(int value) { RoleId = value; }
    public String getTitle() { return Title; }
    public void setTitle(String value) { Title = value; }
    public String getRoleCode() { return RoleCode; }
    public void setRoleCode(String value) { RoleCode = value; }
    public String getUserAreaCode() { return UserAreaCode; }
    public void setUserAreaCode(String value) { UserAreaCode = value; }
    public UserArea getUserArea() { return UserArea; }
    public void setUserArea(UserArea value) { UserArea = value; }
    public List<RolePermission> getRolePermissions() { return RolePermissions; }
    public void setRolePermissions(List<RolePermission> value) { RolePermissions = value; }
    public List<PageAccessRule> getPageAccessRules() { return PageAccessRules; }
    public void setPageAccessRules(List<PageAccessRule> value) { PageAccessRules = value; }
    public List<PageDirectoryAccessRule> getPageDirectoryAccessRules() { return PageDirectoryAccessRules; }
    public void setPageDirectoryAccessRules(List<PageDirectoryAccessRule> value) { PageDirectoryAccessRules = value; }
}
```

FILE: Permission.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "Permission", schema = "{{schema}}")
public class Permission {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int PermissionId;
    private String EntityDefinitionCode;
    private String PermissionCode;
    @OneToMany(mappedBy = "Permission")
    private List<RolePermission> RolePermissions = new ArrayList<>();

    public int getPermissionId() { return PermissionId; }
    public void setPermissionId(int value) { PermissionId = value; }
    public String getEntityDefinitionCode() { return EntityDefinitionCode; }
    public void setEntityDefinitionCode(String value) { EntityDefinitionCode = value; }
    public String getPermissionCode() { return PermissionCode; }
    public void setPermissionCode(String value) { PermissionCode = value; }
    public List<RolePermission> getRolePermissions() { return RolePermissions; }
    public void setRolePermissions(List<RolePermission> value) { RolePermissions = value; }
}
```

FILE: RolePermission.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;

@Entity
@IdClass(RolePermissionId.class)
@Table(name = "RolePermission", schema = "{{schema}}")
public class RolePermission {
    @Id
    private int RoleId;
    @ManyToOne
    @JoinColumn(name = "RoleId", insertable = false, updatable = false)
    private Role Role;
    @Id
    private int PermissionId;
    @ManyToOne
    @JoinColumn(name = "PermissionId", insertable = false, updatable = false)
    private Permission Permission;

    public int getRoleId() { return RoleId; }
    public void setRoleId(int value) { RoleId = value; }
    public Role getRole() { return Role; }
    public void setRole(Role value) { Role = value; }
    public int getPermissionId() { return PermissionId; }
    public void setPermissionId(int value) { PermissionId = value; }
    public Permission getPermission() { return Permission; }
    public void setPermission(Permission value) { Permission = value; }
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

    public RolePermissionId() { }
    public RolePermissionId(int RoleId, int PermissionId) { this.RoleId = RoleId; this.PermissionId = PermissionId; }

    public int getRoleId() { return RoleId; }
    public void setRoleId(int value) { RoleId = value; }
    public int getPermissionId() { return PermissionId; }
    public void setPermissionId(int value) { PermissionId = value; }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (!(o instanceof RolePermissionId)) return false;
        RolePermissionId other = (RolePermissionId) o;
        return RoleId == other.RoleId && PermissionId == other.PermissionId;
    }

    @Override
    public int hashCode() { return Objects.hash(RoleId, PermissionId); }
}
```

FILE: User.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;
import java.time.LocalDateTime;

@Entity
@Table(name = "\"User\"", schema = "{{schema}}")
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
    private Integer EmailDomainId;
    @ManyToOne
    @JoinColumn(name = "EmailDomainId", insertable = false, updatable = false)
    private EmailDomain EmailDomain;
    private String Password;
    private Integer PasswordHashVersion;
    private String SecurityStamp;
    private LocalDateTime DeletedDate;
    private LocalDateTime DeactivatedDate;
    private LocalDateTime LastPasswordChangeDate;
    private LocalDateTime LastSignInDate;
    private LocalDateTime PreviousSignInDate;
    private boolean RequirePasswordChange;
    private int RoleId;
    @ManyToOne
    @JoinColumn(name = "RoleId", insertable = false, updatable = false)
    private Role Role;
    private String UserAreaCode;
    @ManyToOne
    @JoinColumn(name = "UserAreaCode", insertable = false, updatable = false)
    private UserArea UserArea;
    private boolean IsSystemAccount;
    private LocalDateTime AccountVerifiedDate;
    private LocalDateTime CreateDate;
    private Integer CreatorId;
    @ManyToOne
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;

    public int getUserId() { return UserId; }
    public void setUserId(int value) { UserId = value; }
    public String getFirstName() { return FirstName; }
    public void setFirstName(String value) { FirstName = value; }
    public String getLastName() { return LastName; }
    public void setLastName(String value) { LastName = value; }
    public String getDisplayName() { return DisplayName; }
    public void setDisplayName(String value) { DisplayName = value; }
    public String getEmail() { return Email; }
    public void setEmail(String value) { Email = value; }
    public String getUniqueEmail() { return UniqueEmail; }
    public void setUniqueEmail(String value) { UniqueEmail = value; }
    public String getUsername() { return Username; }
    public void setUsername(String value) { Username = value; }
    public String getUniqueUsername() { return UniqueUsername; }
    public void setUniqueUsername(String value) { UniqueUsername = value; }
    public Integer getEmailDomainId() { return EmailDomainId; }
    public void setEmailDomainId(Integer value) { EmailDomainId = value; }
    public EmailDomain getEmailDomain() { return EmailDomain; }
    public void setEmailDomain(EmailDomain value) { EmailDomain = value; }
    public String getPassword() { return Password; }
    public void setPassword(String value) { Password = value; }
    public Integer getPasswordHashVersion() { return PasswordHashVersion; }
    public void setPasswordHashVersion(Integer value) { PasswordHashVersion = value; }
    public String getSecurityStamp() { return SecurityStamp; }
    public void setSecurityStamp(String value) { SecurityStamp = value; }
    public LocalDateTime getDeletedDate() { return DeletedDate; }
    public void setDeletedDate(LocalDateTime value) { DeletedDate = value; }
    public LocalDateTime getDeactivatedDate() { return DeactivatedDate; }
    public void setDeactivatedDate(LocalDateTime value) { DeactivatedDate = value; }
    public LocalDateTime getLastPasswordChangeDate() { return LastPasswordChangeDate; }
    public void setLastPasswordChangeDate(LocalDateTime value) { LastPasswordChangeDate = value; }
    public LocalDateTime getLastSignInDate() { return LastSignInDate; }
    public void setLastSignInDate(LocalDateTime value) { LastSignInDate = value; }
    public LocalDateTime getPreviousSignInDate() { return PreviousSignInDate; }
    public void setPreviousSignInDate(LocalDateTime value) { PreviousSignInDate = value; }
    public boolean getRequirePasswordChange() { return RequirePasswordChange; }
    public void setRequirePasswordChange(boolean value) { RequirePasswordChange = value; }
    public int getRoleId() { return RoleId; }
    public void setRoleId(int value) { RoleId = value; }
    public Role getRole() { return Role; }
    public void setRole(Role value) { Role = value; }
    public String getUserAreaCode() { return UserAreaCode; }
    public void setUserAreaCode(String value) { UserAreaCode = value; }
    public UserArea getUserArea() { return UserArea; }
    public void setUserArea(UserArea value) { UserArea = value; }
    public boolean getIsSystemAccount() { return IsSystemAccount; }
    public void setIsSystemAccount(boolean value) { IsSystemAccount = value; }
    public LocalDateTime getAccountVerifiedDate() { return AccountVerifiedDate; }
    public void setAccountVerifiedDate(LocalDateTime value) { AccountVerifiedDate = value; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { CreateDate = value; }
    public Integer getCreatorId() { return CreatorId; }
    public void setCreatorId(Integer value) { CreatorId = value; }
    public User getCreator() { return Creator; }
    public void setCreator(User value) { Creator = value; }
}
```

FILE: Locale.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "Locale", schema = "{{schema}}")
public class Locale {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int LocaleId;
    private Integer ParentLocaleId;
    @ManyToOne
    @JoinColumn(name = "ParentLocaleId", insertable = false, updatable = false)
    private Locale ParentLocale;
    private String IETFLanguageTag;
    private String LocaleName;
    private boolean IsActive;
    @OneToMany(mappedBy = "ParentLocale")
    private List<Locale> ChildLocales = new ArrayList<>();

    public int getLocaleId() { return LocaleId; }
    public void setLocaleId(int value) { LocaleId = value; }
    public Integer getParentLocaleId() { return ParentLocaleId; }
    public void setParentLocaleId(Integer value) { ParentLocaleId = value; }
    public Locale getParentLocale() { return ParentLocale; }
    public void setParentLocale(Locale value) { ParentLocale = value; }
    public String getIETFLanguageTag() { return IETFLanguageTag; }
    public void setIETFLanguageTag(String value) { IETFLanguageTag = value; }
    public String getLocaleName() { return LocaleName; }
    public void setLocaleName(String value) { LocaleName = value; }
    public boolean getIsActive() { return IsActive; }
    public void setIsActive(boolean value) { IsActive = value; }
    public List<Locale> getChildLocales() { return ChildLocales; }
    public void setChildLocales(List<Locale> value) { ChildLocales = value; }
}
```

FILE: Tag.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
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
    public void setTagId(int value) { TagId = value; }
    public String getTagText() { return TagText; }
    public void setTagText(String value) { TagText = value; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { CreateDate = value; }
}
```

FILE: ImageAsset.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "ImageAsset", schema = "{{schema}}")
public class ImageAsset {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int ImageAssetId;
    private String FileName;
    private String FileNameOnDisk;
    private String FileExtension;
    private String VerificationToken;
    private int WidthInPixels;
    private int HeightInPixels;
    @Column(name = "ImageCropAnchorLocationId")
    private Integer DefaultAnchorLocation;
    private String Title;
    private long FileSizeInBytes;
    private LocalDateTime FileUpdateDate;
    private LocalDateTime CreateDate;
    private int CreatorId;
    @ManyToOne
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;
    private LocalDateTime UpdateDate;
    private int UpdaterId;
    @ManyToOne
    @JoinColumn(name = "UpdaterId", insertable = false, updatable = false)
    private User Updater;
    @OneToMany(mappedBy = "ImageAsset")
    private List<ImageAssetGroupItem> ImageAssetGroupItems = new ArrayList<>();
    @OneToMany(mappedBy = "ImageAsset")
    private List<ImageAssetTag> ImageAssetTags = new ArrayList<>();

    public int getImageAssetId() { return ImageAssetId; }
    public void setImageAssetId(int value) { ImageAssetId = value; }
    public String getFileName() { return FileName; }
    public void setFileName(String value) { FileName = value; }
    public String getFileNameOnDisk() { return FileNameOnDisk; }
    public void setFileNameOnDisk(String value) { FileNameOnDisk = value; }
    public String getFileExtension() { return FileExtension; }
    public void setFileExtension(String value) { FileExtension = value; }
    public String getVerificationToken() { return VerificationToken; }
    public void setVerificationToken(String value) { VerificationToken = value; }
    public int getWidthInPixels() { return WidthInPixels; }
    public void setWidthInPixels(int value) { WidthInPixels = value; }
    public int getHeightInPixels() { return HeightInPixels; }
    public void setHeightInPixels(int value) { HeightInPixels = value; }
    public Integer getDefaultAnchorLocation() { return DefaultAnchorLocation; }
    public void setDefaultAnchorLocation(Integer value) { DefaultAnchorLocation = value; }
    public String getTitle() { return Title; }
    public void setTitle(String value) { Title = value; }
    public long getFileSizeInBytes() { return FileSizeInBytes; }
    public void setFileSizeInBytes(long value) { FileSizeInBytes = value; }
    public LocalDateTime getFileUpdateDate() { return FileUpdateDate; }
    public void setFileUpdateDate(LocalDateTime value) { FileUpdateDate = value; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { CreateDate = value; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int value) { CreatorId = value; }
    public User getCreator() { return Creator; }
    public void setCreator(User value) { Creator = value; }
    public LocalDateTime getUpdateDate() { return UpdateDate; }
    public void setUpdateDate(LocalDateTime value) { UpdateDate = value; }
    public int getUpdaterId() { return UpdaterId; }
    public void setUpdaterId(int value) { UpdaterId = value; }
    public User getUpdater() { return Updater; }
    public void setUpdater(User value) { Updater = value; }
    public List<ImageAssetGroupItem> getImageAssetGroupItems() { return ImageAssetGroupItems; }
    public void setImageAssetGroupItems(List<ImageAssetGroupItem> value) { ImageAssetGroupItems = value; }
    public List<ImageAssetTag> getImageAssetTags() { return ImageAssetTags; }
    public void setImageAssetTags(List<ImageAssetTag> value) { ImageAssetTags = value; }
}
```

FILE: ImageAssetGroup.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "ImageAssetGroup", schema = "{{schema}}")
public class ImageAssetGroup {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int ImageAssetGroupId;
    private String GroupName;
    private Integer ParentImageAssetGroupId;
    @ManyToOne
    @JoinColumn(name = "ParentImageAssetGroupId", insertable = false, updatable = false)
    private ImageAssetGroup ParentImageAssetGroup;
    private LocalDateTime CreateDate;
    private int CreatorId;
    @ManyToOne
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;
    @OneToMany(mappedBy = "ImageAssetGroup")
    private List<ImageAssetGroupItem> ImageAssetGroupItems = new ArrayList<>();
    @OneToMany(mappedBy = "ParentImageAssetGroup")
    private List<ImageAssetGroup> ChildImageAssetGroups = new ArrayList<>();

    public int getImageAssetGroupId() { return ImageAssetGroupId; }
    public void setImageAssetGroupId(int value) { ImageAssetGroupId = value; }
    public String getGroupName() { return GroupName; }
    public void setGroupName(String value) { GroupName = value; }
    public Integer getParentImageAssetGroupId() { return ParentImageAssetGroupId; }
    public void setParentImageAssetGroupId(Integer value) { ParentImageAssetGroupId = value; }
    public ImageAssetGroup getParentImageAssetGroup() { return ParentImageAssetGroup; }
    public void setParentImageAssetGroup(ImageAssetGroup value) { ParentImageAssetGroup = value; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { CreateDate = value; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int value) { CreatorId = value; }
    public User getCreator() { return Creator; }
    public void setCreator(User value) { Creator = value; }
    public List<ImageAssetGroupItem> getImageAssetGroupItems() { return ImageAssetGroupItems; }
    public void setImageAssetGroupItems(List<ImageAssetGroupItem> value) { ImageAssetGroupItems = value; }
    public List<ImageAssetGroup> getChildImageAssetGroups() { return ChildImageAssetGroups; }
    public void setChildImageAssetGroups(List<ImageAssetGroup> value) { ChildImageAssetGroups = value; }
}
```

FILE: ImageAssetGroupItem.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;
import java.time.LocalDateTime;

@Entity
@IdClass(ImageAssetGroupItemId.class)
@Table(name = "ImageAssetGroupItem", schema = "{{schema}}")
public class ImageAssetGroupItem {
    @Id
    private int ImageAssetId;
    @ManyToOne
    @JoinColumn(name = "ImageAssetId", insertable = false, updatable = false)
    private ImageAsset ImageAsset;
    @Id
    private int ImageAssetGroupId;
    @ManyToOne
    @JoinColumn(name = "ImageAssetGroupId", insertable = false, updatable = false)
    private ImageAssetGroup ImageAssetGroup;
    private int Ordering;
    private LocalDateTime CreateDate;
    private int CreatorId;
    @ManyToOne
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;

    public int getImageAssetId() { return ImageAssetId; }
    public void setImageAssetId(int value) { ImageAssetId = value; }
    public ImageAsset getImageAsset() { return ImageAsset; }
    public void setImageAsset(ImageAsset value) { ImageAsset = value; }
    public int getImageAssetGroupId() { return ImageAssetGroupId; }
    public void setImageAssetGroupId(int value) { ImageAssetGroupId = value; }
    public ImageAssetGroup getImageAssetGroup() { return ImageAssetGroup; }
    public void setImageAssetGroup(ImageAssetGroup value) { ImageAssetGroup = value; }
    public int getOrdering() { return Ordering; }
    public void setOrdering(int value) { Ordering = value; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { CreateDate = value; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int value) { CreatorId = value; }
    public User getCreator() { return Creator; }
    public void setCreator(User value) { Creator = value; }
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

    public ImageAssetGroupItemId() { }
    public ImageAssetGroupItemId(int ImageAssetId, int ImageAssetGroupId) { this.ImageAssetId = ImageAssetId; this.ImageAssetGroupId = ImageAssetGroupId; }

    public int getImageAssetId() { return ImageAssetId; }
    public void setImageAssetId(int value) { ImageAssetId = value; }
    public int getImageAssetGroupId() { return ImageAssetGroupId; }
    public void setImageAssetGroupId(int value) { ImageAssetGroupId = value; }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (!(o instanceof ImageAssetGroupItemId)) return false;
        ImageAssetGroupItemId other = (ImageAssetGroupItemId) o;
        return ImageAssetId == other.ImageAssetId && ImageAssetGroupId == other.ImageAssetGroupId;
    }

    @Override
    public int hashCode() { return Objects.hash(ImageAssetId, ImageAssetGroupId); }
}
```

FILE: ImageAssetTag.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;
import java.time.LocalDateTime;

@Entity
@IdClass(ImageAssetTagId.class)
@Table(name = "ImageAssetTag", schema = "{{schema}}")
public class ImageAssetTag {
    @Id
    private int ImageAssetId;
    @ManyToOne
    @JoinColumn(name = "ImageAssetId", insertable = false, updatable = false)
    private ImageAsset ImageAsset;
    @Id
    private int TagId;
    @ManyToOne
    @JoinColumn(name = "TagId", insertable = false, updatable = false)
    private Tag Tag;
    private LocalDateTime CreateDate;
    private int CreatorId;
    @ManyToOne
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;

    public int getImageAssetId() { return ImageAssetId; }
    public void setImageAssetId(int value) { ImageAssetId = value; }
    public ImageAsset getImageAsset() { return ImageAsset; }
    public void setImageAsset(ImageAsset value) { ImageAsset = value; }
    public int getTagId() { return TagId; }
    public void setTagId(int value) { TagId = value; }
    public Tag getTag() { return Tag; }
    public void setTag(Tag value) { Tag = value; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { CreateDate = value; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int value) { CreatorId = value; }
    public User getCreator() { return Creator; }
    public void setCreator(User value) { Creator = value; }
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

    public ImageAssetTagId() { }
    public ImageAssetTagId(int ImageAssetId, int TagId) { this.ImageAssetId = ImageAssetId; this.TagId = TagId; }

    public int getImageAssetId() { return ImageAssetId; }
    public void setImageAssetId(int value) { ImageAssetId = value; }
    public int getTagId() { return TagId; }
    public void setTagId(int value) { TagId = value; }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (!(o instanceof ImageAssetTagId)) return false;
        ImageAssetTagId other = (ImageAssetTagId) o;
        return ImageAssetId == other.ImageAssetId && TagId == other.TagId;
    }

    @Override
    public int hashCode() { return Objects.hash(ImageAssetId, TagId); }
}
```

FILE: PageTemplate.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "PageTemplate", schema = "{{schema}}")
public class PageTemplate {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int PageTemplateId;
    private int PageTypeId;
    private String FileName;
    private String FullPath;
    private String Name;
    private String Description;
    private String CustomEntityDefinitionCode;
    private String CustomEntityModelType;
    private boolean IsArchived;
    private LocalDateTime CreateDate;
    private LocalDateTime UpdateDate;
    @OneToMany(mappedBy = "PageTemplate")
    private List<PageTemplateRegion> PageTemplateRegions = new ArrayList<>();
    @OneToMany(mappedBy = "PageTemplate")
    private List<PageVersion> PageVersions = new ArrayList<>();

    public int getPageTemplateId() { return PageTemplateId; }
    public void setPageTemplateId(int value) { PageTemplateId = value; }
    public int getPageTypeId() { return PageTypeId; }
    public void setPageTypeId(int value) { PageTypeId = value; }
    public String getFileName() { return FileName; }
    public void setFileName(String value) { FileName = value; }
    public String getFullPath() { return FullPath; }
    public void setFullPath(String value) { FullPath = value; }
    public String getName() { return Name; }
    public void setName(String value) { Name = value; }
    public String getDescription() { return Description; }
    public void setDescription(String value) { Description = value; }
    public String getCustomEntityDefinitionCode() { return CustomEntityDefinitionCode; }
    public void setCustomEntityDefinitionCode(String value) { CustomEntityDefinitionCode = value; }
    public String getCustomEntityModelType() { return CustomEntityModelType; }
    public void setCustomEntityModelType(String value) { CustomEntityModelType = value; }
    public boolean getIsArchived() { return IsArchived; }
    public void setIsArchived(boolean value) { IsArchived = value; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { CreateDate = value; }
    public LocalDateTime getUpdateDate() { return UpdateDate; }
    public void setUpdateDate(LocalDateTime value) { UpdateDate = value; }
    public List<PageTemplateRegion> getPageTemplateRegions() { return PageTemplateRegions; }
    public void setPageTemplateRegions(List<PageTemplateRegion> value) { PageTemplateRegions = value; }
    public List<PageVersion> getPageVersions() { return PageVersions; }
    public void setPageVersions(List<PageVersion> value) { PageVersions = value; }
}
```

FILE: PageTemplateRegion.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "PageTemplateRegion", schema = "{{schema}}")
public class PageTemplateRegion {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int PageTemplateRegionId;
    private int PageTemplateId;
    @ManyToOne
    @JoinColumn(name = "PageTemplateId", insertable = false, updatable = false)
    private PageTemplate PageTemplate;
    private String Name;
    private boolean IsCustomEntityRegion;
    private LocalDateTime CreateDate;
    private LocalDateTime UpdateDate;
    @OneToMany(mappedBy = "PageTemplateRegion")
    private List<PageVersionBlock> PageVersionBlocks = new ArrayList<>();

    public int getPageTemplateRegionId() { return PageTemplateRegionId; }
    public void setPageTemplateRegionId(int value) { PageTemplateRegionId = value; }
    public int getPageTemplateId() { return PageTemplateId; }
    public void setPageTemplateId(int value) { PageTemplateId = value; }
    public PageTemplate getPageTemplate() { return PageTemplate; }
    public void setPageTemplate(PageTemplate value) { PageTemplate = value; }
    public String getName() { return Name; }
    public void setName(String value) { Name = value; }
    public boolean getIsCustomEntityRegion() { return IsCustomEntityRegion; }
    public void setIsCustomEntityRegion(boolean value) { IsCustomEntityRegion = value; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { CreateDate = value; }
    public LocalDateTime getUpdateDate() { return UpdateDate; }
    public void setUpdateDate(LocalDateTime value) { UpdateDate = value; }
    public List<PageVersionBlock> getPageVersionBlocks() { return PageVersionBlocks; }
    public void setPageVersionBlocks(List<PageVersionBlock> value) { PageVersionBlocks = value; }
}
```

FILE: PageBlockType.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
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
    @OneToMany(mappedBy = "PageBlockType")
    private List<PageVersionBlock> PageVersionBlocks = new ArrayList<>();

    public int getPageBlockTypeId() { return PageBlockTypeId; }
    public void setPageBlockTypeId(int value) { PageBlockTypeId = value; }
    public String getName() { return Name; }
    public void setName(String value) { Name = value; }
    public String getDescription() { return Description; }
    public void setDescription(String value) { Description = value; }
    public String getFileName() { return FileName; }
    public void setFileName(String value) { FileName = value; }
    public boolean getIsArchived() { return IsArchived; }
    public void setIsArchived(boolean value) { IsArchived = value; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { CreateDate = value; }
    public LocalDateTime getUpdateDate() { return UpdateDate; }
    public void setUpdateDate(LocalDateTime value) { UpdateDate = value; }
    public List<PageBlockTypeTemplate> getPageBlockTemplates() { return PageBlockTemplates; }
    public void setPageBlockTemplates(List<PageBlockTypeTemplate> value) { PageBlockTemplates = value; }
    public List<PageVersionBlock> getPageVersionBlocks() { return PageVersionBlocks; }
    public void setPageVersionBlocks(List<PageVersionBlock> value) { PageVersionBlocks = value; }
}
```

FILE: PageBlockTypeTemplate.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;
import java.time.LocalDateTime;

@Entity
@Table(name = "PageBlockTypeTemplate", schema = "{{schema}}")
public class PageBlockTypeTemplate {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int PageBlockTypeTemplateId;
    private int PageBlockTypeId;
    @ManyToOne
    @JoinColumn(name = "PageBlockTypeId", insertable = false, updatable = false)
    private PageBlockType PageBlockType;
    private String Name;
    private String FileName;
    private LocalDateTime CreateDate;
    private String Description;

    public int getPageBlockTypeTemplateId() { return PageBlockTypeTemplateId; }
    public void setPageBlockTypeTemplateId(int value) { PageBlockTypeTemplateId = value; }
    public int getPageBlockTypeId() { return PageBlockTypeId; }
    public void setPageBlockTypeId(int value) { PageBlockTypeId = value; }
    public PageBlockType getPageBlockType() { return PageBlockType; }
    public void setPageBlockType(PageBlockType value) { PageBlockType = value; }
    public String getName() { return Name; }
    public void setName(String value) { Name = value; }
    public String getFileName() { return FileName; }
    public void setFileName(String value) { FileName = value; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { CreateDate = value; }
    public String getDescription() { return Description; }
    public void setDescription(String value) { Description = value; }
}
```

FILE: PageDirectory.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.OneToMany;
import jakarta.persistence.OneToOne;
import jakarta.persistence.Table;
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
    @ManyToOne
    @JoinColumn(name = "ParentPageDirectoryId", insertable = false, updatable = false)
    private PageDirectory ParentPageDirectory;
    private String Name;
    private String UrlPath;
    private int AccessRuleViolationActionId;
    private String UserAreaCodeForSignInRedirect;
    @ManyToOne
    @JoinColumn(name = "UserAreaCodeForSignInRedirect", insertable = false, updatable = false)
    private UserArea UserAreaForSignInRedirect;
    private LocalDateTime CreateDate;
    private int CreatorId;
    @ManyToOne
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
    @OneToOne(mappedBy = "PageDirectory")
    private PageDirectoryPath PageDirectoryPath;

    public int getPageDirectoryId() { return PageDirectoryId; }
    public void setPageDirectoryId(int value) { PageDirectoryId = value; }
    public Integer getParentPageDirectoryId() { return ParentPageDirectoryId; }
    public void setParentPageDirectoryId(Integer value) { ParentPageDirectoryId = value; }
    public PageDirectory getParentPageDirectory() { return ParentPageDirectory; }
    public void setParentPageDirectory(PageDirectory value) { ParentPageDirectory = value; }
    public String getName() { return Name; }
    public void setName(String value) { Name = value; }
    public String getUrlPath() { return UrlPath; }
    public void setUrlPath(String value) { UrlPath = value; }
    public int getAccessRuleViolationActionId() { return AccessRuleViolationActionId; }
    public void setAccessRuleViolationActionId(int value) { AccessRuleViolationActionId = value; }
    public String getUserAreaCodeForSignInRedirect() { return UserAreaCodeForSignInRedirect; }
    public void setUserAreaCodeForSignInRedirect(String value) { UserAreaCodeForSignInRedirect = value; }
    public UserArea getUserAreaForSignInRedirect() { return UserAreaForSignInRedirect; }
    public void setUserAreaForSignInRedirect(UserArea value) { UserAreaForSignInRedirect = value; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { CreateDate = value; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int value) { CreatorId = value; }
    public User getCreator() { return Creator; }
    public void setCreator(User value) { Creator = value; }
    public List<Page> getPages() { return Pages; }
    public void setPages(List<Page> value) { Pages = value; }
    public List<PageDirectory> getChildPageDirectories() { return ChildPageDirectories; }
    public void setChildPageDirectories(List<PageDirectory> value) { ChildPageDirectories = value; }
    public List<PageDirectoryLocale> getPageDirectoryLocales() { return PageDirectoryLocales; }
    public void setPageDirectoryLocales(List<PageDirectoryLocale> value) { PageDirectoryLocales = value; }
    public List<PageDirectoryAccessRule> getAccessRules() { return AccessRules; }
    public void setAccessRules(List<PageDirectoryAccessRule> value) { AccessRules = value; }
    public List<PageDirectoryClosure> getAncestorPageDirectories() { return AncestorPageDirectories; }
    public void setAncestorPageDirectories(List<PageDirectoryClosure> value) { AncestorPageDirectories = value; }
    public List<PageDirectoryClosure> getDescendantPageDirectories() { return DescendantPageDirectories; }
    public void setDescendantPageDirectories(List<PageDirectoryClosure> value) { DescendantPageDirectories = value; }
    public PageDirectoryPath getPageDirectoryPath() { return PageDirectoryPath; }
    public void setPageDirectoryPath(PageDirectoryPath value) { PageDirectoryPath = value; }
}
```

FILE: PageDirectoryPath.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.OneToOne;
import jakarta.persistence.Table;

@Entity
@Table(name = "PageDirectoryPath", schema = "{{schema}}")
public class PageDirectoryPath {
    @Id
    private int PageDirectoryId;
    @OneToOne
    @JoinColumn(name = "PageDirectoryId", insertable = false, updatable = false)
    private PageDirectory PageDirectory;
    private int Depth;
    private String FullUrlPath;

    public int getPageDirectoryId() { return PageDirectoryId; }
    public void setPageDirectoryId(int value) { PageDirectoryId = value; }
    public PageDirectory getPageDirectory() { return PageDirectory; }
    public void setPageDirectory(PageDirectory value) { PageDirectory = value; }
    public int getDepth() { return Depth; }
    public void setDepth(int value) { Depth = value; }
    public String getFullUrlPath() { return FullUrlPath; }
    public void setFullUrlPath(String value) { FullUrlPath = value; }
}
```

FILE: PageDirectoryAccessRule.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;
import java.time.LocalDateTime;

@Entity
@Table(name = "PageDirectoryAccessRule", schema = "{{schema}}")
public class PageDirectoryAccessRule {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int PageDirectoryAccessRuleId;
    private int PageDirectoryId;
    @ManyToOne
    @JoinColumn(name = "PageDirectoryId", insertable = false, updatable = false)
    private PageDirectory PageDirectory;
    private String UserAreaCode;
    @ManyToOne
    @JoinColumn(name = "UserAreaCode", insertable = false, updatable = false)
    private UserArea UserArea;
    private Integer RoleId;
    @ManyToOne
    @JoinColumn(name = "RoleId", insertable = false, updatable = false)
    private Role Role;
    private LocalDateTime CreateDate;
    private int CreatorId;
    @ManyToOne
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;

    public int getPageDirectoryAccessRuleId() { return PageDirectoryAccessRuleId; }
    public void setPageDirectoryAccessRuleId(int value) { PageDirectoryAccessRuleId = value; }
    public int getPageDirectoryId() { return PageDirectoryId; }
    public void setPageDirectoryId(int value) { PageDirectoryId = value; }
    public PageDirectory getPageDirectory() { return PageDirectory; }
    public void setPageDirectory(PageDirectory value) { PageDirectory = value; }
    public String getUserAreaCode() { return UserAreaCode; }
    public void setUserAreaCode(String value) { UserAreaCode = value; }
    public UserArea getUserArea() { return UserArea; }
    public void setUserArea(UserArea value) { UserArea = value; }
    public Integer getRoleId() { return RoleId; }
    public void setRoleId(Integer value) { RoleId = value; }
    public Role getRole() { return Role; }
    public void setRole(Role value) { Role = value; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { CreateDate = value; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int value) { CreatorId = value; }
    public User getCreator() { return Creator; }
    public void setCreator(User value) { Creator = value; }
}
```

FILE: PageDirectoryClosure.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;

@Entity
@IdClass(PageDirectoryClosureId.class)
@Table(name = "PageDirectoryClosure", schema = "{{schema}}")
public class PageDirectoryClosure {
    @Id
    private int AncestorPageDirectoryId;
    @ManyToOne
    @JoinColumn(name = "AncestorPageDirectoryId", insertable = false, updatable = false)
    private PageDirectory AncestorPageDirectory;
    @Id
    private int DescendantPageDirectoryId;
    @ManyToOne
    @JoinColumn(name = "DescendantPageDirectoryId", insertable = false, updatable = false)
    private PageDirectory DescendantPageDirectory;
    private int Distance;

    public int getAncestorPageDirectoryId() { return AncestorPageDirectoryId; }
    public void setAncestorPageDirectoryId(int value) { AncestorPageDirectoryId = value; }
    public PageDirectory getAncestorPageDirectory() { return AncestorPageDirectory; }
    public void setAncestorPageDirectory(PageDirectory value) { AncestorPageDirectory = value; }
    public int getDescendantPageDirectoryId() { return DescendantPageDirectoryId; }
    public void setDescendantPageDirectoryId(int value) { DescendantPageDirectoryId = value; }
    public PageDirectory getDescendantPageDirectory() { return DescendantPageDirectory; }
    public void setDescendantPageDirectory(PageDirectory value) { DescendantPageDirectory = value; }
    public int getDistance() { return Distance; }
    public void setDistance(int value) { Distance = value; }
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

    public PageDirectoryClosureId() { }
    public PageDirectoryClosureId(int AncestorPageDirectoryId, int DescendantPageDirectoryId) { this.AncestorPageDirectoryId = AncestorPageDirectoryId; this.DescendantPageDirectoryId = DescendantPageDirectoryId; }

    public int getAncestorPageDirectoryId() { return AncestorPageDirectoryId; }
    public void setAncestorPageDirectoryId(int value) { AncestorPageDirectoryId = value; }
    public int getDescendantPageDirectoryId() { return DescendantPageDirectoryId; }
    public void setDescendantPageDirectoryId(int value) { DescendantPageDirectoryId = value; }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (!(o instanceof PageDirectoryClosureId)) return false;
        PageDirectoryClosureId other = (PageDirectoryClosureId) o;
        return AncestorPageDirectoryId == other.AncestorPageDirectoryId && DescendantPageDirectoryId == other.DescendantPageDirectoryId;
    }

    @Override
    public int hashCode() { return Objects.hash(AncestorPageDirectoryId, DescendantPageDirectoryId); }
}
```

FILE: PageDirectoryLocale.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;
import java.time.LocalDateTime;

@Entity
@Table(name = "PageDirectoryLocale", schema = "{{schema}}")
public class PageDirectoryLocale {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int PageDirectoryLocaleId;
    private int PageDirectoryId;
    @ManyToOne
    @JoinColumn(name = "PageDirectoryId", insertable = false, updatable = false)
    private PageDirectory PageDirectory;
    private int LocaleId;
    @ManyToOne
    @JoinColumn(name = "LocaleId", insertable = false, updatable = false)
    private Locale Locale;
    private String UrlPath;
    private LocalDateTime CreateDate;
    private int CreatorId;
    @ManyToOne
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;

    public int getPageDirectoryLocaleId() { return PageDirectoryLocaleId; }
    public void setPageDirectoryLocaleId(int value) { PageDirectoryLocaleId = value; }
    public int getPageDirectoryId() { return PageDirectoryId; }
    public void setPageDirectoryId(int value) { PageDirectoryId = value; }
    public PageDirectory getPageDirectory() { return PageDirectory; }
    public void setPageDirectory(PageDirectory value) { PageDirectory = value; }
    public int getLocaleId() { return LocaleId; }
    public void setLocaleId(int value) { LocaleId = value; }
    public Locale getLocale() { return Locale; }
    public void setLocale(Locale value) { Locale = value; }
    public String getUrlPath() { return UrlPath; }
    public void setUrlPath(String value) { UrlPath = value; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { CreateDate = value; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int value) { CreatorId = value; }
    public User getCreator() { return Creator; }
    public void setCreator(User value) { Creator = value; }
}
```

FILE: Page.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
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
    @ManyToOne
    @JoinColumn(name = "PageDirectoryId", insertable = false, updatable = false)
    private PageDirectory PageDirectory;
    private Integer LocaleId;
    @ManyToOne
    @JoinColumn(name = "LocaleId", insertable = false, updatable = false)
    private Locale Locale;
    private String UrlPath;
    private int PageTypeId;
    private String CustomEntityDefinitionCode;
    private String PublishStatusCode;
    private LocalDateTime PublishDate;
    private LocalDateTime LastPublishDate;
    private int AccessRuleViolationActionId;
    private String UserAreaCodeForSignInRedirect;
    @ManyToOne
    @JoinColumn(name = "UserAreaCodeForSignInRedirect", insertable = false, updatable = false)
    private UserArea UserAreaForSignInRedirect;
    private LocalDateTime CreateDate;
    private int CreatorId;
    @ManyToOne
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
    public void setPageId(int value) { PageId = value; }
    public int getPageDirectoryId() { return PageDirectoryId; }
    public void setPageDirectoryId(int value) { PageDirectoryId = value; }
    public PageDirectory getPageDirectory() { return PageDirectory; }
    public void setPageDirectory(PageDirectory value) { PageDirectory = value; }
    public Integer getLocaleId() { return LocaleId; }
    public void setLocaleId(Integer value) { LocaleId = value; }
    public Locale getLocale() { return Locale; }
    public void setLocale(Locale value) { Locale = value; }
    public String getUrlPath() { return UrlPath; }
    public void setUrlPath(String value) { UrlPath = value; }
    public int getPageTypeId() { return PageTypeId; }
    public void setPageTypeId(int value) { PageTypeId = value; }
    public String getCustomEntityDefinitionCode() { return CustomEntityDefinitionCode; }
    public void setCustomEntityDefinitionCode(String value) { CustomEntityDefinitionCode = value; }
    public String getPublishStatusCode() { return PublishStatusCode; }
    public void setPublishStatusCode(String value) { PublishStatusCode = value; }
    public LocalDateTime getPublishDate() { return PublishDate; }
    public void setPublishDate(LocalDateTime value) { PublishDate = value; }
    public LocalDateTime getLastPublishDate() { return LastPublishDate; }
    public void setLastPublishDate(LocalDateTime value) { LastPublishDate = value; }
    public int getAccessRuleViolationActionId() { return AccessRuleViolationActionId; }
    public void setAccessRuleViolationActionId(int value) { AccessRuleViolationActionId = value; }
    public String getUserAreaCodeForSignInRedirect() { return UserAreaCodeForSignInRedirect; }
    public void setUserAreaCodeForSignInRedirect(String value) { UserAreaCodeForSignInRedirect = value; }
    public UserArea getUserAreaForSignInRedirect() { return UserAreaForSignInRedirect; }
    public void setUserAreaForSignInRedirect(UserArea value) { UserAreaForSignInRedirect = value; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { CreateDate = value; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int value) { CreatorId = value; }
    public User getCreator() { return Creator; }
    public void setCreator(User value) { Creator = value; }
    public List<PageGroupItem> getPageGroupItems() { return PageGroupItems; }
    public void setPageGroupItems(List<PageGroupItem> value) { PageGroupItems = value; }
    public List<PageTag> getPageTags() { return PageTags; }
    public void setPageTags(List<PageTag> value) { PageTags = value; }
    public List<PageVersion> getPageVersions() { return PageVersions; }
    public void setPageVersions(List<PageVersion> value) { PageVersions = value; }
    public List<PagePublishStatusQuery> getPagePublishStatusQueries() { return PagePublishStatusQueries; }
    public void setPagePublishStatusQueries(List<PagePublishStatusQuery> value) { PagePublishStatusQueries = value; }
    public List<PageAccessRule> getAccessRules() { return AccessRules; }
    public void setAccessRules(List<PageAccessRule> value) { AccessRules = value; }
}
```

FILE: PageAccessRule.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;
import java.time.LocalDateTime;

@Entity
@Table(name = "PageAccessRule", schema = "{{schema}}")
public class PageAccessRule {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int PageAccessRuleId;
    private int PageId;
    @ManyToOne
    @JoinColumn(name = "PageId", insertable = false, updatable = false)
    private Page Page;
    private String UserAreaCode;
    @ManyToOne
    @JoinColumn(name = "UserAreaCode", insertable = false, updatable = false)
    private UserArea UserArea;
    private Integer RoleId;
    @ManyToOne
    @JoinColumn(name = "RoleId", insertable = false, updatable = false)
    private Role Role;
    private LocalDateTime CreateDate;
    private int CreatorId;
    @ManyToOne
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;

    public int getPageAccessRuleId() { return PageAccessRuleId; }
    public void setPageAccessRuleId(int value) { PageAccessRuleId = value; }
    public int getPageId() { return PageId; }
    public void setPageId(int value) { PageId = value; }
    public Page getPage() { return Page; }
    public void setPage(Page value) { Page = value; }
    public String getUserAreaCode() { return UserAreaCode; }
    public void setUserAreaCode(String value) { UserAreaCode = value; }
    public UserArea getUserArea() { return UserArea; }
    public void setUserArea(UserArea value) { UserArea = value; }
    public Integer getRoleId() { return RoleId; }
    public void setRoleId(Integer value) { RoleId = value; }
    public Role getRole() { return Role; }
    public void setRole(Role value) { Role = value; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { CreateDate = value; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int value) { CreatorId = value; }
    public User getCreator() { return Creator; }
    public void setCreator(User value) { Creator = value; }
}
```

FILE: PageTag.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;
import java.time.LocalDateTime;

@Entity
@IdClass(PageTagId.class)
@Table(name = "PageTag", schema = "{{schema}}")
public class PageTag {
    @Id
    private int PageId;
    @ManyToOne
    @JoinColumn(name = "PageId", insertable = false, updatable = false)
    private Page Page;
    @Id
    private int TagId;
    @ManyToOne
    @JoinColumn(name = "TagId", insertable = false, updatable = false)
    private Tag Tag;
    private LocalDateTime CreateDate;
    private int CreatorId;
    @ManyToOne
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;

    public int getPageId() { return PageId; }
    public void setPageId(int value) { PageId = value; }
    public Page getPage() { return Page; }
    public void setPage(Page value) { Page = value; }
    public int getTagId() { return TagId; }
    public void setTagId(int value) { TagId = value; }
    public Tag getTag() { return Tag; }
    public void setTag(Tag value) { Tag = value; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { CreateDate = value; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int value) { CreatorId = value; }
    public User getCreator() { return Creator; }
    public void setCreator(User value) { Creator = value; }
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

    public PageTagId() { }
    public PageTagId(int PageId, int TagId) { this.PageId = PageId; this.TagId = TagId; }

    public int getPageId() { return PageId; }
    public void setPageId(int value) { PageId = value; }
    public int getTagId() { return TagId; }
    public void setTagId(int value) { TagId = value; }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (!(o instanceof PageTagId)) return false;
        PageTagId other = (PageTagId) o;
        return PageId == other.PageId && TagId == other.TagId;
    }

    @Override
    public int hashCode() { return Objects.hash(PageId, TagId); }
}
```

FILE: PageGroup.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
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
    @ManyToOne
    @JoinColumn(name = "ParentPageGroupId", insertable = false, updatable = false)
    private PageGroup ParentPageGroup;
    private LocalDateTime CreateDate;
    private int CreatorId;
    @ManyToOne
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;
    @OneToMany(mappedBy = "PageGroup")
    private List<PageGroupItem> PageGroupItems = new ArrayList<>();
    @OneToMany(mappedBy = "ParentPageGroup")
    private List<PageGroup> ChildPageGroups = new ArrayList<>();

    public int getPageGroupId() { return PageGroupId; }
    public void setPageGroupId(int value) { PageGroupId = value; }
    public String getGroupName() { return GroupName; }
    public void setGroupName(String value) { GroupName = value; }
    public Integer getParentGroupId() { return ParentGroupId; }
    public void setParentGroupId(Integer value) { ParentGroupId = value; }
    public PageGroup getParentPageGroup() { return ParentPageGroup; }
    public void setParentPageGroup(PageGroup value) { ParentPageGroup = value; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { CreateDate = value; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int value) { CreatorId = value; }
    public User getCreator() { return Creator; }
    public void setCreator(User value) { Creator = value; }
    public List<PageGroupItem> getPageGroupItems() { return PageGroupItems; }
    public void setPageGroupItems(List<PageGroupItem> value) { PageGroupItems = value; }
    public List<PageGroup> getChildPageGroups() { return ChildPageGroups; }
    public void setChildPageGroups(List<PageGroup> value) { ChildPageGroups = value; }
}
```

FILE: PageGroupItem.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;
import java.time.LocalDateTime;

@Entity
@IdClass(PageGroupItemId.class)
@Table(name = "PageGroupItem", schema = "{{schema}}")
public class PageGroupItem {
    @Id
    private int PageId;
    @ManyToOne
    @JoinColumn(name = "PageId", insertable = false, updatable = false)
    private Page Page;
    @Id
    private int PageGroupId;
    @ManyToOne
    @JoinColumn(name = "PageGroupId", insertable = false, updatable = false)
    private PageGroup PageGroup;
    private int Ordering;
    private LocalDateTime CreateDate;
    private int CreatorId;
    @ManyToOne
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;

    public int getPageId() { return PageId; }
    public void setPageId(int value) { PageId = value; }
    public Page getPage() { return Page; }
    public void setPage(Page value) { Page = value; }
    public int getPageGroupId() { return PageGroupId; }
    public void setPageGroupId(int value) { PageGroupId = value; }
    public PageGroup getPageGroup() { return PageGroup; }
    public void setPageGroup(PageGroup value) { PageGroup = value; }
    public int getOrdering() { return Ordering; }
    public void setOrdering(int value) { Ordering = value; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { CreateDate = value; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int value) { CreatorId = value; }
    public User getCreator() { return Creator; }
    public void setCreator(User value) { Creator = value; }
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

    public PageGroupItemId() { }
    public PageGroupItemId(int PageId, int PageGroupId) { this.PageId = PageId; this.PageGroupId = PageGroupId; }

    public int getPageId() { return PageId; }
    public void setPageId(int value) { PageId = value; }
    public int getPageGroupId() { return PageGroupId; }
    public void setPageGroupId(int value) { PageGroupId = value; }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (!(o instanceof PageGroupItemId)) return false;
        PageGroupItemId other = (PageGroupItemId) o;
        return PageId == other.PageId && PageGroupId == other.PageGroupId;
    }

    @Override
    public int hashCode() { return Objects.hash(PageId, PageGroupId); }
}
```

FILE: PagePublishStatusQuery.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;

@Entity
@IdClass(PagePublishStatusQueryId.class)
@Table(name = "PagePublishStatusQuery", schema = "{{schema}}")
public class PagePublishStatusQuery {
    @Id
    private int PageId;
    @ManyToOne
    @JoinColumn(name = "PageId", insertable = false, updatable = false)
    private Page Page;
    @Id
    private short PublishStatusQueryId;
    private int PageVersionId;
    @ManyToOne
    @JoinColumn(name = "PageVersionId", insertable = false, updatable = false)
    private PageVersion PageVersion;

    public int getPageId() { return PageId; }
    public void setPageId(int value) { PageId = value; }
    public Page getPage() { return Page; }
    public void setPage(Page value) { Page = value; }
    public short getPublishStatusQueryId() { return PublishStatusQueryId; }
    public void setPublishStatusQueryId(short value) { PublishStatusQueryId = value; }
    public int getPageVersionId() { return PageVersionId; }
    public void setPageVersionId(int value) { PageVersionId = value; }
    public PageVersion getPageVersion() { return PageVersion; }
    public void setPageVersion(PageVersion value) { PageVersion = value; }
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

    public PagePublishStatusQueryId() { }
    public PagePublishStatusQueryId(int PageId, short PublishStatusQueryId) { this.PageId = PageId; this.PublishStatusQueryId = PublishStatusQueryId; }

    public int getPageId() { return PageId; }
    public void setPageId(int value) { PageId = value; }
    public short getPublishStatusQueryId() { return PublishStatusQueryId; }
    public void setPublishStatusQueryId(short value) { PublishStatusQueryId = value; }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (!(o instanceof PagePublishStatusQueryId)) return false;
        PagePublishStatusQueryId other = (PagePublishStatusQueryId) o;
        return PageId == other.PageId && PublishStatusQueryId == other.PublishStatusQueryId;
    }

    @Override
    public int hashCode() { return Objects.hash(PageId, PublishStatusQueryId); }
}
```

FILE: PageVersion.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "PageVersion", schema = "{{schema}}")
public class PageVersion {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int PageVersionId;
    private int PageId;
    @ManyToOne
    @JoinColumn(name = "PageId", insertable = false, updatable = false)
    private Page Page;
    private int PageTemplateId;
    @ManyToOne
    @JoinColumn(name = "PageTemplateId", insertable = false, updatable = false)
    private PageTemplate PageTemplate;
    private int DisplayVersion;
    private String Title;
    private String MetaDescription;
    private int WorkFlowStatusId;
    private boolean ExcludeFromSitemap;
    private String OpenGraphTitle;
    private String OpenGraphDescription;
    private Integer OpenGraphImageId;
    @ManyToOne
    @JoinColumn(name = "OpenGraphImageId", insertable = false, updatable = false)
    private ImageAsset OpenGraphImageAsset;
    private LocalDateTime CreateDate;
    private int CreatorId;
    @ManyToOne
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;
    @OneToMany(mappedBy = "PageVersion")
    private List<PagePublishStatusQuery> PagePublishStatusQueries = new ArrayList<>();
    @OneToMany(mappedBy = "PageVersion")
    private List<PageVersionBlock> PageVersionBlocks = new ArrayList<>();

    public int getPageVersionId() { return PageVersionId; }
    public void setPageVersionId(int value) { PageVersionId = value; }
    public int getPageId() { return PageId; }
    public void setPageId(int value) { PageId = value; }
    public Page getPage() { return Page; }
    public void setPage(Page value) { Page = value; }
    public int getPageTemplateId() { return PageTemplateId; }
    public void setPageTemplateId(int value) { PageTemplateId = value; }
    public PageTemplate getPageTemplate() { return PageTemplate; }
    public void setPageTemplate(PageTemplate value) { PageTemplate = value; }
    public int getDisplayVersion() { return DisplayVersion; }
    public void setDisplayVersion(int value) { DisplayVersion = value; }
    public String getTitle() { return Title; }
    public void setTitle(String value) { Title = value; }
    public String getMetaDescription() { return MetaDescription; }
    public void setMetaDescription(String value) { MetaDescription = value; }
    public int getWorkFlowStatusId() { return WorkFlowStatusId; }
    public void setWorkFlowStatusId(int value) { WorkFlowStatusId = value; }
    public boolean getExcludeFromSitemap() { return ExcludeFromSitemap; }
    public void setExcludeFromSitemap(boolean value) { ExcludeFromSitemap = value; }
    public String getOpenGraphTitle() { return OpenGraphTitle; }
    public void setOpenGraphTitle(String value) { OpenGraphTitle = value; }
    public String getOpenGraphDescription() { return OpenGraphDescription; }
    public void setOpenGraphDescription(String value) { OpenGraphDescription = value; }
    public Integer getOpenGraphImageId() { return OpenGraphImageId; }
    public void setOpenGraphImageId(Integer value) { OpenGraphImageId = value; }
    public ImageAsset getOpenGraphImageAsset() { return OpenGraphImageAsset; }
    public void setOpenGraphImageAsset(ImageAsset value) { OpenGraphImageAsset = value; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { CreateDate = value; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int value) { CreatorId = value; }
    public User getCreator() { return Creator; }
    public void setCreator(User value) { Creator = value; }
    public List<PagePublishStatusQuery> getPagePublishStatusQueries() { return PagePublishStatusQueries; }
    public void setPagePublishStatusQueries(List<PagePublishStatusQuery> value) { PagePublishStatusQueries = value; }
    public List<PageVersionBlock> getPageVersionBlocks() { return PageVersionBlocks; }
    public void setPageVersionBlocks(List<PageVersionBlock> value) { PageVersionBlocks = value; }
}
```

FILE: PageVersionBlock.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;
import java.time.LocalDateTime;

@Entity
@Table(name = "PageVersionBlock", schema = "{{schema}}")
public class PageVersionBlock {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int PageVersionBlockId;
    private int PageVersionId;
    @ManyToOne
    @JoinColumn(name = "PageVersionId", insertable = false, updatable = false)
    private PageVersion PageVersion;
    private int PageTemplateRegionId;
    @ManyToOne
    @JoinColumn(name = "PageTemplateRegionId", insertable = false, updatable = false)
    private PageTemplateRegion PageTemplateRegion;
    private int PageBlockTypeId;
    @ManyToOne
    @JoinColumn(name = "PageBlockTypeId", insertable = false, updatable = false)
    private PageBlockType PageBlockType;
    private String SerializedData;
    private int Ordering;
    private Integer PageBlockTypeTemplateId;
    @ManyToOne
    @JoinColumn(name = "PageBlockTypeTemplateId", insertable = false, updatable = false)
    private PageBlockTypeTemplate PageBlockTypeTemplate;
    private LocalDateTime CreateDate;
    private int CreatorId;
    @ManyToOne
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;
    private LocalDateTime UpdateDate;

    public int getPageVersionBlockId() { return PageVersionBlockId; }
    public void setPageVersionBlockId(int value) { PageVersionBlockId = value; }
    public int getPageVersionId() { return PageVersionId; }
    public void setPageVersionId(int value) { PageVersionId = value; }
    public PageVersion getPageVersion() { return PageVersion; }
    public void setPageVersion(PageVersion value) { PageVersion = value; }
    public int getPageTemplateRegionId() { return PageTemplateRegionId; }
    public void setPageTemplateRegionId(int value) { PageTemplateRegionId = value; }
    public PageTemplateRegion getPageTemplateRegion() { return PageTemplateRegion; }
    public void setPageTemplateRegion(PageTemplateRegion value) { PageTemplateRegion = value; }
    public int getPageBlockTypeId() { return PageBlockTypeId; }
    public void setPageBlockTypeId(int value) { PageBlockTypeId = value; }
    public PageBlockType getPageBlockType() { return PageBlockType; }
    public void setPageBlockType(PageBlockType value) { PageBlockType = value; }
    public String getSerializedData() { return SerializedData; }
    public void setSerializedData(String value) { SerializedData = value; }
    public int getOrdering() { return Ordering; }
    public void setOrdering(int value) { Ordering = value; }
    public Integer getPageBlockTypeTemplateId() { return PageBlockTypeTemplateId; }
    public void setPageBlockTypeTemplateId(Integer value) { PageBlockTypeTemplateId = value; }
    public PageBlockTypeTemplate getPageBlockTypeTemplate() { return PageBlockTypeTemplate; }
    public void setPageBlockTypeTemplate(PageBlockTypeTemplate value) { PageBlockTypeTemplate = value; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { CreateDate = value; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int value) { CreatorId = value; }
    public User getCreator() { return Creator; }
    public void setCreator(User value) { Creator = value; }
    public LocalDateTime getUpdateDate() { return UpdateDate; }
    public void setUpdateDate(LocalDateTime value) { UpdateDate = value; }
}
```

FILE: GetUserForAuthenticationQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserForAuthenticationQuery {
    private static final String JPQL = "SELECT u FROM User u WHERE u.UserAreaCode = :userAreaCode AND u.IsSystemAccount = FALSE AND u.DeletedDate IS NULL AND u.DeactivatedDate IS NULL AND u.UniqueUsername = :uniqueUsername";

    public static TypedQuery<User> getUserForAuthentication(EntityManager em, String userAreaCode, String uniqueUsername) {
        return em.createQuery(JPQL, User.class).setParameter("userAreaCode", userAreaCode).setParameter("uniqueUsername", uniqueUsername);
    }
}
```

FILE: getUserForAuthentication.jpql | JpqlQuery
```
SELECT u FROM User u WHERE u.UserAreaCode = :userAreaCode AND u.IsSystemAccount = FALSE AND u.DeletedDate IS NULL AND u.DeactivatedDate IS NULL AND u.UniqueUsername = :uniqueUsername
```

FILE: GetAllActiveLocalesQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllActiveLocalesQuery {
    private static final String JPQL = "SELECT l FROM Locale l WHERE l.IsActive = TRUE ORDER BY l.LocaleName";

    public static TypedQuery<Locale> getAllActiveLocales(EntityManager em) {
        return em.createQuery(JPQL, Locale.class);
    }
}
```

FILE: getAllActiveLocales.jpql | JpqlQuery
```
SELECT l FROM Locale l WHERE l.IsActive = TRUE ORDER BY l.LocaleName
```

FILE: GetAllPageBlockTypesQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllPageBlockTypesQuery {
    private static final String JPQL = "SELECT DISTINCT t FROM PageBlockType t LEFT JOIN FETCH t.PageBlockTemplates WHERE t.IsArchived = FALSE ORDER BY t.Name";

    public static TypedQuery<PageBlockType> getAllPageBlockTypes(EntityManager em) {
        return em.createQuery(JPQL, PageBlockType.class);
    }
}
```

FILE: getAllPageBlockTypes.jpql | JpqlQuery
```
SELECT DISTINCT t FROM PageBlockType t LEFT JOIN FETCH t.PageBlockTemplates WHERE t.IsArchived = FALSE ORDER BY t.Name
```

FILE: GetAllPageDirectoriesQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllPageDirectoriesQuery {
    private static final String JPQL = "SELECT DISTINCT d FROM PageDirectory d LEFT JOIN FETCH d.AccessRules LEFT JOIN FETCH d.PageDirectoryLocales";

    public static TypedQuery<PageDirectory> getAllPageDirectories(EntityManager em) {
        return em.createQuery(JPQL, PageDirectory.class);
    }
}
```

FILE: getAllPageDirectories.jpql | JpqlQuery
```
SELECT DISTINCT d FROM PageDirectory d LEFT JOIN FETCH d.AccessRules LEFT JOIN FETCH d.PageDirectoryLocales
```

FILE: GetPageGroupMicroSummariesQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageGroupMicroSummariesQuery {
    private static final String JPQL = "SELECT g.GroupName, g.PageGroupId, g.ParentGroupId FROM PageGroup g ORDER BY g.GroupName";

    public static Query getPageGroupMicroSummaries(EntityManager em) {
        return em.createQuery(JPQL);
    }
}
```

FILE: getPageGroupMicroSummaries.jpql | JpqlQuery
```
SELECT g.GroupName, g.PageGroupId, g.ParentGroupId FROM PageGroup g ORDER BY g.GroupName
```

FILE: GetPageGroupSummariesQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageGroupSummariesQuery {
    private static final String JPQL = "SELECT g, g.Creator, (SELECT COUNT(i) FROM PageGroupItem i WHERE i.PageGroup = g) FROM PageGroup g ORDER BY g.GroupName";

    public static Query getPageGroupSummaries(EntityManager em) {
        return em.createQuery(JPQL);
    }
}
```

FILE: getPageGroupSummaries.jpql | JpqlQuery
```
SELECT g, g.Creator, (SELECT COUNT(i) FROM PageGroupItem i WHERE i.PageGroup = g) FROM PageGroup g ORDER BY g.GroupName
```

FILE: GetAllPageTemplatesQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllPageTemplatesQuery {
    private static final String JPQL = "SELECT t FROM PageTemplate t WHERE t.IsArchived = FALSE ORDER BY t.FileName";

    public static TypedQuery<PageTemplate> getAllPageTemplates(EntityManager em) {
        return em.createQuery(JPQL, PageTemplate.class);
    }
}
```

FILE: getAllPageTemplates.jpql | JpqlQuery
```
SELECT t FROM PageTemplate t WHERE t.IsArchived = FALSE ORDER BY t.FileName
```

FILE: GetPageAccessRuleSetByPageIdQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageAccessRuleSetByPageIdQuery {
    private static final String JPQL = "SELECT DISTINCT p FROM Page p LEFT JOIN FETCH p.AccessRules WHERE p.PageId = :pageId";

    public static TypedQuery<Page> getPageAccessRuleSetByPageId(EntityManager em, int pageId) {
        return em.createQuery(JPQL, Page.class).setParameter("pageId", pageId);
    }
}
```

FILE: getPageAccessRuleSetByPageId.jpql | JpqlQuery
```
SELECT DISTINCT p FROM Page p LEFT JOIN FETCH p.AccessRules WHERE p.PageId = :pageId
```

FILE: GetPageDirectoryClosuresWithAccessRulesQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageDirectoryClosuresWithAccessRulesQuery {
    private static final String JPQL = "SELECT DISTINCT c FROM PageDirectoryClosure c LEFT JOIN FETCH c.AncestorPageDirectory a LEFT JOIN FETCH a.AccessRules LEFT JOIN FETCH a.PageDirectoryPath WHERE c.DescendantPageDirectoryId = :pageDirectoryId AND EXISTS (SELECT r FROM PageDirectoryAccessRule r WHERE r.PageDirectoryId = c.AncestorPageDirectoryId) ORDER BY c.Distance DESC";

    public static TypedQuery<PageDirectoryClosure> getPageDirectoryClosuresWithAccessRules(EntityManager em, int pageDirectoryId) {
        return em.createQuery(JPQL, PageDirectoryClosure.class).setParameter("pageDirectoryId", pageDirectoryId);
    }
}
```

FILE: getPageDirectoryClosuresWithAccessRules.jpql | JpqlQuery
```
SELECT DISTINCT c FROM PageDirectoryClosure c LEFT JOIN FETCH c.AncestorPageDirectory a LEFT JOIN FETCH a.AccessRules LEFT JOIN FETCH a.PageDirectoryPath WHERE c.DescendantPageDirectoryId = :pageDirectoryId AND EXISTS (SELECT r FROM PageDirectoryAccessRule r WHERE r.PageDirectoryId = c.AncestorPageDirectoryId) ORDER BY c.Distance DESC
```

FILE: GetPageVersionByPageIdQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageVersionByPageIdQuery {
    private static final String SQL = "SELECT v.* FROM [{{schema}}].[PageVersion] AS v INNER JOIN [{{schema}}].[PageTemplate] AS t ON t.[PageTemplateId] = v.[PageTemplateId] WHERE t.[IsArchived] = 0 AND v.[PageId] = ?1 ORDER BY CASE WHEN v.[WorkFlowStatusId] = 1 THEN 1 ELSE 0 END DESC, CASE WHEN v.[WorkFlowStatusId] = 2 THEN 1 ELSE 0 END DESC, v.[CreateDate] DESC";

    public static Query getPageVersionByPageId(EntityManager em, int pageId) {
        return em.createNativeQuery(SQL, PageVersion.class).setParameter(1, pageId);
    }
}
```

FILE: getPageVersionByPageId.sql | SqlQuery
```sql
SELECT v.* FROM [{{schema}}].[PageVersion] AS v INNER JOIN [{{schema}}].[PageTemplate] AS t ON t.[PageTemplateId] = v.[PageTemplateId] WHERE t.[IsArchived] = 0 AND v.[PageId] = ?1 ORDER BY CASE WHEN v.[WorkFlowStatusId] = 1 THEN 1 ELSE 0 END DESC, CASE WHEN v.[WorkFlowStatusId] = 2 THEN 1 ELSE 0 END DESC, v.[CreateDate] DESC
```

FILE: GetPageDirectoryAccessRuleSetByPageDirectoryIdQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageDirectoryAccessRuleSetByPageDirectoryIdQuery {
    private static final String JPQL = "SELECT DISTINCT d FROM PageDirectory d LEFT JOIN FETCH d.AccessRules WHERE d.PageDirectoryId = :pageDirectoryId";

    public static TypedQuery<PageDirectory> getPageDirectoryAccessRuleSetByPageDirectoryId(EntityManager em, int pageDirectoryId) {
        return em.createQuery(JPQL, PageDirectory.class).setParameter("pageDirectoryId", pageDirectoryId);
    }
}
```

FILE: getPageDirectoryAccessRuleSetByPageDirectoryId.jpql | JpqlQuery
```
SELECT DISTINCT d FROM PageDirectory d LEFT JOIN FETCH d.AccessRules WHERE d.PageDirectoryId = :pageDirectoryId
```

FILE: GetPageDirectoryClosuresForInheritedRulesQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageDirectoryClosuresForInheritedRulesQuery {
    private static final String JPQL = "SELECT DISTINCT c FROM PageDirectoryClosure c LEFT JOIN FETCH c.AncestorPageDirectory a LEFT JOIN FETCH a.AccessRules LEFT JOIN FETCH a.PageDirectoryPath WHERE c.DescendantPageDirectoryId = :pageDirectoryId AND c.AncestorPageDirectoryId <> c.DescendantPageDirectoryId AND EXISTS (SELECT r FROM PageDirectoryAccessRule r WHERE r.PageDirectoryId = c.AncestorPageDirectoryId) ORDER BY c.Distance DESC";

    public static TypedQuery<PageDirectoryClosure> getPageDirectoryClosuresForInheritedRules(EntityManager em, int pageDirectoryId) {
        return em.createQuery(JPQL, PageDirectoryClosure.class).setParameter("pageDirectoryId", pageDirectoryId);
    }
}
```

FILE: getPageDirectoryClosuresForInheritedRules.jpql | JpqlQuery
```
SELECT DISTINCT c FROM PageDirectoryClosure c LEFT JOIN FETCH c.AncestorPageDirectory a LEFT JOIN FETCH a.AccessRules LEFT JOIN FETCH a.PageDirectoryPath WHERE c.DescendantPageDirectoryId = :pageDirectoryId AND c.AncestorPageDirectoryId <> c.DescendantPageDirectoryId AND EXISTS (SELECT r FROM PageDirectoryAccessRule r WHERE r.PageDirectoryId = c.AncestorPageDirectoryId) ORDER BY c.Distance DESC
```

FILE: GetPageDirectoryMicroSummariesByIdRangeQuery.java | JavaQuery
```java
package Shop;

import java.util.Collection;
import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageDirectoryMicroSummariesByIdRangeQuery {
    private static final String JPQL = "SELECT d.PageDirectoryId, COALESCE(d.Name, d.UrlPath) FROM PageDirectory d WHERE d.PageDirectoryId IN :pageDirectoryIds";

    public static Query getPageDirectoryMicroSummariesByIdRange(EntityManager em, Collection<Integer> pageDirectoryIds) {
        return em.createQuery(JPQL).setParameter("pageDirectoryIds", pageDirectoryIds);
    }
}
```

FILE: getPageDirectoryMicroSummariesByIdRange.jpql | JpqlQuery
```
SELECT d.PageDirectoryId, COALESCE(d.Name, d.UrlPath) FROM PageDirectory d WHERE d.PageDirectoryId IN :pageDirectoryIds
```

FILE: GetPageVersionBlocksByPageVersionIdQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageVersionBlocksByPageVersionIdQuery {
    private static final String JPQL = "SELECT b FROM PageVersionBlock b WHERE b.PageBlockType.IsArchived = FALSE AND b.PageVersionId = :pageVersionId";

    public static TypedQuery<PageVersionBlock> getPageVersionBlocksByPageVersionId(EntityManager em, int pageVersionId) {
        return em.createQuery(JPQL, PageVersionBlock.class).setParameter("pageVersionId", pageVersionId);
    }
}
```

FILE: getPageVersionBlocksByPageVersionId.jpql | JpqlQuery
```
SELECT b FROM PageVersionBlock b WHERE b.PageBlockType.IsArchived = FALSE AND b.PageVersionId = :pageVersionId
```

FILE: GetActivePageRegionsByPageVersionIdQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetActivePageRegionsByPageVersionIdQuery {
    private static final String JPQL = "SELECT r.PageTemplateRegionId, r.Name FROM PageVersion v JOIN v.PageTemplate t JOIN t.PageTemplateRegions r WHERE v.PageVersionId = :pageVersionId AND t.IsArchived = FALSE AND r.IsCustomEntityRegion = FALSE ORDER BY r.UpdateDate";

    public static Query getActivePageRegionsByPageVersionId(EntityManager em, int pageVersionId) {
        return em.createQuery(JPQL).setParameter("pageVersionId", pageVersionId);
    }
}
```

FILE: getActivePageRegionsByPageVersionId.jpql | JpqlQuery
```
SELECT r.PageTemplateRegionId, r.Name FROM PageVersion v JOIN v.PageTemplate t JOIN t.PageTemplateRegions r WHERE v.PageVersionId = :pageVersionId AND t.IsArchived = FALSE AND r.IsCustomEntityRegion = FALSE ORDER BY r.UpdateDate
```

FILE: GetPageVersionByRenderDetailsQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageVersionByRenderDetailsQuery {
    private static final String JPQL = "SELECT DISTINCT v FROM PageVersion v JOIN FETCH v.PageTemplate t LEFT JOIN FETCH t.PageTemplateRegions WHERE t.IsArchived = FALSE AND v.PageId = :pageId AND v.PageVersionId = :pageVersionId";

    public static TypedQuery<PageVersion> getPageVersionByRenderDetails(EntityManager em, int pageId, int pageVersionId) {
        return em.createQuery(JPQL, PageVersion.class).setParameter("pageId", pageId).setParameter("pageVersionId", pageVersionId);
    }
}
```

FILE: getPageVersionByRenderDetails.jpql | JpqlQuery
```
SELECT DISTINCT v FROM PageVersion v JOIN FETCH v.PageTemplate t LEFT JOIN FETCH t.PageTemplateRegions WHERE t.IsArchived = FALSE AND v.PageId = :pageId AND v.PageVersionId = :pageVersionId
```

FILE: GetPageVersionByPublishStatusQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageVersionByPublishStatusQuery {
    private static final String JPQL = "SELECT q.PageVersion FROM PagePublishStatusQuery q WHERE q.PageId = :pageId AND q.PublishStatusQueryId = :publishStatusQueryId AND q.PageVersion.PageTemplate.IsArchived = FALSE";

    public static TypedQuery<PageVersion> getPageVersionByPublishStatus(EntityManager em, int pageId, short publishStatusQueryId) {
        return em.createQuery(JPQL, PageVersion.class).setParameter("pageId", pageId).setParameter("publishStatusQueryId", publishStatusQueryId);
    }
}
```

FILE: getPageVersionByPublishStatus.jpql | JpqlQuery
```
SELECT q.PageVersion FROM PagePublishStatusQuery q WHERE q.PageId = :pageId AND q.PublishStatusQueryId = :publishStatusQueryId AND q.PageVersion.PageTemplate.IsArchived = FALSE
```

FILE: GetPageVersionsByPublishStatusQuery.java | JavaQuery
```java
package Shop;

import java.util.Collection;
import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageVersionsByPublishStatusQuery {
    private static final String JPQL = "SELECT q.PageVersion FROM PagePublishStatusQuery q WHERE q.PublishStatusQueryId = :publishStatusQueryId AND q.PageVersion.PageTemplate.IsArchived = FALSE AND q.PageId IN :pageIds";

    public static TypedQuery<PageVersion> getPageVersionsByPublishStatus(EntityManager em, short publishStatusQueryId, Collection<Integer> pageIds) {
        return em.createQuery(JPQL, PageVersion.class).setParameter("publishStatusQueryId", publishStatusQueryId).setParameter("pageIds", pageIds);
    }
}
```

FILE: getPageVersionsByPublishStatus.jpql | JpqlQuery
```
SELECT q.PageVersion FROM PagePublishStatusQuery q WHERE q.PublishStatusQueryId = :publishStatusQueryId AND q.PageVersion.PageTemplate.IsArchived = FALSE AND q.PageId IN :pageIds
```

FILE: GetRenderablePageVersionBlocksByPageVersionIdsQuery.java | JavaQuery
```java
package Shop;

import java.util.Collection;
import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetRenderablePageVersionBlocksByPageVersionIdsQuery {
    private static final String JPQL = "SELECT b FROM PageVersionBlock b WHERE b.PageBlockType.IsArchived = FALSE AND b.PageVersionId IN :pageVersionIds";

    public static TypedQuery<PageVersionBlock> getRenderablePageVersionBlocksByPageVersionIds(EntityManager em, Collection<Integer> pageVersionIds) {
        return em.createQuery(JPQL, PageVersionBlock.class).setParameter("pageVersionIds", pageVersionIds);
    }
}
```

FILE: getRenderablePageVersionBlocksByPageVersionIds.jpql | JpqlQuery
```
SELECT b FROM PageVersionBlock b WHERE b.PageBlockType.IsArchived = FALSE AND b.PageVersionId IN :pageVersionIds
```

FILE: GetLatestPagesByIdsQuery.java | JavaQuery
```java
package Shop;

import java.util.Collection;
import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetLatestPagesByIdsQuery {
    private static final String JPQL = "SELECT q.Page FROM PagePublishStatusQuery q WHERE q.PublishStatusQueryId = 1 AND q.PageVersion.PageTemplate.IsArchived = FALSE AND q.PageId IN :pageIds";

    public static TypedQuery<Page> getLatestPagesByIds(EntityManager em, Collection<Integer> pageIds) {
        return em.createQuery(JPQL, Page.class).setParameter("pageIds", pageIds);
    }
}
```

FILE: getLatestPagesByIds.jpql | JpqlQuery
```
SELECT q.Page FROM PagePublishStatusQuery q WHERE q.PublishStatusQueryId = 1 AND q.PageVersion.PageTemplate.IsArchived = FALSE AND q.PageId IN :pageIds
```

FILE: GetPageVersionRouteRowsQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageVersionRouteRowsQuery {
    private static final String JPQL = "SELECT v.PageId, v.PageVersionId, v.Title, v.WorkFlowStatusId, v.CreateDate, v.ExcludeFromSitemap, v.PageTemplateId FROM PageVersion v WHERE v.PageTemplate.IsArchived = FALSE";

    public static Query getPageVersionRouteRows(EntityManager em) {
        return em.createQuery(JPQL);
    }
}
```

FILE: getPageVersionRouteRows.jpql | JpqlQuery
```
SELECT v.PageId, v.PageVersionId, v.Title, v.WorkFlowStatusId, v.CreateDate, v.ExcludeFromSitemap, v.PageTemplateId FROM PageVersion v WHERE v.PageTemplate.IsArchived = FALSE
```

FILE: GetPageTemplateRouteRowsQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageTemplateRouteRowsQuery {
    private static final String JPQL = "SELECT t.PageTemplateId, (SELECT COUNT(r) FROM PageTemplateRegion r WHERE r.PageTemplate = t AND r.IsCustomEntityRegion = FALSE), (SELECT COUNT(r) FROM PageTemplateRegion r WHERE r.PageTemplate = t AND r.IsCustomEntityRegion = TRUE) FROM PageTemplate t WHERE t.IsArchived = FALSE";

    public static Query getPageTemplateRouteRows(EntityManager em) {
        return em.createQuery(JPQL);
    }
}
```

FILE: getPageTemplateRouteRows.jpql | JpqlQuery
```
SELECT t.PageTemplateId, (SELECT COUNT(r) FROM PageTemplateRegion r WHERE r.PageTemplate = t AND r.IsCustomEntityRegion = FALSE), (SELECT COUNT(r) FROM PageTemplateRegion r WHERE r.PageTemplate = t AND r.IsCustomEntityRegion = TRUE) FROM PageTemplate t WHERE t.IsArchived = FALSE
```

FILE: GetAllPageAccessRulesQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllPageAccessRulesQuery {
    private static final String JPQL = "SELECT r FROM PageAccessRule r ORDER BY r.UserAreaCode, r.RoleId";

    public static TypedQuery<PageAccessRule> getAllPageAccessRules(EntityManager em) {
        return em.createQuery(JPQL, PageAccessRule.class);
    }
}
```

FILE: getAllPageAccessRules.jpql | JpqlQuery
```
SELECT r FROM PageAccessRule r ORDER BY r.UserAreaCode, r.RoleId
```

FILE: GetAllPagesWithAccessRulesQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllPagesWithAccessRulesQuery {
    private static final String JPQL = "SELECT DISTINCT p FROM Page p LEFT JOIN FETCH p.AccessRules";

    public static TypedQuery<Page> getAllPagesWithAccessRules(EntityManager em) {
        return em.createQuery(JPQL, Page.class);
    }
}
```

FILE: getAllPagesWithAccessRules.jpql | JpqlQuery
```
SELECT DISTINCT p FROM Page p LEFT JOIN FETCH p.AccessRules
```

FILE: GetPageTemplateWithRegionsQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageTemplateWithRegionsQuery {
    private static final String JPQL = "SELECT DISTINCT t FROM PageTemplate t LEFT JOIN FETCH t.PageTemplateRegions WHERE t.PageTemplateId = :pageTemplateId";

    public static TypedQuery<PageTemplate> getPageTemplateWithRegions(EntityManager em, int pageTemplateId) {
        return em.createQuery(JPQL, PageTemplate.class).setParameter("pageTemplateId", pageTemplateId);
    }
}
```

FILE: getPageTemplateWithRegions.jpql | JpqlQuery
```
SELECT DISTINCT t FROM PageTemplate t LEFT JOIN FETCH t.PageTemplateRegions WHERE t.PageTemplateId = :pageTemplateId
```

FILE: GetPageVersionBlockForRenderQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageVersionBlockForRenderQuery {
    private static final String JPQL = "SELECT b, b.PageBlockType.FileName FROM PageVersionBlock b WHERE b.PageBlockType.IsArchived = FALSE AND b.PageVersionBlockId = :pageVersionBlockId";

    public static Query getPageVersionBlockForRender(EntityManager em, int pageVersionBlockId) {
        return em.createQuery(JPQL).setParameter("pageVersionBlockId", pageVersionBlockId);
    }
}
```

FILE: getPageVersionBlockForRender.jpql | JpqlQuery
```
SELECT b, b.PageBlockType.FileName FROM PageVersionBlock b WHERE b.PageBlockType.IsArchived = FALSE AND b.PageVersionBlockId = :pageVersionBlockId
```

FILE: GetOrderedPageVersionBlockIdsQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetOrderedPageVersionBlockIdsQuery {
    private static final String JPQL = "SELECT b.PageVersionBlockId FROM PageVersionBlock b WHERE b.PageBlockType.IsArchived = FALSE AND b.PageVersionId = :pageVersionId AND b.PageTemplateRegionId = :pageTemplateRegionId ORDER BY b.Ordering";

    public static Query getOrderedPageVersionBlockIds(EntityManager em, int pageVersionId, int pageTemplateRegionId) {
        return em.createQuery(JPQL).setParameter("pageVersionId", pageVersionId).setParameter("pageTemplateRegionId", pageTemplateRegionId);
    }
}
```

FILE: getOrderedPageVersionBlockIds.jpql | JpqlQuery
```
SELECT b.PageVersionBlockId FROM PageVersionBlock b WHERE b.PageBlockType.IsArchived = FALSE AND b.PageVersionId = :pageVersionId AND b.PageTemplateRegionId = :pageTemplateRegionId ORDER BY b.Ordering
```

FILE: GetPageVersionBlockEntityMicroSummariesQuery.java | JavaQuery
```java
package Shop;

import java.util.Collection;
import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageVersionBlockEntityMicroSummariesQuery {
    private static final String JPQL = "SELECT b.PageVersionBlockId, b.PageVersion.PageId, b.PageVersion.Title, (SELECT COUNT(q) FROM PagePublishStatusQuery q WHERE q.PageVersion = b.PageVersion) FROM PageVersionBlock b WHERE b.PageBlockType.IsArchived = FALSE AND b.PageVersionBlockId IN :pageVersionBlockIds";

    public static Query getPageVersionBlockEntityMicroSummaries(EntityManager em, Collection<Integer> pageVersionBlockIds) {
        return em.createQuery(JPQL).setParameter("pageVersionBlockIds", pageVersionBlockIds);
    }
}
```

FILE: getPageVersionBlockEntityMicroSummaries.jpql | JpqlQuery
```
SELECT b.PageVersionBlockId, b.PageVersion.PageId, b.PageVersion.Title, (SELECT COUNT(q) FROM PagePublishStatusQuery q WHERE q.PageVersion = b.PageVersion) FROM PageVersionBlock b WHERE b.PageBlockType.IsArchived = FALSE AND b.PageVersionBlockId IN :pageVersionBlockIds
```

FILE: GetPageVersionEntityMicroSummariesQuery.java | JavaQuery
```java
package Shop;

import java.util.Collection;
import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageVersionEntityMicroSummariesQuery {
    private static final String JPQL = "SELECT v.PageVersionId, v.PageId, v.Title, (SELECT COUNT(q) FROM PagePublishStatusQuery q WHERE q.PageVersion = v) FROM PageVersion v WHERE v.PageVersionId IN :pageVersionIds";

    public static Query getPageVersionEntityMicroSummaries(EntityManager em, Collection<Integer> pageVersionIds) {
        return em.createQuery(JPQL).setParameter("pageVersionIds", pageVersionIds);
    }
}
```

FILE: getPageVersionEntityMicroSummaries.jpql | JpqlQuery
```
SELECT v.PageVersionId, v.PageId, v.Title, (SELECT COUNT(q) FROM PagePublishStatusQuery q WHERE q.PageVersion = v) FROM PageVersion v WHERE v.PageVersionId IN :pageVersionIds
```

FILE: GetPageVersionSummariesByPageIdQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageVersionSummariesByPageIdQuery {
    private static final String SQL = "SELECT v.* FROM [{{schema}}].[PageVersion] AS v INNER JOIN [{{schema}}].[PageTemplate] AS t ON t.[PageTemplateId] = v.[PageTemplateId] WHERE t.[IsArchived] = 0 AND v.[PageId] = ?1 ORDER BY CASE WHEN v.[WorkFlowStatusId] = 1 THEN 1 ELSE 0 END DESC, v.[CreateDate] DESC";

    public static Query getPageVersionSummariesByPageId(EntityManager em, int pageId) {
        return em.createNativeQuery(SQL, PageVersion.class).setParameter(1, pageId);
    }
}
```

FILE: getPageVersionSummariesByPageId.sql | SqlQuery
```sql
SELECT v.* FROM [{{schema}}].[PageVersion] AS v INNER JOIN [{{schema}}].[PageTemplate] AS t ON t.[PageTemplateId] = v.[PageTemplateId] WHERE t.[IsArchived] = 0 AND v.[PageId] = ?1 ORDER BY CASE WHEN v.[WorkFlowStatusId] = 1 THEN 1 ELSE 0 END DESC, v.[Cre