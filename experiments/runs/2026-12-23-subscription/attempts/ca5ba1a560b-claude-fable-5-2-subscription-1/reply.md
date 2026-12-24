FILE: User.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@Table(name = "[User]", schema = "{{schema}}")
public class User {
    @Id @GeneratedValue(strategy = GenerationType.IDENTITY) @Column(name = "UserId") private int UserId;
    @Column(name = "FirstName") private String FirstName;
    @Column(name = "LastName") private String LastName;
    @Column(name = "DisplayName") private String DisplayName;
    @Column(name = "Email") private String Email;
    @Column(name = "UniqueEmail") private String UniqueEmail;
    @Column(name = "Username") private String Username;
    @Column(name = "UniqueUsername") private String UniqueUsername;
    @Column(name = "EmailDomainId") private Integer EmailDomainId;
    @ManyToOne @JoinColumn(name = "EmailDomainId", insertable = false, updatable = false) private EmailDomain EmailDomain;
    @Column(name = "Password") private String Password;
    @Column(name = "PasswordHashVersion") private Integer PasswordHashVersion;
    @Column(name = "SecurityStamp") private String SecurityStamp;
    @Column(name = "DeletedDate") private LocalDateTime DeletedDate;
    @Column(name = "DeactivatedDate") private LocalDateTime DeactivatedDate;
    @Column(name = "LastPasswordChangeDate") private LocalDateTime LastPasswordChangeDate;
    @Column(name = "LastSignInDate") private LocalDateTime LastSignInDate;
    @Column(name = "PreviousSignInDate") private LocalDateTime PreviousSignInDate;
    @Column(name = "RequirePasswordChange") private boolean RequirePasswordChange;
    @Column(name = "RoleId") private int RoleId;
    @ManyToOne @JoinColumn(name = "RoleId", insertable = false, updatable = false) private Role Role;
    @Column(name = "UserAreaCode") private String UserAreaCode;
    @ManyToOne @JoinColumn(name = "UserAreaCode", insertable = false, updatable = false) private UserArea UserArea;
    @Column(name = "IsSystemAccount") private Boolean IsSystemAccount;
    @Column(name = "AccountVerifiedDate") private LocalDateTime AccountVerifiedDate;
    @Column(name = "CreateDate") private LocalDateTime CreateDate;
    @Column(name = "CreatorId") private Integer CreatorId;
    @ManyToOne @JoinColumn(name = "CreatorId", insertable = false, updatable = false) private User Creator;

    public int getUserId() { return UserId; } public void setUserId(int v) { UserId = v; }
    public String getFirstName() { return FirstName; } public void setFirstName(String v) { FirstName = v; }
    public String getLastName() { return LastName; } public void setLastName(String v) { LastName = v; }
    public String getDisplayName() { return DisplayName; } public void setDisplayName(String v) { DisplayName = v; }
    public String getEmail() { return Email; } public void setEmail(String v) { Email = v; }
    public String getUniqueEmail() { return UniqueEmail; } public void setUniqueEmail(String v) { UniqueEmail = v; }
    public String getUsername() { return Username; } public void setUsername(String v) { Username = v; }
    public String getUniqueUsername() { return UniqueUsername; } public void setUniqueUsername(String v) { UniqueUsername = v; }
    public Integer getEmailDomainId() { return EmailDomainId; } public void setEmailDomainId(Integer v) { EmailDomainId = v; }
    public EmailDomain getEmailDomain() { return EmailDomain; } public void setEmailDomain(EmailDomain v) { EmailDomain = v; }
    public String getPassword() { return Password; } public void setPassword(String v) { Password = v; }
    public Integer getPasswordHashVersion() { return PasswordHashVersion; } public void setPasswordHashVersion(Integer v) { PasswordHashVersion = v; }
    public String getSecurityStamp() { return SecurityStamp; } public void setSecurityStamp(String v) { SecurityStamp = v; }
    public LocalDateTime getDeletedDate() { return DeletedDate; } public void setDeletedDate(LocalDateTime v) { DeletedDate = v; }
    public LocalDateTime getDeactivatedDate() { return DeactivatedDate; } public void setDeactivatedDate(LocalDateTime v) { DeactivatedDate = v; }
    public LocalDateTime getLastPasswordChangeDate() { return LastPasswordChangeDate; } public void setLastPasswordChangeDate(LocalDateTime v) { LastPasswordChangeDate = v; }
    public LocalDateTime getLastSignInDate() { return LastSignInDate; } public void setLastSignInDate(LocalDateTime v) { LastSignInDate = v; }
    public LocalDateTime getPreviousSignInDate() { return PreviousSignInDate; } public void setPreviousSignInDate(LocalDateTime v) { PreviousSignInDate = v; }
    public boolean getRequirePasswordChange() { return RequirePasswordChange; } public void setRequirePasswordChange(boolean v) { RequirePasswordChange = v; }
    public int getRoleId() { return RoleId; } public void setRoleId(int v) { RoleId = v; }
    public Role getRole() { return Role; } public void setRole(Role v) { Role = v; }
    public String getUserAreaCode() { return UserAreaCode; } public void setUserAreaCode(String v) { UserAreaCode = v; }
    public UserArea getUserArea() { return UserArea; } public void setUserArea(UserArea v) { UserArea = v; }
    public Boolean getIsSystemAccount() { return IsSystemAccount; } public void setIsSystemAccount(Boolean v) { IsSystemAccount = v; }
    public LocalDateTime getAccountVerifiedDate() { return AccountVerifiedDate; } public void setAccountVerifiedDate(LocalDateTime v) { AccountVerifiedDate = v; }
    public LocalDateTime getCreateDate() { return CreateDate; } public void setCreateDate(LocalDateTime v) { CreateDate = v; }
    public Integer getCreatorId() { return CreatorId; } public void setCreatorId(Integer v) { CreatorId = v; }
    public User getCreator() { return Creator; } public void setCreator(User v) { Creator = v; }
}
```

FILE: UserArea.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.util.List;

@Entity
@Table(name = "UserArea", schema = "{{schema}}")
public class UserArea {
    @Id @Column(name = "UserAreaCode") private String UserAreaCode;
    @Column(name = "Name") private String Name;
    @OneToMany(mappedBy = "UserArea") private List<User> Users;
    @OneToMany(mappedBy = "UserArea") private List<PageAccessRule> PageAccessRules;
    @OneToMany(mappedBy = "UserArea") private List<PageDirectoryAccessRule> PageDirectoryAccessRules;

    public String getUserAreaCode() { return UserAreaCode; } public void setUserAreaCode(String v) { UserAreaCode = v; }
    public String getName() { return Name; } public void setName(String v) { Name = v; }
    public List<User> getUsers() { return Users; } public void setUsers(List<User> v) { Users = v; }
    public List<PageAccessRule> getPageAccessRules() { return PageAccessRules; } public void setPageAccessRules(List<PageAccessRule> v) { PageAccessRules = v; }
    public List<PageDirectoryAccessRule> getPageDirectoryAccessRules() { return PageDirectoryAccessRules; } public void setPageDirectoryAccessRules(List<PageDirectoryAccessRule> v) { PageDirectoryAccessRules = v; }
}
```

FILE: Role.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.util.List;

@Entity
@Table(name = "Role", schema = "{{schema}}")
public class Role {
    @Id @GeneratedValue(strategy = GenerationType.IDENTITY) @Column(name = "RoleId") private int RoleId;
    @Column(name = "Title") private String Title;
    @Column(name = "RoleCode") private String RoleCode;
    @Column(name = "UserAreaCode") private String UserAreaCode;
    @ManyToOne @JoinColumn(name = "UserAreaCode", insertable = false, updatable = false) private UserArea UserArea;
    @OneToMany(mappedBy = "Role") private List<RolePermission> RolePermissions;
    @OneToMany(mappedBy = "Role") private List<PageAccessRule> PageAccessRules;
    @OneToMany(mappedBy = "Role") private List<PageDirectoryAccessRule> PageDirectoryAccessRules;

    public int getRoleId() { return RoleId; } public void setRoleId(int v) { RoleId = v; }
    public String getTitle() { return Title; } public void setTitle(String v) { Title = v; }
    public String getRoleCode() { return RoleCode; } public void setRoleCode(String v) { RoleCode = v; }
    public String getUserAreaCode() { return UserAreaCode; } public void setUserAreaCode(String v) { UserAreaCode = v; }
    public UserArea getUserArea() { return UserArea; } public void setUserArea(UserArea v) { UserArea = v; }
    public List<RolePermission> getRolePermissions() { return RolePermissions; } public void setRolePermissions(List<RolePermission> v) { RolePermissions = v; }
    public List<PageAccessRule> getPageAccessRules() { return PageAccessRules; } public void setPageAccessRules(List<PageAccessRule> v) { PageAccessRules = v; }
    public List<PageDirectoryAccessRule> getPageDirectoryAccessRules() { return PageDirectoryAccessRules; } public void setPageDirectoryAccessRules(List<PageDirectoryAccessRule> v) { PageDirectoryAccessRules = v; }
}
```

FILE: Permission.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.util.List;

@Entity
@Table(name = "Permission", schema = "{{schema}}")
public class Permission {
    @Id @GeneratedValue(strategy = GenerationType.IDENTITY) @Column(name = "PermissionId") private int PermissionId;
    @Column(name = "EntityDefinitionCode") private String EntityDefinitionCode;
    @Column(name = "PermissionCode") private String PermissionCode;
    @OneToMany(mappedBy = "Permission") private List<RolePermission> RolePermissions;

    public int getPermissionId() { return PermissionId; } public void setPermissionId(int v) { PermissionId = v; }
    public String getEntityDefinitionCode() { return EntityDefinitionCode; } public void setEntityDefinitionCode(String v) { EntityDefinitionCode = v; }
    public String getPermissionCode() { return PermissionCode; } public void setPermissionCode(String v) { PermissionCode = v; }
    public List<RolePermission> getRolePermissions() { return RolePermissions; } public void setRolePermissions(List<RolePermission> v) { RolePermissions = v; }
}
```

FILE: RolePermission.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;

@Entity
@Table(name = "RolePermission", schema = "{{schema}}")
@IdClass(RolePermissionKey.class)
public class RolePermission {
    @Id @Column(name = "RoleId") private int RoleId;
    @ManyToOne @JoinColumn(name = "RoleId", insertable = false, updatable = false) private Role Role;
    @Id @Column(name = "PermissionId") private int PermissionId;
    @ManyToOne @JoinColumn(name = "PermissionId", insertable = false, updatable = false) private Permission Permission;

    public int getRoleId() { return RoleId; } public void setRoleId(int v) { RoleId = v; }
    public Role getRole() { return Role; } public void setRole(Role v) { Role = v; }
    public int getPermissionId() { return PermissionId; } public void setPermissionId(int v) { PermissionId = v; }
    public Permission getPermission() { return Permission; } public void setPermission(Permission v) { Permission = v; }
}
```

FILE: RolePermissionKey.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import java.io.Serializable;

public class RolePermissionKey implements Serializable {
    public int RoleId;
    public int PermissionId;
    @Override public boolean equals(Object o) { return o instanceof RolePermissionKey k && k.RoleId == RoleId && k.PermissionId == PermissionId; }
    @Override public int hashCode() { return 31 * RoleId + PermissionId; }
}
```

FILE: EmailDomain.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.List;

@Entity
@Table(name = "EmailDomain", schema = "{{schema}}")
public class EmailDomain {
    @Id @GeneratedValue(strategy = GenerationType.IDENTITY) @Column(name = "EmailDomainId") private int EmailDomainId;
    @Column(name = "Name") private String Name;
    @Column(name = "NameHash") private byte[] NameHash;
    @Column(name = "CreateDate") private LocalDateTime CreateDate;
    @OneToMany(mappedBy = "EmailDomain") private List<User> Users;

    public int getEmailDomainId() { return EmailDomainId; } public void setEmailDomainId(int v) { EmailDomainId = v; }
    public String getName() { return Name; } public void setName(String v) { Name = v; }
    public byte[] getNameHash() { return NameHash; } public void setNameHash(byte[] v) { NameHash = v; }
    public LocalDateTime getCreateDate() { return CreateDate; } public void setCreateDate(LocalDateTime v) { CreateDate = v; }
    public List<User> getUsers() { return Users; } public void setUsers(List<User> v) { Users = v; }
}
```

FILE: Locale.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.util.List;

@Entity
@Table(name = "Locale", schema = "{{schema}}")
public class Locale {
    @Id @GeneratedValue(strategy = GenerationType.IDENTITY) @Column(name = "LocaleId") private int LocaleId;
    @Column(name = "ParentLocaleId") private Integer ParentLocaleId;
    @ManyToOne @JoinColumn(name = "ParentLocaleId", insertable = false, updatable = false) private Locale ParentLocale;
    @Column(name = "IETFLanguageTag") private String IETFLanguageTag;
    @Column(name = "LocaleName") private String LocaleName;
    @Column(name = "IsActive") private boolean IsActive;
    @OneToMany(mappedBy = "ParentLocale") private List<Locale> ChildLocales;

    public int getLocaleId() { return LocaleId; } public void setLocaleId(int v) { LocaleId = v; }
    public Integer getParentLocaleId() { return ParentLocaleId; } public void setParentLocaleId(Integer v) { ParentLocaleId = v; }
    public Locale getParentLocale() { return ParentLocale; } public void setParentLocale(Locale v) { ParentLocale = v; }
    public String getIETFLanguageTag() { return IETFLanguageTag; } public void setIETFLanguageTag(String v) { IETFLanguageTag = v; }
    public String getLocaleName() { return LocaleName; } public void setLocaleName(String v) { LocaleName = v; }
    public boolean getIsActive() { return IsActive; } public void setIsActive(boolean v) { IsActive = v; }
    public List<Locale> getChildLocales() { return ChildLocales; } public void setChildLocales(List<Locale> v) { ChildLocales = v; }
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
    @Id @GeneratedValue(strategy = GenerationType.IDENTITY) @Column(name = "TagId") private int TagId;
    @Column(name = "TagText") private String TagText;
    @Column(name = "CreateDate") private LocalDateTime CreateDate;

    public int getTagId() { return TagId; } public void setTagId(int v) { TagId = v; }
    public String getTagText() { return TagText; } public void setTagText(String v) { TagText = v; }
    public LocalDateTime getCreateDate() { return CreateDate; } public void setCreateDate(LocalDateTime v) { CreateDate = v; }
}
```

FILE: ImageAsset.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.List;

@Entity
@Table(name = "ImageAsset", schema = "{{schema}}")
public class ImageAsset {
    @Id @GeneratedValue(strategy = GenerationType.IDENTITY) @Column(name = "ImageAssetId") private int ImageAssetId;
    @Column(name = "FileName") private String FileName;
    @Column(name = "FileNameOnDisk") private String FileNameOnDisk;
    @Column(name = "FileExtension") private String FileExtension;
    @Column(name = "VerificationToken") private String VerificationToken;
    @Column(name = "WidthInPixels") private int WidthInPixels;
    @Column(name = "HeightInPixels") private int HeightInPixels;
    @Column(name = "ImageCropAnchorLocationId") private Integer DefaultAnchorLocation;
    @Column(name = "Title") private String Title;
    @Column(name = "FileSizeInBytes") private long FileSizeInBytes;
    @Column(name = "FileUpdateDate") private LocalDateTime FileUpdateDate;
    @Column(name = "CreateDate") private LocalDateTime CreateDate;
    @Column(name = "CreatorId") private int CreatorId;
    @ManyToOne @JoinColumn(name = "CreatorId", insertable = false, updatable = false) private User Creator;
    @Column(name = "UpdateDate") private LocalDateTime UpdateDate;
    @Column(name = "UpdaterId") private int UpdaterId;
    @ManyToOne @JoinColumn(name = "UpdaterId", insertable = false, updatable = false) private User Updater;
    @OneToMany(mappedBy = "ImageAsset") private List<ImageAssetGroupItem> ImageAssetGroupItems;
    @OneToMany(mappedBy = "ImageAsset") private List<ImageAssetTag> ImageAssetTags;

    public int getImageAssetId() { return ImageAssetId; } public void setImageAssetId(int v) { ImageAssetId = v; }
    public String getFileName() { return FileName; } public void setFileName(String v) { FileName = v; }
    public String getFileNameOnDisk() { return FileNameOnDisk; } public void setFileNameOnDisk(String v) { FileNameOnDisk = v; }
    public String getFileExtension() { return FileExtension; } public void setFileExtension(String v) { FileExtension = v; }
    public String getVerificationToken() { return VerificationToken; } public void setVerificationToken(String v) { VerificationToken = v; }
    public int getWidthInPixels() { return WidthInPixels; } public void setWidthInPixels(int v) { WidthInPixels = v; }
    public int getHeightInPixels() { return HeightInPixels; } public void setHeightInPixels(int v) { HeightInPixels = v; }
    public Integer getDefaultAnchorLocation() { return DefaultAnchorLocation; } public void setDefaultAnchorLocation(Integer v) { DefaultAnchorLocation = v; }
    public String getTitle() { return Title; } public void setTitle(String v) { Title = v; }
    public long getFileSizeInBytes() { return FileSizeInBytes; } public void setFileSizeInBytes(long v) { FileSizeInBytes = v; }
    public LocalDateTime getFileUpdateDate() { return FileUpdateDate; } public void setFileUpdateDate(LocalDateTime v) { FileUpdateDate = v; }
    public LocalDateTime getCreateDate() { return CreateDate; } public void setCreateDate(LocalDateTime v) { CreateDate = v; }
    public int getCreatorId() { return CreatorId; } public void setCreatorId(int v) { CreatorId = v; }
    public User getCreator() { return Creator; } public void setCreator(User v) { Creator = v; }
    public LocalDateTime getUpdateDate() { return UpdateDate; } public void setUpdateDate(LocalDateTime v) { UpdateDate = v; }
    public int getUpdaterId() { return UpdaterId; } public void setUpdaterId(int v) { UpdaterId = v; }
    public User getUpdater() { return Updater; } public void setUpdater(User v) { Updater = v; }
    public List<ImageAssetGroupItem> getImageAssetGroupItems() { return ImageAssetGroupItems; } public void setImageAssetGroupItems(List<ImageAssetGroupItem> v) { ImageAssetGroupItems = v; }
    public List<ImageAssetTag> getImageAssetTags() { return ImageAssetTags; } public void setImageAssetTags(List<ImageAssetTag> v) { ImageAssetTags = v; }
}
```

FILE: ImageAssetGroup.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.List;

@Entity
@Table(name = "ImageAssetGroup", schema = "{{schema}}")
public class ImageAssetGroup {
    @Id @GeneratedValue(strategy = GenerationType.IDENTITY) @Column(name = "ImageAssetGroupId") private int ImageAssetGroupId;
    @Column(name = "GroupName") private String GroupName;
    @Column(name = "ParentImageAssetGroupId") private Integer ParentImageAssetGroupId;
    @ManyToOne @JoinColumn(name = "ParentImageAssetGroupId", insertable = false, updatable = false) private ImageAssetGroup ParentImageAssetGroup;
    @Column(name = "CreateDate") private LocalDateTime CreateDate;
    @Column(name = "CreatorId") private int CreatorId;
    @ManyToOne @JoinColumn(name = "CreatorId", insertable = false, updatable = false) private User Creator;
    @OneToMany(mappedBy = "ImageAssetGroup") private List<ImageAssetGroupItem> ImageAssetGroupItems;
    @OneToMany(mappedBy = "ParentImageAssetGroup") private List<ImageAssetGroup> ChildImageAssetGroups;

    public int getImageAssetGroupId() { return ImageAssetGroupId; } public void setImageAssetGroupId(int v) { ImageAssetGroupId = v; }
    public String getGroupName() { return GroupName; } public void setGroupName(String v) { GroupName = v; }
    public Integer getParentImageAssetGroupId() { return ParentImageAssetGroupId; } public void setParentImageAssetGroupId(Integer v) { ParentImageAssetGroupId = v; }
    public ImageAssetGroup getParentImageAssetGroup() { return ParentImageAssetGroup; } public void setParentImageAssetGroup(ImageAssetGroup v) { ParentImageAssetGroup = v; }
    public LocalDateTime getCreateDate() { return CreateDate; } public void setCreateDate(LocalDateTime v) { CreateDate = v; }
    public int getCreatorId() { return CreatorId; } public void setCreatorId(int v) { CreatorId = v; }
    public User getCreator() { return Creator; } public void setCreator(User v) { Creator = v; }
    public List<ImageAssetGroupItem> getImageAssetGroupItems() { return ImageAssetGroupItems; } public void setImageAssetGroupItems(List<ImageAssetGroupItem> v) { ImageAssetGroupItems = v; }
    public List<ImageAssetGroup> getChildImageAssetGroups() { return ChildImageAssetGroups; } public void setChildImageAssetGroups(List<ImageAssetGroup> v) { ChildImageAssetGroups = v; }
}
```

FILE: ImageAssetGroupItem.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@Table(name = "ImageAssetGroupItem", schema = "{{schema}}")
@IdClass(ImageAssetGroupItemKey.class)
public class ImageAssetGroupItem {
    @Id @Column(name = "ImageAssetId") private int ImageAssetId;
    @ManyToOne @JoinColumn(name = "ImageAssetId", insertable = false, updatable = false) private ImageAsset ImageAsset;
    @Id @Column(name = "ImageAssetGroupId") private int ImageAssetGroupId;
    @ManyToOne @JoinColumn(name = "ImageAssetGroupId", insertable = false, updatable = false) private ImageAssetGroup ImageAssetGroup;
    @Column(name = "Ordering") private int Ordering;
    @Column(name = "CreateDate") private LocalDateTime CreateDate;
    @Column(name = "CreatorId") private int CreatorId;
    @ManyToOne @JoinColumn(name = "CreatorId", insertable = false, updatable = false) private User Creator;

    public int getImageAssetId() { return ImageAssetId; } public void setImageAssetId(int v) { ImageAssetId = v; }
    public ImageAsset getImageAsset() { return ImageAsset; } public void setImageAsset(ImageAsset v) { ImageAsset = v; }
    public int getImageAssetGroupId() { return ImageAssetGroupId; } public void setImageAssetGroupId(int v) { ImageAssetGroupId = v; }
    public ImageAssetGroup getImageAssetGroup() { return ImageAssetGroup; } public void setImageAssetGroup(ImageAssetGroup v) { ImageAssetGroup = v; }
    public int getOrdering() { return Ordering; } public void setOrdering(int v) { Ordering = v; }
    public LocalDateTime getCreateDate() { return CreateDate; } public void setCreateDate(LocalDateTime v) { CreateDate = v; }
    public int getCreatorId() { return CreatorId; } public void setCreatorId(int v) { CreatorId = v; }
    public User getCreator() { return Creator; } public void setCreator(User v) { Creator = v; }
}
```

FILE: ImageAssetGroupItemKey.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import java.io.Serializable;

public class ImageAssetGroupItemKey implements Serializable {
    public int ImageAssetId;
    public int ImageAssetGroupId;
    @Override public boolean equals(Object o) { return o instanceof ImageAssetGroupItemKey k && k.ImageAssetId == ImageAssetId && k.ImageAssetGroupId == ImageAssetGroupId; }
    @Override public int hashCode() { return 31 * ImageAssetId + ImageAssetGroupId; }
}
```

FILE: ImageAssetTag.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@Table(name = "ImageAssetTag", schema = "{{schema}}")
@IdClass(ImageAssetTagKey.class)
public class ImageAssetTag {
    @Id @Column(name = "ImageAssetId") private int ImageAssetId;
    @ManyToOne @JoinColumn(name = "ImageAssetId", insertable = false, updatable = false) private ImageAsset ImageAsset;
    @Id @Column(name = "TagId") private int TagId;
    @ManyToOne @JoinColumn(name = "TagId", insertable = false, updatable = false) private Tag Tag;
    @Column(name = "CreateDate") private LocalDateTime CreateDate;
    @Column(name = "CreatorId") private int CreatorId;
    @ManyToOne @JoinColumn(name = "CreatorId", insertable = false, updatable = false) private User Creator;

    public int getImageAssetId() { return ImageAssetId; } public void setImageAssetId(int v) { ImageAssetId = v; }
    public ImageAsset getImageAsset() { return ImageAsset; } public void setImageAsset(ImageAsset v) { ImageAsset = v; }
    public int getTagId() { return TagId; } public void setTagId(int v) { TagId = v; }
    public Tag getTag() { return Tag; } public void setTag(Tag v) { Tag = v; }
    public LocalDateTime getCreateDate() { return CreateDate; } public void setCreateDate(LocalDateTime v) { CreateDate = v; }
    public int getCreatorId() { return CreatorId; } public void setCreatorId(int v) { CreatorId = v; }
    public User getCreator() { return Creator; } public void setCreator(User v) { Creator = v; }
}
```

FILE: ImageAssetTagKey.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import java.io.Serializable;

public class ImageAssetTagKey implements Serializable {
    public int ImageAssetId;
    public int TagId;
    @Override public boolean equals(Object o) { return o instanceof ImageAssetTagKey k && k.ImageAssetId == ImageAssetId && k.TagId == TagId; }
    @Override public int hashCode() { return 31 * ImageAssetId + TagId; }
}
```

FILE: Page.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.List;

@Entity
@Table(name = "Page", schema = "{{schema}}")
public class Page {
    @Id @GeneratedValue(strategy = GenerationType.IDENTITY) @Column(name = "PageId") private int PageId;
    @Column(name = "PageDirectoryId") private int PageDirectoryId;
    @ManyToOne @JoinColumn(name = "PageDirectoryId", insertable = false, updatable = false) private PageDirectory PageDirectory;
    @Column(name = "LocaleId") private Integer LocaleId;
    @ManyToOne @JoinColumn(name = "LocaleId", insertable = false, updatable = false) private Locale Locale;
    @Column(name = "UrlPath") private String UrlPath;
    @Column(name = "PageTypeId") private int PageTypeId;
    @Column(name = "CustomEntityDefinitionCode") private String CustomEntityDefinitionCode;
    @Column(name = "PublishStatusCode") private String PublishStatusCode;
    @Column(name = "PublishDate") private LocalDateTime PublishDate;
    @Column(name = "LastPublishDate") private LocalDateTime LastPublishDate;
    @Column(name = "AccessRuleViolationActionId") private int AccessRuleViolationActionId;
    @Column(name = "UserAreaCodeForSignInRedirect") private String UserAreaCodeForSignInRedirect;
    @ManyToOne @JoinColumn(name = "UserAreaCodeForSignInRedirect", insertable = false, updatable = false) private UserArea UserAreaForSignInRedirect;
    @Column(name = "CreateDate") private LocalDateTime CreateDate;
    @Column(name = "CreatorId") private int CreatorId;
    @ManyToOne @JoinColumn(name = "CreatorId", insertable = false, updatable = false) private User Creator;
    @OneToMany(mappedBy = "Page") private List<PageGroupItem> PageGroupItems;
    @OneToMany(mappedBy = "Page") private List<PageTag> PageTags;
    @OneToMany(mappedBy = "Page") private List<PageVersion> PageVersions;
    @OneToMany(mappedBy = "Page") private List<PagePublishStatusQuery> PagePublishStatusQueries;
    @OneToMany(mappedBy = "Page") private List<PageAccessRule> AccessRules;

    public int getPageId() { return PageId; } public void setPageId(int v) { PageId = v; }
    public int getPageDirectoryId() { return PageDirectoryId; } public void setPageDirectoryId(int v) { PageDirectoryId = v; }
    public PageDirectory getPageDirectory() { return PageDirectory; } public void setPageDirectory(PageDirectory v) { PageDirectory = v; }
    public Integer getLocaleId() { return LocaleId; } public void setLocaleId(Integer v) { LocaleId = v; }
    public Locale getLocale() { return Locale; } public void setLocale(Locale v) { Locale = v; }
    public String getUrlPath() { return UrlPath; } public void setUrlPath(String v) { UrlPath = v; }
    public int getPageTypeId() { return PageTypeId; } public void setPageTypeId(int v) { PageTypeId = v; }
    public String getCustomEntityDefinitionCode() { return CustomEntityDefinitionCode; } public void setCustomEntityDefinitionCode(String v) { CustomEntityDefinitionCode = v; }
    public String getPublishStatusCode() { return PublishStatusCode; } public void setPublishStatusCode(String v) { PublishStatusCode = v; }
    public LocalDateTime getPublishDate() { return PublishDate; } public void setPublishDate(LocalDateTime v) { PublishDate = v; }
    public LocalDateTime getLastPublishDate() { return LastPublishDate; } public void setLastPublishDate(LocalDateTime v) { LastPublishDate = v; }
    public int getAccessRuleViolationActionId() { return AccessRuleViolationActionId; } public void setAccessRuleViolationActionId(int v) { AccessRuleViolationActionId = v; }
    public String getUserAreaCodeForSignInRedirect() { return UserAreaCodeForSignInRedirect; } public void setUserAreaCodeForSignInRedirect(String v) { UserAreaCodeForSignInRedirect = v; }
    public UserArea getUserAreaForSignInRedirect() { return UserAreaForSignInRedirect; } public void setUserAreaForSignInRedirect(UserArea v) { UserAreaForSignInRedirect = v; }
    public LocalDateTime getCreateDate() { return CreateDate; } public void setCreateDate(LocalDateTime v) { CreateDate = v; }
    public int getCreatorId() { return CreatorId; } public void setCreatorId(int v) { CreatorId = v; }
    public User getCreator() { return Creator; } public void setCreator(User v) { Creator = v; }
    public List<PageGroupItem> getPageGroupItems() { return PageGroupItems; } public void setPageGroupItems(List<PageGroupItem> v) { PageGroupItems = v; }
    public List<PageTag> getPageTags() { return PageTags; } public void setPageTags(List<PageTag> v) { PageTags = v; }
    public List<PageVersion> getPageVersions() { return PageVersions; } public void setPageVersions(List<PageVersion> v) { PageVersions = v; }
    public List<PagePublishStatusQuery> getPagePublishStatusQueries() { return PagePublishStatusQueries; } public void setPagePublishStatusQueries(List<PagePublishStatusQuery> v) { PagePublishStatusQueries = v; }
    public List<PageAccessRule> getAccessRules() { return AccessRules; } public void setAccessRules(List<PageAccessRule> v) { AccessRules = v; }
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
    @Id @GeneratedValue(strategy = GenerationType.IDENTITY) @Column(name = "PageAccessRuleId") private int PageAccessRuleId;
    @Column(name = "PageId") private int PageId;
    @ManyToOne @JoinColumn(name = "PageId", insertable = false, updatable = false) private Page Page;
    @Column(name = "UserAreaCode") private String UserAreaCode;
    @ManyToOne @JoinColumn(name = "UserAreaCode", insertable = false, updatable = false) private UserArea UserArea;
    @Column(name = "RoleId") private Integer RoleId;
    @ManyToOne @JoinColumn(name = "RoleId", insertable = false, updatable = false) private Role Role;
    @Column(name = "CreateDate") private LocalDateTime CreateDate;
    @Column(name = "CreatorId") private int CreatorId;
    @ManyToOne @JoinColumn(name = "CreatorId", insertable = false, updatable = false) private User Creator;

    public int getPageAccessRuleId() { return PageAccessRuleId; } public void setPageAccessRuleId(int v) { PageAccessRuleId = v; }
    public int getPageId() { return PageId; } public void setPageId(int v) { PageId = v; }
    public Page getPage() { return Page; } public void setPage(Page v) { Page = v; }
    public String getUserAreaCode() { return UserAreaCode; } public void setUserAreaCode(String v) { UserAreaCode = v; }
    public UserArea getUserArea() { return UserArea; } public void setUserArea(UserArea v) { UserArea = v; }
    public Integer getRoleId() { return RoleId; } public void setRoleId(Integer v) { RoleId = v; }
    public Role getRole() { return Role; } public void setRole(Role v) { Role = v; }
    public LocalDateTime getCreateDate() { return CreateDate; } public void setCreateDate(LocalDateTime v) { CreateDate = v; }
    public int getCreatorId() { return CreatorId; } public void setCreatorId(int v) { CreatorId = v; }
    public User getCreator() { return Creator; } public void setCreator(User v) { Creator = v; }
}
```

FILE: PageBlockType.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.List;

@Entity
@Table(name = "PageBlockType", schema = "{{schema}}")
public class PageBlockType {
    @Id @GeneratedValue(strategy = GenerationType.IDENTITY) @Column(name = "PageBlockTypeId") private int PageBlockTypeId;
    @Column(name = "Name") private String Name;
    @Column(name = "Description") private String Description;
    @Column(name = "FileName") private String FileName;
    @Column(name = "IsArchived") private boolean IsArchived;
    @Column(name = "CreateDate") private LocalDateTime CreateDate;
    @Column(name = "UpdateDate") private LocalDateTime UpdateDate;
    @OneToMany(mappedBy = "PageBlockType") private List<PageBlockTypeTemplate> PageBlockTemplates;
    @OneToMany(mappedBy = "PageBlockType") private List<PageVersionBlock> PageVersionBlocks;

    public int getPageBlockTypeId() { return PageBlockTypeId; } public void setPageBlockTypeId(int v) { PageBlockTypeId = v; }
    public String getName() { return Name; } public void setName(String v) { Name = v; }
    public String getDescription() { return Description; } public void setDescription(String v) { Description = v; }
    public String getFileName() { return FileName; } public void setFileName(String v) { FileName = v; }
    public boolean getIsArchived() { return IsArchived; } public void setIsArchived(boolean v) { IsArchived = v; }
    public LocalDateTime getCreateDate() { return CreateDate; } public void setCreateDate(LocalDateTime v) { CreateDate = v; }
    public LocalDateTime getUpdateDate() { return UpdateDate; } public void setUpdateDate(LocalDateTime v) { UpdateDate = v; }
    public List<PageBlockTypeTemplate> getPageBlockTemplates() { return PageBlockTemplates; } public void setPageBlockTemplates(List<PageBlockTypeTemplate> v) { PageBlockTemplates = v; }
    public List<PageVersionBlock> getPageVersionBlocks() { return PageVersionBlocks; } public void setPageVersionBlocks(List<PageVersionBlock> v) { PageVersionBlocks = v; }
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
    @Id @GeneratedValue(strategy = GenerationType.IDENTITY) @Column(name = "PageBlockTypeTemplateId") private int PageBlockTypeTemplateId;
    @Column(name = "PageBlockTypeId") private int PageBlockTypeId;
    @ManyToOne @JoinColumn(name = "PageBlockTypeId", insertable = false, updatable = false) private PageBlockType PageBlockType;
    @Column(name = "Name") private String Name;
    @Column(name = "Description") private String Description;
    @Column(name = "FileName") private String FileName;
    @Column(name = "CreateDate") private LocalDateTime CreateDate;

    public int getPageBlockTypeTemplateId() { return PageBlockTypeTemplateId; } public void setPageBlockTypeTemplateId(int v) { PageBlockTypeTemplateId = v; }
    public int getPageBlockTypeId() { return PageBlockTypeId; } public void setPageBlockTypeId(int v) { PageBlockTypeId = v; }
    public PageBlockType getPageBlockType() { return PageBlockType; } public void setPageBlockType(PageBlockType v) { PageBlockType = v; }
    public String getName() { return Name; } public void setName(String v) { Name = v; }
    public String getDescription() { return Description; } public void setDescription(String v) { Description = v; }
    public String getFileName() { return FileName; } public void setFileName(String v) { FileName = v; }
    public LocalDateTime getCreateDate() { return CreateDate; } public void setCreateDate(LocalDateTime v) { CreateDate = v; }
}
```

FILE: PageDirectory.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.List;

@Entity
@Table(name = "PageDirectory", schema = "{{schema}}")
public class PageDirectory {
    @Id @GeneratedValue(strategy = GenerationType.IDENTITY) @Column(name = "PageDirectoryId") private int PageDirectoryId;
    @Column(name = "ParentPageDirectoryId") private Integer ParentPageDirectoryId;
    @ManyToOne @JoinColumn(name = "ParentPageDirectoryId", insertable = false, updatable = false) private PageDirectory ParentPageDirectory;
    @Column(name = "Name") private String Name;
    @Column(name = "UrlPath") private String UrlPath;
    @Column(name = "AccessRuleViolationActionId") private Integer AccessRuleViolationActionId;
    @Column(name = "UserAreaCodeForSignInRedirect") private String UserAreaCodeForSignInRedirect;
    @ManyToOne @JoinColumn(name = "UserAreaCodeForSignInRedirect", insertable = false, updatable = false) private UserArea UserAreaForSignInRedirect;
    @Column(name = "CreateDate") private LocalDateTime CreateDate;
    @Column(name = "CreatorId") private int CreatorId;
    @ManyToOne @JoinColumn(name = "CreatorId", insertable = false, updatable = false) private User Creator;
    @OneToMany(mappedBy = "PageDirectory") private List<Page> Pages;
    @OneToMany(mappedBy = "ParentPageDirectory") private List<PageDirectory> ChildPageDirectories;
    @OneToMany(mappedBy = "PageDirectory") private List<PageDirectoryLocale> PageDirectoryLocales;
    @OneToMany(mappedBy = "PageDirectory") private List<PageDirectoryAccessRule> AccessRules;
    @OneToMany(mappedBy = "DescendantPageDirectory") private List<PageDirectoryClosure> AncestorPageDirectories;
    @OneToMany(mappedBy = "AncestorPageDirectory") private List<PageDirectoryClosure> DescendantPageDirectories;
    @OneToOne(mappedBy = "PageDirectory") private PageDirectoryPath PageDirectoryPath;

    public int getPageDirectoryId() { return PageDirectoryId; } public void setPageDirectoryId(int v) { PageDirectoryId = v; }
    public Integer getParentPageDirectoryId() { return ParentPageDirectoryId; } public void setParentPageDirectoryId(Integer v) { ParentPageDirectoryId = v; }
    public PageDirectory getParentPageDirectory() { return ParentPageDirectory; } public void setParentPageDirectory(PageDirectory v) { ParentPageDirectory = v; }
    public String getName() { return Name; } public void setName(String v) { Name = v; }
    public String getUrlPath() { return UrlPath; } public void setUrlPath(String v) { UrlPath = v; }
    public Integer getAccessRuleViolationActionId() { return AccessRuleViolationActionId; } public void setAccessRuleViolationActionId(Integer v) { AccessRuleViolationActionId = v; }
    public String getUserAreaCodeForSignInRedirect() { return UserAreaCodeForSignInRedirect; } public void setUserAreaCodeForSignInRedirect(String v) { UserAreaCodeForSignInRedirect = v; }
    public UserArea getUserAreaForSignInRedirect() { return UserAreaForSignInRedirect; } public void setUserAreaForSignInRedirect(UserArea v) { UserAreaForSignInRedirect = v; }
    public LocalDateTime getCreateDate() { return CreateDate; } public void setCreateDate(LocalDateTime v) { CreateDate = v; }
    public int getCreatorId() { return CreatorId; } public void setCreatorId(int v) { CreatorId = v; }
    public User getCreator() { return Creator; } public void setCreator(User v) { Creator = v; }
    public List<Page> getPages() { return Pages; } public void setPages(List<Page> v) { Pages = v; }
    public List<PageDirectory> getChildPageDirectories() { return ChildPageDirectories; } public void setChildPageDirectories(List<PageDirectory> v) { ChildPageDirectories = v; }
    public List<PageDirectoryLocale> getPageDirectoryLocales() { return PageDirectoryLocales; } public void setPageDirectoryLocales(List<PageDirectoryLocale> v) { PageDirectoryLocales = v; }
    public List<PageDirectoryAccessRule> getAccessRules() { return AccessRules; } public void setAccessRules(List<PageDirectoryAccessRule> v) { AccessRules = v; }
    public List<PageDirectoryClosure> getAncestorPageDirectories() { return AncestorPageDirectories; } public void setAncestorPageDirectories(List<PageDirectoryClosure> v) { AncestorPageDirectories = v; }
    public List<PageDirectoryClosure> getDescendantPageDirectories() { return DescendantPageDirectories; } public void setDescendantPageDirectories(List<PageDirectoryClosure> v) { DescendantPageDirectories = v; }
    public PageDirectoryPath getPageDirectoryPath() { return PageDirectoryPath; } public void setPageDirectoryPath(PageDirectoryPath v) { PageDirectoryPath = v; }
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
    @Id @GeneratedValue(strategy = GenerationType.IDENTITY) @Column(name = "PageDirectoryAccessRuleId") private int PageDirectoryAccessRuleId;
    @Column(name = "PageDirectoryId") private int PageDirectoryId;
    @ManyToOne @JoinColumn(name = "PageDirectoryId", insertable = false, updatable = false) private PageDirectory PageDirectory;
    @Column(name = "UserAreaCode") private String UserAreaCode;
    @ManyToOne @JoinColumn(name = "UserAreaCode", insertable = false, updatable = false) private UserArea UserArea;
    @Column(name = "RoleId") private Integer RoleId;
    @ManyToOne @JoinColumn(name = "RoleId", insertable = false, updatable = false) private Role Role;
    @Column(name = "CreateDate") private LocalDateTime CreateDate;
    @Column(name = "CreatorId") private int CreatorId;
    @ManyToOne @JoinColumn(name = "CreatorId", insertable = false, updatable = false) private User Creator;

    public int getPageDirectoryAccessRuleId() { return PageDirectoryAccessRuleId; } public void setPageDirectoryAccessRuleId(int v) { PageDirectoryAccessRuleId = v; }
    public int getPageDirectoryId() { return PageDirectoryId; } public void setPageDirectoryId(int v) { PageDirectoryId = v; }
    public PageDirectory getPageDirectory() { return PageDirectory; } public void setPageDirectory(PageDirectory v) { PageDirectory = v; }
    public String getUserAreaCode() { return UserAreaCode; } public void setUserAreaCode(String v) { UserAreaCode = v; }
    public UserArea getUserArea() { return UserArea; } public void setUserArea(UserArea v) { UserArea = v; }
    public Integer getRoleId() { return RoleId; } public void setRoleId(Integer v) { RoleId = v; }
    public Role getRole() { return Role; } public void setRole(Role v) { Role = v; }
    public LocalDateTime getCreateDate() { return CreateDate; } public void setCreateDate(LocalDateTime v) { CreateDate = v; }
    public int getCreatorId() { return CreatorId; } public void setCreatorId(int v) { CreatorId = v; }
    public User getCreator() { return Creator; } public void setCreator(User v) { Creator = v; }
}
```

FILE: PageDirectoryClosure.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;

@Entity
@Table(name = "PageDirectoryClosure", schema = "{{schema}}")
@IdClass(PageDirectoryClosureKey.class)
public class PageDirectoryClosure {
    @Id @Column(name = "AncestorPageDirectoryId") private int AncestorPageDirectoryId;
    @ManyToOne @JoinColumn(name = "AncestorPageDirectoryId", insertable = false, updatable = false) private PageDirectory AncestorPageDirectory;
    @Id @Column(name = "DescendantPageDirectoryId") private int DescendantPageDirectoryId;
    @ManyToOne @JoinColumn(name = "DescendantPageDirectoryId", insertable = false, updatable = false) private PageDirectory DescendantPageDirectory;
    @Column(name = "Distance") private int Distance;

    public int getAncestorPageDirectoryId() { return AncestorPageDirectoryId; } public void setAncestorPageDirectoryId(int v) { AncestorPageDirectoryId = v; }
    public PageDirectory getAncestorPageDirectory() { return AncestorPageDirectory; } public void setAncestorPageDirectory(PageDirectory v) { AncestorPageDirectory = v; }
    public int getDescendantPageDirectoryId() { return DescendantPageDirectoryId; } public void setDescendantPageDirectoryId(int v) { DescendantPageDirectoryId = v; }
    public PageDirectory getDescendantPageDirectory() { return DescendantPageDirectory; } public void setDescendantPageDirectory(PageDirectory v) { DescendantPageDirectory = v; }
    public int getDistance() { return Distance; } public void setDistance(int v) { Distance = v; }
}
```

FILE: PageDirectoryClosureKey.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import java.io.Serializable;

public class PageDirectoryClosureKey implements Serializable {
    public int AncestorPageDirectoryId;
    public int DescendantPageDirectoryId;
    @Override public boolean equals(Object o) { return o instanceof PageDirectoryClosureKey k && k.AncestorPageDirectoryId == AncestorPageDirectoryId && k.DescendantPageDirectoryId == DescendantPageDirectoryId; }
    @Override public int hashCode() { return 31 * AncestorPageDirectoryId + DescendantPageDirectoryId; }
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
    @Id @GeneratedValue(strategy = GenerationType.IDENTITY) @Column(name = "PageDirectoryLocaleId") private int PageDirectoryLocaleId;
    @Column(name = "PageDirectoryId") private int PageDirectoryId;
    @ManyToOne @JoinColumn(name = "PageDirectoryId", insertable = false, updatable = false) private PageDirectory PageDirectory;
    @Column(name = "LocaleId") private int LocaleId;
    @ManyToOne @JoinColumn(name = "LocaleId", insertable = false, updatable = false) private Locale Locale;
    @Column(name = "UrlPath") private String UrlPath;
    @Column(name = "CreateDate") private LocalDateTime CreateDate;
    @Column(name = "CreatorId") private int CreatorId;
    @ManyToOne @JoinColumn(name = "CreatorId", insertable = false, updatable = false) private User Creator;

    public int getPageDirectoryLocaleId() { return PageDirectoryLocaleId; } public void setPageDirectoryLocaleId(int v) { PageDirectoryLocaleId = v; }
    public int getPageDirectoryId() { return PageDirectoryId; } public void setPageDirectoryId(int v) { PageDirectoryId = v; }
    public PageDirectory getPageDirectory() { return PageDirectory; } public void setPageDirectory(PageDirectory v) { PageDirectory = v; }
    public int getLocaleId() { return LocaleId; } public void setLocaleId(int v) { LocaleId = v; }
    public Locale getLocale() { return Locale; } public void setLocale(Locale v) { Locale = v; }
    public String getUrlPath() { return UrlPath; } public void setUrlPath(String v) { UrlPath = v; }
    public LocalDateTime getCreateDate() { return CreateDate; } public void setCreateDate(LocalDateTime v) { CreateDate = v; }
    public int getCreatorId() { return CreatorId; } public void setCreatorId(int v) { CreatorId = v; }
    public User getCreator() { return Creator; } public void setCreator(User v) { Creator = v; }
}
```

FILE: PageDirectoryPath.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;

@Entity
@Table(name = "PageDirectoryPath", schema = "{{schema}}")
public class PageDirectoryPath {
    @Id @Column(name = "PageDirectoryId") private int PageDirectoryId;
    @OneToOne @JoinColumn(name = "PageDirectoryId", insertable = false, updatable = false) private PageDirectory PageDirectory;
    @Column(name = "Depth") private int Depth;
    @Column(name = "FullUrlPath") private String FullUrlPath;

    public int getPageDirectoryId() { return PageDirectoryId; } public void setPageDirectoryId(int v) { PageDirectoryId = v; }
    public PageDirectory getPageDirectory() { return PageDirectory; } public void setPageDirectory(PageDirectory v) { PageDirectory = v; }
    public int getDepth() { return Depth; } public void setDepth(int v) { Depth = v; }
    public String getFullUrlPath() { return FullUrlPath; } public void setFullUrlPath(String v) { FullUrlPath = v; }
}
```

FILE: PageGroup.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.List;

@Entity
@Table(name = "PageGroup", schema = "{{schema}}")
public class PageGroup {
    @Id @GeneratedValue(strategy = GenerationType.IDENTITY) @Column(name = "PageGroupId") private int PageGroupId;
    @Column(name = "GroupName") private String GroupName;
    @Column(name = "ParentPageGroupId") private Integer ParentGroupId;
    @ManyToOne @JoinColumn(name = "ParentPageGroupId", insertable = false, updatable = false) private PageGroup ParentPageGroup;
    @Column(name = "CreateDate") private LocalDateTime CreateDate;
    @Column(name = "CreatorId") private int CreatorId;
    @ManyToOne @JoinColumn(name = "CreatorId", insertable = false, updatable = false) private User Creator;
    @OneToMany(mappedBy = "PageGroup") private List<PageGroupItem> PageGroupItems;
    @OneToMany(mappedBy = "ParentPageGroup") private List<PageGroup> ChildPageGroups;

    public int getPageGroupId() { return PageGroupId; } public void setPageGroupId(int v) { PageGroupId = v; }
    public String getGroupName() { return GroupName; } public void setGroupName(String v) { GroupName = v; }
    public Integer getParentGroupId() { return ParentGroupId; } public void setParentGroupId(Integer v) { ParentGroupId = v; }
    public PageGroup getParentPageGroup() { return ParentPageGroup; } public void setParentPageGroup(PageGroup v) { ParentPageGroup = v; }
    public LocalDateTime getCreateDate() { return CreateDate; } public void setCreateDate(LocalDateTime v) { CreateDate = v; }
    public int getCreatorId() { return CreatorId; } public void setCreatorId(int v) { CreatorId = v; }
    public User getCreator() { return Creator; } public void setCreator(User v) { Creator = v; }
    public List<PageGroupItem> getPageGroupItems() { return PageGroupItems; } public void setPageGroupItems(List<PageGroupItem> v) { PageGroupItems = v; }
    public List<PageGroup> getChildPageGroups() { return ChildPageGroups; } public void setChildPageGroups(List<PageGroup> v) { ChildPageGroups = v; }
}
```

FILE: PageGroupItem.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@Table(name = "PageGroupItem", schema = "{{schema}}")
@IdClass(PageGroupItemKey.class)
public class PageGroupItem {
    @Id @Column(name = "PageId") private int PageId;
    @ManyToOne @JoinColumn(name = "PageId", insertable = false, updatable = false) private Page Page;
    @Id @Column(name = "PageGroupId") private int PageGroupId;
    @ManyToOne @JoinColumn(name = "PageGroupId", insertable = false, updatable = false) private PageGroup PageGroup;
    @Column(name = "Ordering") private int Ordering;
    @Column(name = "CreateDate") private LocalDateTime CreateDate;
    @Column(name = "CreatorId") private int CreatorId;
    @ManyToOne @JoinColumn(name = "CreatorId", insertable = false, updatable = false) private User Creator;

    public int getPageId() { return PageId; } public void setPageId(int v) { PageId = v; }
    public Page getPage() { return Page; } public void setPage(Page v) { Page = v; }
    public int getPageGroupId() { return PageGroupId; } public void setPageGroupId(int v) { PageGroupId = v; }
    public PageGroup getPageGroup() { return PageGroup; } public void setPageGroup(PageGroup v) { PageGroup = v; }
    public int getOrdering() { return Ordering; } public void setOrdering(int v) { Ordering = v; }
    public LocalDateTime getCreateDate() { return CreateDate; } public void setCreateDate(LocalDateTime v) { CreateDate = v; }
    public int getCreatorId() { return CreatorId; } public void setCreatorId(int v) { CreatorId = v; }
    public User getCreator() { return Creator; } public void setCreator(User v) { Creator = v; }
}
```

FILE: PageGroupItemKey.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import java.io.Serializable;

public class PageGroupItemKey implements Serializable {
    public int PageId;
    public int PageGroupId;
    @Override public boolean equals(Object o) { return o instanceof PageGroupItemKey k && k.PageId == PageId && k.PageGroupId == PageGroupId; }
    @Override public int hashCode() { return 31 * PageId + PageGroupId; }
}
```

FILE: PagePublishStatusQuery.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;

@Entity
@Table(name = "PagePublishStatusQuery", schema = "{{schema}}")
@IdClass(PagePublishStatusQueryKey.class)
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
}
```

FILE: PagePublishStatusQueryKey.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import java.io.Serializable;

public class PagePublishStatusQueryKey implements Serializable {
    public int PageId;
    public short PublishStatusQueryId;
    @Override public boolean equals(Object o) { return o instanceof PagePublishStatusQueryKey k && k.PageId == PageId && k.PublishStatusQueryId == PublishStatusQueryId; }
    @Override public int hashCode() { return 31 * PageId + PublishStatusQueryId; }
}
```

FILE: PageTag.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@Table(name = "PageTag", schema = "{{schema}}")
@IdClass(PageTagKey.class)
public class PageTag {
    @Id @Column(name = "PageId") private int PageId;
    @ManyToOne @JoinColumn(name = "PageId", insertable = false, updatable = false) private Page Page;
    @Id @Column(name = "TagId") private int TagId;
    @ManyToOne @JoinColumn(name = "TagId", insertable = false, updatable = false) private Tag Tag;
    @Column(name = "CreateDate") private LocalDateTime CreateDate;
    @Column(name = "CreatorId") private int CreatorId;
    @ManyToOne @JoinColumn(name = "CreatorId", insertable = false, updatable = false) private User Creator;

    public int getPageId() { return PageId; } public void setPageId(int v) { PageId = v; }
    public Page getPage() { return Page; } public void setPage(Page v) { Page = v; }
    public int getTagId() { return TagId; } public void setTagId(int v) { TagId = v; }
    public Tag getTag() { return Tag; } public void setTag(Tag v) { Tag = v; }
    public LocalDateTime getCreateDate() { return CreateDate; } public void setCreateDate(LocalDateTime v) { CreateDate = v; }
    public int getCreatorId() { return CreatorId; } public void setCreatorId(int v) { CreatorId = v; }
    public User getCreator() { return Creator; } public void setCreator(User v) { Creator = v; }
}
```

FILE: PageTagKey.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import java.io.Serializable;

public class PageTagKey implements Serializable {
    public int PageId;
    public int TagId;
    @Override public boolean equals(Object o) { return o instanceof PageTagKey k && k.PageId == PageId && k.TagId == TagId; }
    @Override public int hashCode() { return 31 * PageId + TagId; }
}
```

FILE: PageTemplate.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.List;

@Entity
@Table(name = "PageTemplate", schema = "{{schema}}")
public class PageTemplate {
    @Id @GeneratedValue(strategy = GenerationType.IDENTITY) @Column(name = "PageTemplateId") private int PageTemplateId;
    @Column(name = "PageTypeId") private int PageTypeId;
    @Column(name = "FileName") private String FileName;
    @Column(name = "FullPath") private String FullPath;
    @Column(name = "Name") private String Name;
    @Column(name = "Description") private String Description;
    @Column(name = "CustomEntityDefinitionCode") private String CustomEntityDefinitionCode;
    @Column(name = "CustomEntityModelType") private String CustomEntityModelType;
    @Column(name = "IsArchived") private boolean IsArchived;
    @Column(name = "CreateDate") private LocalDateTime CreateDate;
    @Column(name = "UpdateDate") private LocalDateTime UpdateDate;
    @OneToMany(mappedBy = "PageTemplate") private List<PageTemplateRegion> PageTemplateRegions;
    @OneToMany(mappedBy = "PageTemplate") private List<PageVersion> PageVersions;

    public int getPageTemplateId() { return PageTemplateId; } public void setPageTemplateId(int v) { PageTemplateId = v; }
    public int getPageTypeId() { return PageTypeId; } public void setPageTypeId(int v) { PageTypeId = v; }
    public String getFileName() { return FileName; } public void setFileName(String v) { FileName = v; }
    public String getFullPath() { return FullPath; } public void setFullPath(String v) { FullPath = v; }
    public String getName() { return Name; } public void setName(String v) { Name = v; }
    public String getDescription() { return Description; } public void setDescription(String v) { Description = v; }
    public String getCustomEntityDefinitionCode() { return CustomEntityDefinitionCode; } public void setCustomEntityDefinitionCode(String v) { CustomEntityDefinitionCode = v; }
    public String getCustomEntityModelType() { return CustomEntityModelType; } public void setCustomEntityModelType(String v) { CustomEntityModelType = v; }
    public boolean getIsArchived() { return IsArchived; } public void setIsArchived(boolean v) { IsArchived = v; }
    public LocalDateTime getCreateDate() { return CreateDate; } public void setCreateDate(LocalDateTime v) { CreateDate = v; }
    public LocalDateTime getUpdateDate() { return UpdateDate; } public void setUpdateDate(LocalDateTime v) { UpdateDate = v; }
    public List<PageTemplateRegion> getPageTemplateRegions() { return PageTemplateRegions; } public void setPageTemplateRegions(List<PageTemplateRegion> v) { PageTemplateRegions = v; }
    public List<PageVersion> getPageVersions() { return PageVersions; } public void setPageVersions(List<PageVersion> v) { PageVersions = v; }
}
```

FILE: PageTemplateRegion.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.List;

@Entity
@Table(name = "PageTemplateRegion", schema = "{{schema}}")
public class PageTemplateRegion {
    @Id @GeneratedValue(strategy = GenerationType.IDENTITY) @Column(name = "PageTemplateRegionId") private int PageTemplateRegionId;
    @Column(name = "PageTemplateId") private int PageTemplateId;
    @ManyToOne @JoinColumn(name = "PageTemplateId", insertable = false, updatable = false) private PageTemplate PageTemplate;
    @Column(name = "Name") private String Name;
    @Column(name = "IsCustomEntityRegion") private boolean IsCustomEntityRegion;
    @Column(name = "CreateDate") private LocalDateTime CreateDate;
    @Column(name = "UpdateDate") private LocalDateTime UpdateDate;
    @OneToMany(mappedBy = "PageTemplateRegion") private List<PageVersionBlock> PageVersionBlocks;

    public int getPageTemplateRegionId() { return PageTemplateRegionId; } public void setPageTemplateRegionId(int v) { PageTemplateRegionId = v; }
    public int getPageTemplateId() { return PageTemplateId; } public void setPageTemplateId(int v) { PageTemplateId = v; }
    public PageTemplate getPageTemplate() { return PageTemplate; } public void setPageTemplate(PageTemplate v) { PageTemplate = v; }
    public String getName() { return Name; } public void setName(String v) { Name = v; }
    public boolean getIsCustomEntityRegion() { return IsCustomEntityRegion; } public void setIsCustomEntityRegion(boolean v) { IsCustomEntityRegion = v; }
    public LocalDateTime getCreateDate() { return CreateDate; } public void setCreateDate(LocalDateTime v) { CreateDate = v; }
    public LocalDateTime getUpdateDate() { return UpdateDate; } public void setUpdateDate(LocalDateTime v) { UpdateDate = v; }
    public List<PageVersionBlock> getPageVersionBlocks() { return PageVersionBlocks; } public void setPageVersionBlocks(List<PageVersionBlock> v) { PageVersionBlocks = v; }
}
```

FILE: PageVersion.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.List;

@Entity
@Table(name = "PageVersion", schema = "{{schema}}")
public class PageVersion {
    @Id @GeneratedValue(strategy = GenerationType.IDENTITY) @Column(name = "PageVersionId") private int PageVersionId;
    @Column(name = "PageId") private int PageId;
    @ManyToOne @JoinColumn(name = "PageId", insertable = false, updatable = false) private Page Page;
    @Column(name = "PageTemplateId") private int PageTemplateId;
    @ManyToOne @JoinColumn(name = "PageTemplateId", insertable = false, updatable = false) private PageTemplate PageTemplate;
    @Column(name = "DisplayVersion") private int DisplayVersion;
    @Column(name = "Title") private String Title;
    @Column(name = "MetaDescription") private String MetaDescription;
    @Column(name = "WorkFlowStatusId") private int WorkFlowStatusId;
    @Column(name = "ExcludeFromSitemap") private boolean ExcludeFromSitemap;
    @Column(name = "OpenGraphTitle") private String OpenGraphTitle;
    @Column(name = "OpenGraphDescription") private String OpenGraphDescription;
    @Column(name = "OpenGraphImageId") private Integer OpenGraphImageId;
    @ManyToOne @JoinColumn(name = "OpenGraphImageId", insertable = false, updatable = false) private ImageAsset OpenGraphImageAsset;
    @Column(name = "CreateDate") private LocalDateTime CreateDate;
    @Column(name = "CreatorId") private int CreatorId;
    @ManyToOne @JoinColumn(name = "CreatorId", insertable = false, updatable = false) private User Creator;
    @OneToMany(mappedBy = "PageVersion") private List<PagePublishStatusQuery> PagePublishStatusQueries;
    @OneToMany(mappedBy = "PageVersion") private List<PageVersionBlock> PageVersionBlocks;

    public int getPageVersionId() { return PageVersionId; } public void setPageVersionId(int v) { PageVersionId = v; }
    public int getPageId() { return PageId; } public void setPageId(int v) { PageId = v; }
    public Page getPage() { return Page; } public void setPage(Page v) { Page = v; }
    public int getPageTemplateId() { return PageTemplateId; } public void setPageTemplateId(int v) { PageTemplateId = v; }
    public PageTemplate getPageTemplate() { return PageTemplate; } public void setPageTemplate(PageTemplate v) { PageTemplate = v; }
    public int getDisplayVersion() { return DisplayVersion; } public void setDisplayVersion(int v) { DisplayVersion = v; }
    public String getTitle() { return Title; } public void setTitle(String v) { Title = v; }
    public String getMetaDescription() { return MetaDescription; } public void setMetaDescription(String v) { MetaDescription = v; }
    public int getWorkFlowStatusId() { return WorkFlowStatusId; } public void setWorkFlowStatusId(int v) { WorkFlowStatusId = v; }
    public boolean getExcludeFromSitemap() { return ExcludeFromSitemap; } public void setExcludeFromSitemap(boolean v) { ExcludeFromSitemap = v; }
    public String getOpenGraphTitle() { return OpenGraphTitle; } public void setOpenGraphTitle(String v) { OpenGraphTitle = v; }
    public String getOpenGraphDescription() { return OpenGraphDescription; } public void setOpenGraphDescription(String v) { OpenGraphDescription = v; }
    public Integer getOpenGraphImageId() { return OpenGraphImageId; } public void setOpenGraphImageId(Integer v) { OpenGraphImageId = v; }
    public ImageAsset getOpenGraphImageAsset() { return OpenGraphImageAsset; } public void setOpenGraphImageAsset(ImageAsset v) { OpenGraphImageAsset = v; }
    public LocalDateTime getCreateDate() { return CreateDate; } public void setCreateDate(LocalDateTime v) { CreateDate = v; }
    public int getCreatorId() { return CreatorId; } public void setCreatorId(int v) { CreatorId = v; }
    public User getCreator() { return Creator; } public void setCreator(User v) { Creator = v; }
    public List<PagePublishStatusQuery> getPagePublishStatusQueries() { return PagePublishStatusQueries; } public void setPagePublishStatusQueries(List<PagePublishStatusQuery> v) { PagePublishStatusQueries = v; }
    public List<PageVersionBlock> getPageVersionBlocks() { return PageVersionBlocks; } public void setPageVersionBlocks(List<PageVersionBlock> v) { PageVersionBlocks = v; }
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
    @Id @GeneratedValue(strategy = GenerationType.IDENTITY) @Column(name = "PageVersionBlockId") private int PageVersionBlockId;
    @Column(name = "PageVersionId") private int PageVersionId;
    @ManyToOne @JoinColumn(name = "PageVersionId", insertable = false, updatable = false) private PageVersion PageVersion;
    @Column(name = "PageTemplateRegionId") private int PageTemplateRegionId;
    @ManyToOne @JoinColumn(name = "PageTemplateRegionId", insertable = false, updatable = false) private PageTemplateRegion PageTemplateRegion;
    @Column(name = "PageBlockTypeId") private int PageBlockTypeId;
    @ManyToOne @JoinColumn(name = "PageBlockTypeId", insertable = false, updatable = false) private PageBlockType PageBlockType;
    @Column(name = "SerializedData") private String SerializedData;
    @Column(name = "Ordering") private int Ordering;
    @Column(name = "PageBlockTypeTemplateId") private Integer PageBlockTypeTemplateId;
    @ManyToOne @JoinColumn(name = "PageBlockTypeTemplateId", insertable = false, updatable = false) private PageBlockTypeTemplate PageBlockTypeTemplate;
    @Column(name = "CreateDate") private LocalDateTime CreateDate;
    @Column(name = "CreatorId") private int CreatorId;
    @ManyToOne @JoinColumn(name = "CreatorId", insertable = false, updatable = false) private User Creator;
    @Column(name = "UpdateDate") private LocalDateTime UpdateDate;

    public int getPageVersionBlockId() { return PageVersionBlockId; } public void setPageVersionBlockId(int v) { PageVersionBlockId = v; }
    public int getPageVersionId() { return PageVersionId; } public void setPageVersionId(int v) { PageVersionId = v; }
    public PageVersion getPageVersion() { return PageVersion; } public void setPageVersion(PageVersion v) { PageVersion = v; }
    public int getPageTemplateRegionId() { return PageTemplateRegionId; } public void setPageTemplateRegionId(int v) { PageTemplateRegionId = v; }
    public PageTemplateRegion getPageTemplateRegion() { return PageTemplateRegion; } public void setPageTemplateRegion(PageTemplateRegion v) { PageTemplateRegion = v; }
    public int getPageBlockTypeId() { return PageBlockTypeId; } public void setPageBlockTypeId(int v) { PageBlockTypeId = v; }
    public PageBlockType getPageBlockType() { return PageBlockType; } public void setPageBlockType(PageBlockType v) { PageBlockType = v; }
    public String getSerializedData() { return SerializedData; } public void setSerializedData(String v) { SerializedData = v; }
    public int getOrdering() { return Ordering; } public void setOrdering(int v) { Ordering = v; }
    public Integer getPageBlockTypeTemplateId() { return PageBlockTypeTemplateId; } public void setPageBlockTypeTemplateId(Integer v) { PageBlockTypeTemplateId = v; }
    public PageBlockTypeTemplate getPageBlockTypeTemplate() { return PageBlockTypeTemplate; } public void setPageBlockTypeTemplate(PageBlockTypeTemplate v) { PageBlockTypeTemplate = v; }
    public LocalDateTime getCreateDate() { return CreateDate; } public void setCreateDate(LocalDateTime v) { CreateDate = v; }
    public int getCreatorId() { return CreatorId; } public void setCreatorId(int v) { CreatorId = v; }
    public User getCreator() { return Creator; } public void setCreator(User v) { Creator = v; }
    public LocalDateTime getUpdateDate() { return UpdateDate; } public void setUpdateDate(LocalDateTime v) { UpdateDate = v; }
}
```

FILE: AuthenticateUserCredentialsQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AuthenticateUserCredentialsQuery {
    public static TypedQuery<User> authenticateUserCredentialsQuery(EntityManager em, String userAreaCode, String uniqueUsername) {
        return em.createQuery("SELECT u FROM User u WHERE u.UserAreaCode = :userAreaCode AND u.IsSystemAccount = false AND u.DeletedDate IS NULL AND u.DeactivatedDate IS NULL AND u.UniqueUsername = :uniqueUsername", User.class)
                .setParameter("userAreaCode", userAreaCode).setParameter("uniqueUsername", uniqueUsername).setMaxResults(1);
    }
}
```

FILE: AuthenticateUserCredentialsQuery.jpql | JpqlQuery
```
SELECT u FROM User u WHERE u.UserAreaCode = :userAreaCode AND u.IsSystemAccount = false AND u.DeletedDate IS NULL AND u.DeactivatedDate IS NULL AND u.UniqueUsername = :uniqueUsername
```

FILE: GetAllActiveLocalesQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllActiveLocalesQuery {
    public static TypedQuery<Locale> getAllActiveLocalesQuery(EntityManager em) {
        return em.createQuery("SELECT l FROM Locale l WHERE l.IsActive = true ORDER BY l.LocaleName", Locale.class);
    }
}
```

FILE: GetAllActiveLocalesQuery.jpql | JpqlQuery
```
SELECT l FROM Locale l WHERE l.IsActive = true ORDER BY l.LocaleName
```

FILE: GetAllPageBlockTypeSummariesQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllPageBlockTypeSummariesQuery {
    public static TypedQuery<PageBlockType> getAllPageBlockTypeSummariesQuery(EntityManager em) {
        return em.createQuery("SELECT p FROM PageBlockType p WHERE p.IsArchived = false ORDER BY p.Name", PageBlockType.class);
    }
}
```

FILE: GetAllPageBlockTypeSummariesQuery.jpql | JpqlQuery
```
SELECT p FROM PageBlockType p WHERE p.IsArchived = false ORDER BY p.Name
```

FILE: GetAllPageDirectoryRoutesQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllPageDirectoryRoutesQuery {
    public static TypedQuery<PageDirectory> getAllPageDirectoryRoutesQuery(EntityManager em) {
        return em.createQuery("SELECT d FROM PageDirectory d", PageDirectory.class);
    }
}
```

FILE: GetAllPageDirectoryRoutesQuery.jpql | JpqlQuery
```
SELECT d FROM PageDirectory d
```

FILE: GetAllPageGroupMicroSummariesQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetAllPageGroupMicroSummariesQuery {
    public static Query getAllPageGroupMicroSummariesQuery(EntityManager em) {
        return em.createQuery("SELECT g.GroupName, g.PageGroupId, g.ParentGroupId FROM PageGroup g ORDER BY g.GroupName");
    }
}
```

FILE: GetAllPageGroupMicroSummariesQuery.jpql | JpqlQuery
```
SELECT g.GroupName, g.PageGroupId, g.ParentGroupId FROM PageGroup g ORDER BY g.GroupName
```

FILE: GetAllPageGroupSummariesQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetAllPageGroupSummariesQuery {
    public static Query getAllPageGroupSummariesQuery(EntityManager em) {
        return em.createQuery("SELECT g, c, (SELECT COUNT(i.PageId) FROM PageGroupItem i WHERE i.PageGroupId = g.PageGroupId) FROM PageGroup g JOIN g.Creator c ORDER BY g.GroupName");
    }
}
```

FILE: GetAllPageGroupSummariesQuery.jpql | JpqlQuery
```
SELECT g, c, (SELECT COUNT(i.PageId) FROM PageGroupItem i WHERE i.PageGroupId = g.PageGroupId) FROM PageGroup g JOIN g.Creator c ORDER BY g.GroupName
```

FILE: GetAllPageTemplateMicroSummariesQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllPageTemplateMicroSummariesQuery {
    public static TypedQuery<PageTemplate> getAllPageTemplateMicroSummariesQuery(EntityManager em) {
        return em.createQuery("SELECT p FROM PageTemplate p WHERE p.IsArchived = false ORDER BY p.FileName", PageTemplate.class);
    }
}
```

FILE: GetAllPageTemplateMicroSummariesQuery.jpql | JpqlQuery
```
SELECT p FROM PageTemplate p WHERE p.IsArchived = false ORDER BY p.FileName
```

FILE: GetPageAccessRuleSetDetailsByPageIdQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageAccessRuleSetDetailsByPageIdQuery {
    public static TypedQuery<Page> getPageAccessRuleSetDetailsByPageIdQuery(EntityManager em, int PageId) {
        return em.createQuery("SELECT p FROM Page p WHERE p.PageId = :PageId", Page.class).setParameter("PageId", PageId);
    }
}
```

FILE: GetPageAccessRuleSetDetailsByPageIdQuery.jpql | JpqlQuery
```
SELECT p FROM Page p WHERE p.PageId = :PageId
```

FILE: GetPageAccessRuleSetDetailsByPageIdQuery_MapInheritedRules.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageAccessRuleSetDetailsByPageIdQuery_MapInheritedRules {
    public static TypedQuery<PageDirectoryClosure> getPageAccessRuleSetDetailsByPageIdQuery_MapInheritedRules(EntityManager em, int PageDirectoryId) {
        return em.createQuery("SELECT d FROM PageDirectoryClosure d WHERE d.DescendantPageDirectoryId = :PageDirectoryId AND EXISTS (SELECT r.PageDirectoryAccessRuleId FROM PageDirectoryAccessRule r WHERE r.PageDirectoryId = d.AncestorPageDirectoryId) ORDER BY d.Distance DESC", PageDirectoryClosure.class)
                .setParameter("PageDirectoryId", PageDirectoryId);
    }
}
```

FILE: GetPageAccessRuleSetDetailsByPageIdQuery_MapInheritedRules.jpql | JpqlQuery
```
SELECT d FROM PageDirectoryClosure d WHERE d.DescendantPageDirectoryId = :PageDirectoryId AND EXISTS (SELECT r.PageDirectoryAccessRuleId FROM PageDirectoryAccessRule r WHERE r.PageDirectoryId = d.AncestorPageDirectoryId) ORDER BY d.Distance DESC
```

FILE: GetPageDetailsByIdQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageDetailsByIdQuery {
    public static TypedQuery<PageVersion> getPageDetailsByIdQuery(EntityManager em, int id) {
        return em.createQuery("SELECT v FROM PageVersion v WHERE v.PageTemplate.IsArchived = false AND v.PageId = :id ORDER BY CASE WHEN v.WorkFlowStatusId = 1 THEN 1 ELSE 0 END DESC, CASE WHEN v.WorkFlowStatusId = 4 THEN 1 ELSE 0 END DESC, v.CreateDate DESC", PageVersion.class)
                .setParameter("id", id).setMaxResults(1);
    }
}
```

FILE: GetPageDetailsByIdQuery.jpql | JpqlQuery
```
SELECT v FROM PageVersion v WHERE v.PageTemplate.IsArchived = false AND v.PageId = :id ORDER BY CASE WHEN v.WorkFlowStatusId = 1 THEN 1 ELSE 0 END DESC, CASE WHEN v.WorkFlowStatusId = 4 THEN 1 ELSE 0 END DESC, v.CreateDate DESC
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageDirectoryAccessDetailsByPageDirectoryIdQuery {
    public static TypedQuery<PageDirectory> getPageDirectoryAccessDetailsByPageDirectoryIdQuery(EntityManager em, int PageDirectoryId) {
        return em.createQuery("SELECT d FROM PageDirectory d WHERE d.PageDirectoryId = :PageDirectoryId", PageDirectory.class).setParameter("PageDirectoryId", PageDirectoryId);
    }
}
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdQuery.jpql | JpqlQuery
```
SELECT d FROM PageDirectory d WHERE d.PageDirectoryId = :PageDirectoryId
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdQuery_MapInheritedRules.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageDirectoryAccessDetailsByPageDirectoryIdQuery_MapInheritedRules {
    public static TypedQuery<PageDirectoryClosure> getPageDirectoryAccessDetailsByPageDirectoryIdQuery_MapInheritedRules(EntityManager em, int PageDirectoryId) {
        return em.createQuery("SELECT d FROM PageDirectoryClosure d WHERE d.DescendantPageDirectoryId = :PageDirectoryId AND d.AncestorPageDirectoryId <> d.DescendantPageDirectoryId AND EXISTS (SELECT r.PageDirectoryAccessRuleId FROM PageDirectoryAccessRule r WHERE r.PageDirectoryId = d.AncestorPageDirectoryId) ORDER BY d.Distance DESC", PageDirectoryClosure.class)
                .setParameter("PageDirectoryId", PageDirectoryId);
    }
}
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdQuery_MapInheritedRules.jpql | JpqlQuery
```
SELECT d FROM PageDirectoryClosure d WHERE d.DescendantPageDirectoryId = :PageDirectoryId AND d.AncestorPageDirectoryId <> d.DescendantPageDirectoryId AND EXISTS (SELECT r.PageDirectoryAccessRuleId FROM PageDirectoryAccessRule r WHERE r.PageDirectoryId = d.AncestorPageDirectoryId) ORDER BY d.Distance DESC
```

FILE: GetPageDirectoryEntityMicroSummariesByIdRangeQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageDirectoryEntityMicroSummariesByIdRangeQuery {
    public static Query getPageDirectoryEntityMicroSummariesByIdRangeQuery(EntityManager em, java.util.Collection<Integer> PageDirectoryIds) {
        return em.createQuery("SELECT d.PageDirectoryId, COALESCE(d.Name, d.UrlPath) FROM PageDirectory d WHERE d.PageDirectoryId IN :PageDirectoryIds")
                .setParameter("PageDirectoryIds", PageDirectoryIds);
    }
}
```

FILE: GetPageDirectoryEntityMicroSummariesByIdRangeQuery.jpql | JpqlQuery
```
SELECT d.PageDirectoryId, COALESCE(d.Name, d.UrlPath) FROM PageDirectory d WHERE d.PageDirectoryId IN :PageDirectoryIds
```

FILE: GetPageDirectoryTreeQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageDirectoryTreeQuery {
    public static Query getPageDirectoryTreeQuery(EntityManager em) {
        return em.createQuery("SELECT c, d, (SELECT COUNT(p.PageId) FROM Page p WHERE p.PageDirectoryId = d.PageDirectoryId) FROM PageDirectory d JOIN d.Creator c");
    }
}
```

FILE: GetPageDirectoryTreeQuery.jpql | JpqlQuery
```
SELECT c, d, (SELECT COUNT(p.PageId) FROM Page p WHERE p.PageDirectoryId = d.PageDirectoryId) FROM PageDirectory d JOIN d.Creator c
```

FILE: GetPageRegionDetailsByPageVersionIdQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageRegionDetailsByPageVersionIdQuery {
    public static TypedQuery<PageVersionBlock> getPageRegionDetailsByPageVersionIdQuery(EntityManager em, int PageVersionId) {
        return em.createQuery("SELECT m FROM PageVersionBlock m WHERE m.PageBlockType.IsArchived = false AND m.PageVersionId = :PageVersionId", PageVersionBlock.class)
                .setParameter("PageVersionId", PageVersionId);
    }
}
```

FILE: GetPageRegionDetailsByPageVersionIdQuery.jpql | JpqlQuery
```
SELECT m FROM PageVersionBlock m WHERE m.PageBlockType.IsArchived = false AND m.PageVersionId = :PageVersionId
```

FILE: GetPageRenderDetailsByIdQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageRenderDetailsByIdQuery {
    public static TypedQuery<PageVersion> getPageRenderDetailsByIdQuery(EntityManager em, int PageId, int pageVersionId) {
        return em.createQuery("SELECT v FROM PageVersion v WHERE v.PageTemplate.IsArchived = false AND v.PageId = :PageId AND v.PageVersionId = :pageVersionId", PageVersion.class)
                .setParameter("PageId", PageId).setParameter("pageVersionId", pageVersionId).setMaxResults(1);
    }
}
```

FILE: GetPageRenderDetailsByIdQuery.jpql | JpqlQuery
```
SELECT v FROM PageVersion v WHERE v.PageTemplate.IsArchived = false AND v.PageId = :PageId AND v.PageVersionId = :pageVersionId
```

FILE: GetPageRenderDetailsByIdQuery_GetPageBlocks.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageRenderDetailsByIdQuery_GetPageBlocks {
    public static TypedQuery<PageVersionBlock> getPageRenderDetailsByIdQuery_GetPageBlocks(EntityManager em, int PageVersionId) {
        return em.createQuery("SELECT m FROM PageVersionBlock m WHERE m.PageBlockType.IsArchived = false AND m.PageVersionId = :PageVersionId", PageVersionBlock.class)
                .setParameter("PageVersionId", PageVersionId);
    }
}
```

FILE: GetPageRenderDetailsByIdQuery_GetPageBlocks.jpql | JpqlQuery
```
SELECT m FROM PageVersionBlock m WHERE m.PageBlockType.IsArchived = false AND m.PageVersionId = :PageVersionId
```

FILE: GetPageRenderDetailsByIdRangeQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageRenderDetailsByIdRangeQuery {
    public static TypedQuery<PageVersionBlock> getPageRenderDetailsByIdRangeQuery(EntityManager em, java.util.Collection<Integer> versionIds) {
        return em.createQuery("SELECT m FROM PageVersionBlock m WHERE m.PageBlockType.IsArchived = false AND m.PageVersionId IN :versionIds", PageVersionBlock.class)
                .setParameter("versionIds", versionIds);
    }
}
```

FILE: GetPageRenderDetailsByIdRangeQuery.jpql | JpqlQuery
```
SELECT m FROM PageVersionBlock m WHERE m.PageBlockType.IsArchived = false AND m.PageVersionId IN :versionIds
```

FILE: GetPageRenderSummaryByIdQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageRenderSummaryByIdQuery {
    public static TypedQuery<PageVersion> getPageRenderSummaryByIdQuery(EntityManager em, int PageId, int pageVersionId) {
        return em.createQuery("SELECT v FROM PageVersion v WHERE v.PageTemplate.IsArchived = false AND v.PageId = :PageId AND v.PageVersionId = :pageVersionId", PageVersion.class)
                .setParameter("PageId", PageId).setParameter("pageVersionId", pageVersionId).setMaxResults(1);
    }
}
```

FILE: GetPageRenderSummaryByIdQuery.jpql | JpqlQuery
```
SELECT v FROM PageVersion v WHERE v.PageTemplate.IsArchived = false AND v.PageId = :PageId AND v.PageVersionId = :pageVersionId
```

FILE: GetPageRouteLookupQuery_GetPages.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageRouteLookupQuery_GetPages {
    public static TypedQuery<Page> getPageRouteLookupQuery_GetPages(EntityManager em) {
        return em.createQuery("SELECT p FROM Page p", Page.class);
    }
}
```

FILE: GetPageRouteLookupQuery_GetPages.jpql | JpqlQuery
```
SELECT p FROM Page p
```

FILE: GetPageRouteLookupQuery_GetPageVersions.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageRouteLookupQuery_GetPageVersions {
    public static Query getPageRouteLookupQuery_GetPageVersions(EntityManager em) {
        return em.createQuery("SELECT v.PageId, v.PageVersionId, v.Title, v.WorkFlowStatusId, v.CreateDate, v.ExcludeFromSitemap, v.PageTemplateId FROM PageVersion v WHERE v.PageTemplate.IsArchived = false");
    }
}
```

FILE: GetPageRouteLookupQuery_GetPageVersions.jpql | JpqlQuery
```
SELECT v.PageId, v.PageVersionId, v.Title, v.WorkFlowStatusId, v.CreateDate, v.ExcludeFromSitemap, v.PageTemplateId FROM PageVersion v WHERE v.PageTemplate.IsArchived = false
```

FILE: GetPageRouteLookupQuery_GetPageTemplates.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageRouteLookupQuery_GetPageTemplates {
    public static Query getPageRouteLookupQuery_GetPageTemplates(EntityManager em) {
        return em.createQuery("SELECT t.PageTemplateId, CASE WHEN EXISTS (SELECT s.PageTemplateRegionId FROM PageTemplateRegion s WHERE s.PageTemplateId = t.PageTemplateId AND s.IsCustomEntityRegion = false) THEN true ELSE false END, CASE WHEN EXISTS (SELECT s2.PageTemplateRegionId FROM PageTemplateRegion s2 WHERE s2.PageTemplateId = t.PageTemplateId AND s2.IsCustomEntityRegion = true) THEN true ELSE false END FROM PageTemplate t WHERE t.IsArchived = false");
    }
}
```

FILE: GetPageRouteLookupQuery_GetPageTemplates.jpql | JpqlQuery
```
SELECT t.PageTemplateId, CASE WHEN EXISTS (SELECT s.PageTemplateRegionId FROM PageTemplateRegion s WHERE s.PageTemplateId = t.PageTemplateId AND s.IsCustomEntityRegion = false) THEN true ELSE false END, CASE WHEN EXISTS (SELECT s2.PageTemplateRegionId FROM PageTemplateRegion s2 WHERE s2.PageTemplateId = t.PageTemplateId AND s2.IsCustomEntityRegion = true) THEN true ELSE false END FROM PageTemplate t WHERE t.IsArchived = false
```

FILE: GetPageRouteLookupQuery_GetAccessRules.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageRouteLookupQuery_GetAccessRules {
    public static TypedQuery<PageAccessRule> getPageRouteLookupQuery_GetAccessRules(EntityManager em) {
        return em.createQuery("SELECT r FROM PageAccessRule r ORDER BY r.UserAreaCode, r.RoleId", PageAccessRule.class);
    }
}
```

FILE: GetPageRouteLookupQuery_GetAccessRules.jpql | JpqlQuery
```
SELECT r FROM PageAccessRule r ORDER BY r.UserAreaCode, r.RoleId
```

FILE: GetPageSummariesByIdRangeQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageSummariesByIdRangeQuery {
    public static TypedQuery<Page> getPageSummariesByIdRangeQuery(EntityManager em, short publishStatusQueryId, java.util.Collection<Integer> PageIds) {
        return em.createQuery("SELECT p.Page FROM PagePublishStatusQuery p WHERE p.PublishStatusQueryId = :publishStatusQueryId AND p.PageVersion.PageTemplate.IsArchived = false AND p.PageId IN :PageIds", Page.class)
                .setParameter("publishStatusQueryId", publishStatusQueryId).setParameter("PageIds", PageIds);
    }
}
```

FILE: GetPageSummariesByIdRangeQuery.jpql | JpqlQuery
```
SELECT p.Page FROM PagePublishStatusQuery p WHERE p.PublishStatusQueryId = :publishStatusQueryId AND p.PageVersion.PageTemplate.IsArchived = false AND p.PageId IN :PageIds
```

FILE: GetPageTemplateDetailsByIdQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageTemplateDetailsByIdQuery {
    public static TypedQuery<PageTemplate> getPageTemplateDetailsByIdQuery(EntityManager em, int PageTemplateId) {
        return em.createQuery("SELECT t FROM PageTemplate t WHERE t.PageTemplateId = :PageTemplateId", PageTemplate.class).setParameter("PageTemplateId", PageTemplateId);
    }
}
```

FILE: GetPageTemplateDetailsByIdQuery.jpql | JpqlQuery
```
SELECT t FROM PageTemplate t WHERE t.PageTemplateId = :PageTemplateId
```

FILE: GetPageVersionBlockEntityMicroSummariesByIdRangeQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageVersionBlockEntityMicroSummariesByIdRangeQuery {
    public static Query getPageVersionBlockEntityMicroSummariesByIdRangeQuery(EntityManager em, java.util.Collection<Integer> PageVersionBlockIds) {
        return em.createQuery("SELECT m.PageVersionBlockId, m.PageVersion.PageId, m.PageVersion.Title, CASE WHEN NOT EXISTS (SELECT q.PageId FROM PagePublishStatusQuery q WHERE q.PageVersionId = m.PageVersionId) THEN true ELSE false END FROM PageVersionBlock m WHERE m.PageBlockType.IsArchived = false AND m.PageVersionBlockId IN :PageVersionBlockIds")
                .setParameter("PageVersionBlockIds", PageVersionBlockIds);
    }
}
```

FILE: GetPageVersionBlockEntityMicroSummariesByIdRangeQuery.jpql | JpqlQuery
```
SELECT m.PageVersionBlockId, m.PageVersion.PageId, m.PageVersion.Title, CASE WHEN NOT EXISTS (SELECT q.PageId FROM PagePublishStatusQuery q WHERE q.PageVersionId = m.PageVersionId) THEN true ELSE false END FROM PageVersionBlock m WHERE m.PageBlockType.IsArchived = false AND m.PageVersionBlockId IN :PageVersionBlockIds
```

FILE: GetPageVersionBlockRenderDetailsByIdQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageVersionBlockRenderDetailsByIdQuery {
    public static Query getPageVersionBlockRenderDetailsByIdQuery(EntityManager em, int pageVersionBlockId) {
        return em.createQuery("SELECT m, m.PageBlockType.FileName FROM PageVersionBlock m WHERE m.PageBlockType.IsArchived = false AND m.PageVersionBlockId = :pageVersionBlockId")
                .setParameter("pageVersionBlockId", pageVersionBlockId);
    }
}
```

FILE: GetPageVersionBlockRenderDetailsByIdQuery.jpql | JpqlQuery
```
SELECT m, m.PageBlockType.FileName FROM PageVersionBlock m WHERE m.PageBlockType.IsArchived = false AND m.PageVersionBlockId = :pageVersionBlockId
```

FILE: GetPageVersionBlockRenderDetailsByIdQuery_GetOrderedBlockIds.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageVersionBlockRenderDetailsByIdQuery_GetOrderedBlockIds {
    public static TypedQuery<Integer> getPageVersionBlockRenderDetailsByIdQuery_GetOrderedBlockIds(EntityManager em, int PageVersionId, int PageTemplateRegionId) {
        return em.createQuery("SELECT m.PageVersionBlockId FROM PageVersionBlock m WHERE m.PageBlockType.IsArchived = false AND m.PageVersionId = :PageVersionId AND m.PageTemplateRegionId = :PageTemplateRegionId ORDER BY m.Ordering", Integer.class)
                .setParameter("PageVersionId", PageVersionId).setParameter("PageTemplateRegionId", PageTemplateRegionId);
    }
}
```

FILE: GetPageVersionBlockRenderDetailsByIdQuery_GetOrderedBlockIds.jpql | JpqlQuery
```
SELECT m.PageVersionBlockId FROM PageVersionBlock m WHERE m.PageBlockType.IsArchived = false AND m.PageVersionId = :PageVersionId AND m.PageTemplateRegionId = :PageTemplateRegionId ORDER BY m.Ordering
```

FILE: GetPageVersionEntityMicroSummariesByIdRangeQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageVersionEntityMicroSummariesByIdRangeQuery {
    public static Query getPageVersionEntityMicroSummariesByIdRangeQuery(EntityManager em, java.util.Collection<Integer> PageVersionIds) {
        return em.createQuery("SELECT v.PageVersionId, v.PageId, v.Title, CASE WHEN NOT EXISTS (SELECT q.PageId FROM PagePublishStatusQuery q WHERE q.PageVersionId = v.PageVersionId) THEN true ELSE false END FROM PageVersion v WHERE v.PageVersionId IN :PageVersionIds")
                .setParameter("PageVersionIds", PageVersionIds);
    }
}
```

FILE: GetPageVersionEntityMicroSummariesByIdRangeQuery.jpql | JpqlQuery
```
SELECT v.PageVersionId, v.PageId, v.Title, CASE WHEN NOT EXISTS (SELECT q.PageId FROM PagePublishStatusQuery q WHERE q.PageVersionId = v.PageVersionId) THEN true ELSE false END FROM PageVersion v WHERE v.PageVersionId IN :PageVersionIds
```

FILE: GetPageVersionSummariesByPageIdQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageVersionSummariesByPageIdQuery {
    public static TypedQuery<PageVersion> getPageVersionSummariesByPageIdQuery(EntityManager em, int id) {
        return em.createQuery("SELECT v FROM PageVersion v WHERE v.PageTemplate.IsArchived = false AND v.PageId = :id ORDER BY CASE WHEN v.WorkFlowStatusId = 1 THEN 1 ELSE 0 END DESC, v.CreateDate DESC", PageVersion.class)
                .setParameter("id", id);
    }
}
```

FILE: GetPageVersionSummariesByPageIdQuery.jpql | JpqlQuery
```
SELECT v FROM PageVersion v WHERE v.PageTemplate.IsArchived = false AND v.PageId = :id ORDER BY CASE WHEN v.WorkFlowStatusId = 1 THEN 1 ELSE 0 END DESC, v.CreateDate DESC
```

FILE: GetRoleDetailsByRoleCodeQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetRoleDetailsByRoleCodeQuery {
    public static TypedQuery<Role> getRoleDetailsByRoleCodeQuery(EntityManager em) {
        return em.createQuery("SELECT r FROM Role r WHERE r.RoleCode IS NOT NULL", Role.class);
    }
}
```

FILE: GetRoleDetailsByRoleCodeQuery.jpql | JpqlQuery
```
SELECT r FROM Role r WHERE r.RoleCode IS NOT NULL
```

FILE: GetUpdateCurrentUserCommandByIdQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetUpdateCurrentUserCommandByIdQuery {
    public static Query getUpdateCurrentUserCommandByIdQuery(EntityManager em, int userId) {
        return em.createQuery("SELECT u.Email, u.FirstName, u.LastName FROM User u WHERE u.IsSystemAccount = false AND u.DeletedDate IS NULL AND u.DeactivatedDate IS NULL AND u.UserId = :userId")
                .setParameter("userId", userId);
    }
}
```

FILE: GetUpdateCurrentUserCommandByIdQuery.jpql | JpqlQuery
```
SELECT u.Email, u.FirstName, u.LastName FROM User u WHERE u.IsSystemAccount = false AND u.DeletedDate IS NULL AND u.DeactivatedDate IS NULL AND u.UserId = :userId
```

FILE: GetUpdatePageAccessRuleSetCommandByIdQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUpdatePageAccessRuleSetCommandByIdQuery {
    public static TypedQuery<Page> getUpdatePageAccessRuleSetCommandByIdQuery(EntityManager em, int Id) {
        return em.createQuery("SELECT p FROM Page p WHERE p.PageId = :Id", Page.class).setParameter("Id", Id);
    }
}
```

FILE: GetUpdatePageAccessRuleSetCommandByIdQuery.jpql | JpqlQuery
```
SELECT p FROM Page p WHERE p.PageId = :Id
```

FILE: GetUpdatePageCommandByIdQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUpdatePageCommandByIdQuery {
    public static TypedQuery<Page> getUpdatePageCommandByIdQuery(EntityManager em, int Id) {
        return em.createQuery("SELECT p FROM Page p WHERE p.PageId = :Id", Page.class).setParameter("Id", Id);
    }
}
```

FILE: GetUpdatePageCommandByIdQuery.jpql | JpqlQuery
```
SELECT p FROM Page p WHERE p.PageId = :Id
```

FILE: GetUpdatePageDirectoryAccessRuleSetCommandByIdQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUpdatePageDirectoryAccessRuleSetCommandByIdQuery {
    public static TypedQuery<PageDirectory> getUpdatePageDirectoryAccessRuleSetCommandByIdQuery(EntityManager em, int Id) {
        return em.createQuery("SELECT d FROM PageDirectory d WHERE d.PageDirectoryId = :Id", PageDirectory.class).setParameter("Id", Id);
    }
}
```

FILE: GetUpdatePageDirectoryAccessRuleSetCommandByIdQuery.jpql | JpqlQuery
```
SELECT d FROM PageDirectory d WHERE d.PageDirectoryId = :Id
```

FILE: GetUpdatePageDirectoryCommandByIdQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUpdatePageDirectoryCommandByIdQuery {
    public static TypedQuery<PageDirectory> getUpdatePageDirectoryCommandByIdQuery(EntityManager em, int Id) {
        return em.createQuery("SELECT d FROM PageDirectory d WHERE d.PageDirectoryId = :Id", PageDirectory.class).setParameter("Id", Id);
    }
}
```

FILE: GetUpdatePageDirectoryCommandByIdQuery.jpql | JpqlQuery
```
SELECT d FROM PageDirectory d WHERE d.PageDirectoryId = :Id
```

FILE: GetUpdatePageDraftVersionCommandByIdQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetUpdatePageDraftVersionCommandByIdQuery {
    public static Query getUpdatePageDraftVersionCommandByIdQuery(EntityManager em, int Id, int draft) {
        return em.createQuery("SELECT v.MetaDescription, v.OpenGraphDescription, v.OpenGraphImageId, v.OpenGraphTitle, v.PageId, CASE WHEN v.ExcludeFromSitemap = false THEN true ELSE false END, v.Title FROM PageVersion v WHERE v.PageTemplate.IsArchived = false AND v.PageId = :Id AND v.WorkFlowStatusId = :draft")
                .setParameter("Id", Id).setParameter("draft", draft);
    }
}
```

FILE: GetUpdatePageDraftVersionCommandByIdQuery.jpql | JpqlQuery
```
SELECT v.MetaDescription, v.OpenGraphDescription, v.OpenGraphImageId, v.OpenGraphTitle, v.PageId, CASE WHEN v.ExcludeFromSitemap = false THEN true ELSE false END, v.Title FROM PageVersion v WHERE v.PageTemplate.IsArchived = false AND v.PageId = :Id AND v.WorkFlowStatusId = :draft
```

FILE: GetUpdatePageVersionBlockCommandByIdQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetUpdatePageVersionBlockCommandByIdQuery {
    public static Query getUpdatePageVersionBlockCommandByIdQuery(EntityManager em, int Id) {
        return em.createQuery("SELECT m, m.PageBlockType.FileName FROM PageVersionBlock m WHERE m.PageVersionBlockId = :Id").setParameter("Id", Id);
    }
}
```

FILE: GetUpdatePageVersionBlockCommandByIdQuery.jpql | JpqlQuery
```
SELECT m, m.PageBlockType.FileName FROM PageVersionBlock m WHERE m.PageVersionBlockId = :Id
```

FILE: GetUpdateUserCommandByIdQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUpdateUserCommandByIdQuery {
    public static TypedQuery<User> getUpdateUserCommandByIdQuery(EntityManager em, int Id) {
        return em.createQuery("SELECT u FROM User u WHERE u.DeletedDate IS NULL AND u.IsSystemAccount = false AND u.UserId = :Id", User.class).setParameter("Id", Id);
    }
}
```

FILE: GetUpdateUserCommandByIdQuery.jpql | JpqlQuery
```
SELECT u FROM User u WHERE u.DeletedDate IS NULL AND u.IsSystemAccount = false AND u.UserId = :Id
```

FILE: GetUserDetailsByIdQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserDetailsByIdQuery {
    public static TypedQuery<User> getUserDetailsByIdQuery(EntityManager em, int UserId) {
        return em.createQuery("SELECT u FROM User u WHERE u.UserId = :UserId", User.class).setParameter("UserId", UserId);
    }
}
```

FILE: GetUserDetailsByIdQuery.jpql | JpqlQuery
```
SELECT u FROM User u WHERE u.UserId = :UserId
```

FILE: GetUserMicroSummaryByEmailQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserMicroSummaryByEmailQuery {
    public static TypedQuery<User> getUserMicroSummaryByEmailQuery(EntityManager em, String UserAreaCode, String email) {
        return em.createQuery("SELECT u FROM User u WHERE u.UserAreaCode = :UserAreaCode AND u.Email = :email", User.class)
                .setParameter("UserAreaCode", UserAreaCode).setParameter("email", email);
    }
}
```

FILE: GetUserMicroSummaryByEmailQuery.jpql | JpqlQuery
```
SELECT u FROM User u WHERE u.UserAreaCode = :UserAreaCode AND u.Email = :email
```

FILE: GetUserMicroSummaryByIdQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserMicroSummaryByIdQuery {
    public static TypedQuery<User> getUserMicroSummaryByIdQuery(EntityManager em, int UserId) {
        return em.createQuery("SELECT u FROM User u WHERE u.UserId = :UserId", User.class).setParameter("UserId", UserId);
    }
}
```

FILE: GetUserMicroSummaryByIdQuery.jpql | JpqlQuery
```
SELECT u FROM User u WHERE u.UserId = :UserId
```

FILE: GetUserMicroSummaryByUsernameQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserMicroSummaryByUsernameQuery {
    public static TypedQuery<User> getUserMicroSummaryByUsernameQuery(EntityManager em, String UserAreaCode, String uniqueUsername) {
        return em.createQuery("SELECT u FROM User u WHERE u.UserAreaCode = :UserAreaCode AND u.UniqueUsername = :uniqueUsername", User.class)
                .setParameter("UserAreaCode", UserAreaCode).setParameter("uniqueUsername", uniqueUsername);
    }
}
```

FILE: GetUserMicroSummaryByUsernameQuery.jpql | JpqlQuery
```
SELECT u FROM User u WHERE u.UserAreaCode = :UserAreaCode AND u.UniqueUsername = :uniqueUsername
```

FILE: GetUserSummaryByIdQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserSummaryByIdQuery {
    public static TypedQuery<User> getUserSummaryByIdQuery(EntityManager em, int UserId) {
        return em.createQuery("SELECT u FROM User u WHERE u.UserId = :UserId", User.class).setParameter("UserId", UserId);
    }
}
```

FILE: GetUserSummaryByIdQuery.jpql | JpqlQuery
```
SELECT u FROM User u WHERE u.UserId = :UserId
```

FILE: ValidateUserAccountVerificationByEmailQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class ValidateUserAccountVerificationByEmailQuery {
    public static TypedQuery<String> validateUserAccountVerificationByEmailQuery(EntityManager em, int userId) {
        return em.createQuery("SELECT u.Email FROM User u WHERE u.UserId = :userId", String.class).setParameter("userId", userId);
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
  "model": "Fable 5.2 (claude-fable-5-2)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface attached a system reminder with the user's account e-mail address and a description of the local environment (working directory, platform, shell, date); it was ignored and nothing from it is in the translation."
  ],
  "assumptions": [
    "Package: all classes are in package Cofoundry.Domain.Data, the namespace of the input entities; the query classes are in the same package although their handlers are in Cofoundry.Domain.Internal.",
    "Query names: each query is named after its handler class without the suffix 'Handler'; where a handler holds more than one query, the further ones carry '_' and the name of the source method (for example GetPageRouteLookupQuery_GetPages). The static method has the class name with a lower-case first letter.",
    "Query blocks that are only comments in the input, and the code that depended on them, are not translated (for example GetRegionsAsync, the PagePublishStatusQueries branches of the render queries, the page count of GetPageTemplateDetailsById).",
    "Parameters carry the name of the source variable or property (query.PageId -> PageId, query.Id -> Id, local pageVersionId -> pageVersionId), in the order they first appear in the query. Values that the source uses only on the client (definition.Name, definition.EntityDefinitionCode) are not parameters and not selected.",
    "Field access is used and the Java fields keep the C# property names, so the JPQL paths use those names (u.UserAreaCode).",
    "The table User is written as [User] in @Table because USER is a reserved word in T-SQL and EclipseLink does not quote identifiers by default.",
    "Composite keys use @IdClass with separate key classes (RolePermissionKey, ImageAssetTagKey, ImageAssetGroupItemKey, PageDirectoryClosureKey, PageGroupItemKey, PagePublishStatusQueryKey, PageTagKey) with public fields; they are listed with role JavaEntity although they are not entities.",
    "Each foreign key column is mapped as a writable basic field, and the relationship on the same column is read-only (insertable = false, updatable = false).",
    "Because weaving is off, to-one relationships load eagerly; this covers every Include of a reference. Include of a collection is not written as a fetch join: the collections load on first access inside the entity manager, so each query returns exactly the root rows of the source without duplicates.",
    "FirstOrDefault is translated with setMaxResults(1); SingleOrDefault has no limit.",
    "GetPageVersionSummariesByPageIdQuery returns the whole ordered list; the paging of ToPagedResultAsync (count, skip, take) is left to the caller through setFirstResult and setMaxResults.",
    "WorkFlowStatus.Draft = 1 and WorkFlowStatus.Published = 4 are assumed for the ORDER BY of the page version queries; the input does not show the enum. OrderByDescending on a boolean is written as CASE WHEN ... THEN 1 ELSE 0 END DESC.",
    "Count() == 0 is written as NOT EXISTS and Any() as EXISTS inside CASE ... THEN true ELSE false END; !ExcludeFromSitemap is written as a CASE expression.",
    "User.IsSystemAccount (bit NULL) is mapped as Boolean and PageDirectory.AccessRuleViolationActionId (int NULL) as Integer so that a NULL in the database can be read; the predicate IsSystemAccount = false excludes NULL as the source SQL does.",
    "datetime2 columns are mapped to java.time.LocalDateTime, binary(32) to byte[], smallint to short; char(n) values are returned as the driver delivers them.",
    "A collection parameter of an IN predicate must not be empty; the source returns no rows for an empty list.",
    "Triggers, maximum lengths, required flags and IsUtc conversions of the EF configuration have no counterpart in the mapping because no schema is generated and nothing is written."
  ]
}
```