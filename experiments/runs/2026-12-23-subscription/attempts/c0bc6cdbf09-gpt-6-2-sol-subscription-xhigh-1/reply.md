FILE: User.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@Table(name="\"User\"", schema="{{schema}}")
public class User {
    @Id @GeneratedValue(strategy=GenerationType.IDENTITY)
    @Column(name="UserId") private int UserId;
    @Column(name="FirstName", length=32) private String FirstName;
    @Column(name="LastName", length=32) private String LastName;
    @Column(name="DisplayName", length=150) private String DisplayName;
    @Column(name="Email", length=150) private String Email;
    @Column(name="UniqueEmail", length=150) private String UniqueEmail;
    @Column(name="Username", length=150, nullable=false) private String Username;
    @Column(name="UniqueUsername", length=150, nullable=false) private String UniqueUsername;
    @Column(name="EmailDomainId") private Integer EmailDomainId;
    @ManyToOne(fetch=FetchType.LAZY)
    @JoinColumn(name="EmailDomainId", insertable=false, updatable=false)
    private EmailDomain EmailDomain;
    @Column(name="Password", columnDefinition="nvarchar(max)") private String Password;
    @Column(name="PasswordHashVersion") private Integer PasswordHashVersion;
    @Column(name="SecurityStamp", nullable=false, columnDefinition="nvarchar(max)") private String SecurityStamp;
    @Column(name="DeletedDate") private LocalDateTime DeletedDate;
    @Column(name="DeactivatedDate") private LocalDateTime DeactivatedDate;
    @Column(name="LastPasswordChangeDate", nullable=false) private LocalDateTime LastPasswordChangeDate;
    @Column(name="LastSignInDate") private LocalDateTime LastSignInDate;
    @Column(name="PreviousSignInDate") private LocalDateTime PreviousSignInDate;
    @Column(name="RequirePasswordChange", nullable=false) private boolean RequirePasswordChange;
    @Column(name="RoleId", nullable=false) private int RoleId;
    @ManyToOne(fetch=FetchType.LAZY, optional=false)
    @JoinColumn(name="RoleId", insertable=false, updatable=false)
    private Role Role;
    @Column(name="UserAreaCode", nullable=false, columnDefinition="char(3)") private String UserAreaCode;
    @ManyToOne(fetch=FetchType.LAZY, optional=false)
    @JoinColumn(name="UserAreaCode", insertable=false, updatable=false)
    private UserArea UserArea;
    @Column(name="IsSystemAccount") private Boolean IsSystemAccount;
    @Column(name="AccountVerifiedDate") private LocalDateTime AccountVerifiedDate;
    @Column(name="CreateDate", nullable=false) private LocalDateTime CreateDate;
    @Column(name="CreatorId") private Integer CreatorId;
    @ManyToOne(fetch=FetchType.LAZY)
    @JoinColumn(name="CreatorId", insertable=false, updatable=false)
    private User Creator;

    public int getUserId() { return UserId; }
    public void setUserId(int v) { UserId = v; }
    public String getFirstName() { return FirstName; }
    public void setFirstName(String v) { FirstName = v; }
    public String getLastName() { return LastName; }
    public void setLastName(String v) { LastName = v; }
    public String getDisplayName() { return DisplayName; }
    public void setDisplayName(String v) { DisplayName = v; }
    public String getEmail() { return Email; }
    public void setEmail(String v) { Email = v; }
    public String getUniqueEmail() { return UniqueEmail; }
    public void setUniqueEmail(String v) { UniqueEmail = v; }
    public String getUsername() { return Username; }
    public void setUsername(String v) { Username = v; }
    public String getUniqueUsername() { return UniqueUsername; }
    public void setUniqueUsername(String v) { UniqueUsername = v; }
    public Integer getEmailDomainId() { return EmailDomainId; }
    public void setEmailDomainId(Integer v) { EmailDomainId = v; }
    public EmailDomain getEmailDomain() { return EmailDomain; }
    public void setEmailDomain(EmailDomain v) { EmailDomain = v; }
    public String getPassword() { return Password; }
    public void setPassword(String v) { Password = v; }
    public Integer getPasswordHashVersion() { return PasswordHashVersion; }
    public void setPasswordHashVersion(Integer v) { PasswordHashVersion = v; }
    public String getSecurityStamp() { return SecurityStamp; }
    public void setSecurityStamp(String v) { SecurityStamp = v; }
    public LocalDateTime getDeletedDate() { return DeletedDate; }
    public void setDeletedDate(LocalDateTime v) { DeletedDate = v; }
    public LocalDateTime getDeactivatedDate() { return DeactivatedDate; }
    public void setDeactivatedDate(LocalDateTime v) { DeactivatedDate = v; }
    public LocalDateTime getLastPasswordChangeDate() { return LastPasswordChangeDate; }
    public void setLastPasswordChangeDate(LocalDateTime v) { LastPasswordChangeDate = v; }
    public LocalDateTime getLastSignInDate() { return LastSignInDate; }
    public void setLastSignInDate(LocalDateTime v) { LastSignInDate = v; }
    public LocalDateTime getPreviousSignInDate() { return PreviousSignInDate; }
    public void setPreviousSignInDate(LocalDateTime v) { PreviousSignInDate = v; }
    public boolean getRequirePasswordChange() { return RequirePasswordChange; }
    public void setRequirePasswordChange(boolean v) { RequirePasswordChange = v; }
    public int getRoleId() { return RoleId; }
    public void setRoleId(int v) { RoleId = v; }
    public Role getRole() { return Role; }
    public void setRole(Role v) { Role = v; }
    public String getUserAreaCode() { return UserAreaCode; }
    public void setUserAreaCode(String v) { UserAreaCode = v; }
    public UserArea getUserArea() { return UserArea; }
    public void setUserArea(UserArea v) { UserArea = v; }
    public Boolean getIsSystemAccount() { return IsSystemAccount; }
    public void setIsSystemAccount(Boolean v) { IsSystemAccount = v; }
    public LocalDateTime getAccountVerifiedDate() { return AccountVerifiedDate; }
    public void setAccountVerifiedDate(LocalDateTime v) { AccountVerifiedDate = v; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime v) { CreateDate = v; }
    public Integer getCreatorId() { return CreatorId; }
    public void setCreatorId(Integer v) { CreatorId = v; }
    public User getCreator() { return Creator; }
    public void setCreator(User v) { Creator = v; }
    public boolean IsEnabled() { return DeletedDate == null && DeactivatedDate == null; }
    public boolean CanSignIn() { return Boolean.FALSE.equals(IsSystemAccount) && IsEnabled(); }
}
```
FILE: UserArea.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.util.ArrayList;
import java.util.Collection;

@Entity
@Table(name="UserArea", schema="{{schema}}")
public class UserArea {
    @Id @Column(name="UserAreaCode", nullable=false, columnDefinition="char(3)")
    private String UserAreaCode;
    @Column(name="Name", length=20) private String Name;
    @OneToMany(mappedBy="UserArea") private Collection<User> Users = new ArrayList<>();
    @OneToMany(mappedBy="UserArea") private Collection<PageAccessRule> PageAccessRules = new ArrayList<>();
    @OneToMany(mappedBy="UserArea") private Collection<PageDirectoryAccessRule> PageDirectoryAccessRules = new ArrayList<>();

    public String getUserAreaCode() { return UserAreaCode; }
    public void setUserAreaCode(String v) { UserAreaCode = v; }
    public String getName() { return Name; }
    public void setName(String v) { Name = v; }
    public Collection<User> getUsers() { return Users; }
    public void setUsers(Collection<User> v) { Users = v; }
    public Collection<PageAccessRule> getPageAccessRules() { return PageAccessRules; }
    public void setPageAccessRules(Collection<PageAccessRule> v) { PageAccessRules = v; }
    public Collection<PageDirectoryAccessRule> getPageDirectoryAccessRules() { return PageDirectoryAccessRules; }
    public void setPageDirectoryAccessRules(Collection<PageDirectoryAccessRule> v) { PageDirectoryAccessRules = v; }
}
```
FILE: Role.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.util.ArrayList;
import java.util.Collection;

@Entity
@Table(name="\"Role\"", schema="{{schema}}")
public class Role {
    @Id @GeneratedValue(strategy=GenerationType.IDENTITY)
    @Column(name="RoleId") private int RoleId;
    @Column(name="Title", length=50, nullable=false) private String Title;
    @Column(name="RoleCode", columnDefinition="char(3)") private String RoleCode;
    @Column(name="UserAreaCode", nullable=false, columnDefinition="char(3)") private String UserAreaCode;
    @ManyToOne(fetch=FetchType.LAZY, optional=false)
    @JoinColumn(name="UserAreaCode", insertable=false, updatable=false)
    private UserArea UserArea;
    @OneToMany(mappedBy="Role") private Collection<RolePermission> RolePermissions = new ArrayList<>();
    @OneToMany(mappedBy="Role") private Collection<PageAccessRule> PageAccessRules = new ArrayList<>();
    @OneToMany(mappedBy="Role") private Collection<PageDirectoryAccessRule> PageDirectoryAccessRules = new ArrayList<>();

    public int getRoleId() { return RoleId; }
    public void setRoleId(int v) { RoleId = v; }
    public String getTitle() { return Title; }
    public void setTitle(String v) { Title = v; }
    public String getRoleCode() { return RoleCode; }
    public void setRoleCode(String v) { RoleCode = v; }
    public String getUserAreaCode() { return UserAreaCode; }
    public void setUserAreaCode(String v) { UserAreaCode = v; }
    public UserArea getUserArea() { return UserArea; }
    public void setUserArea(UserArea v) { UserArea = v; }
    public Collection<RolePermission> getRolePermissions() { return RolePermissions; }
    public void setRolePermissions(Collection<RolePermission> v) { RolePermissions = v; }
    public Collection<PageAccessRule> getPageAccessRules() { return PageAccessRules; }
    public void setPageAccessRules(Collection<PageAccessRule> v) { PageAccessRules = v; }
    public Collection<PageDirectoryAccessRule> getPageDirectoryAccessRules() { return PageDirectoryAccessRules; }
    public void setPageDirectoryAccessRules(Collection<PageDirectoryAccessRule> v) { PageDirectoryAccessRules = v; }
    public boolean IsAnonymousRole() { return "ANO".equals(RoleCode) && "COF".equals(UserAreaCode); }
    public boolean IsSuperAdminRole() { return "SUP".equals(RoleCode) && "COF".equals(UserAreaCode); }
}
```
FILE: Permission.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.util.ArrayList;
import java.util.Collection;
import java.util.Locale;

@Entity
@Table(name="Permission", schema="{{schema}}")
public class Permission {
    @Id @GeneratedValue(strategy=GenerationType.IDENTITY)
    @Column(name="PermissionId") private int PermissionId;
    @Column(name="EntityDefinitionCode", columnDefinition="char(6)") private String EntityDefinitionCode;
    @Column(name="PermissionCode", nullable=false, columnDefinition="char(6)") private String PermissionCode;
    @OneToMany(mappedBy="Permission") private Collection<RolePermission> RolePermissions = new ArrayList<>();

    public int getPermissionId() { return PermissionId; }
    public void setPermissionId(int v) { PermissionId = v; }
    public String getEntityDefinitionCode() { return EntityDefinitionCode; }
    public void setEntityDefinitionCode(String v) { EntityDefinitionCode = v; }
    public String getPermissionCode() { return PermissionCode; }
    public void setPermissionCode(String v) { PermissionCode = v; }
    public Collection<RolePermission> getRolePermissions() { return RolePermissions; }
    public void setRolePermissions(Collection<RolePermission> v) { RolePermissions = v; }

    public String GetUniqueCode() {
        return ((EntityDefinitionCode == null ? "" : EntityDefinitionCode)
                + (PermissionCode == null ? "" : PermissionCode)).toUpperCase(Locale.ROOT);
    }

    public String GetRequiredUniqueCode() {
        String code = GetUniqueCode();
        if (code.isEmpty()) {
            throw new IllegalStateException("Unique code for permission with id " + PermissionId
                    + " is expected to have a value");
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
@Table(name="RolePermission", schema="{{schema}}")
@IdClass(RolePermission.Key.class)
public class RolePermission {
    public static class Key implements Serializable {
        public int RoleId;
        public int PermissionId;
        public boolean equals(Object o) {
            return o instanceof Key k && RoleId == k.RoleId && PermissionId == k.PermissionId;
        }
        public int hashCode() { return Objects.hash(RoleId, PermissionId); }
    }

    @Id @Column(name="RoleId") private int RoleId;
    @Id @Column(name="PermissionId") private int PermissionId;
    @ManyToOne(fetch=FetchType.LAZY, optional=false)
    @JoinColumn(name="RoleId", insertable=false, updatable=false)
    private Role Role;
    @ManyToOne(fetch=FetchType.LAZY, optional=false)
    @JoinColumn(name="PermissionId", insertable=false, updatable=false)
    private Permission Permission;

    public int getRoleId() { return RoleId; }
    public void setRoleId(int v) { RoleId = v; }
    public int getPermissionId() { return PermissionId; }
    public void setPermissionId(int v) { PermissionId = v; }
    public Role getRole() { return Role; }
    public void setRole(Role v) { Role = v; }
    public Permission getPermission() { return Permission; }
    public void setPermission(Permission v) { Permission = v; }
}
```
FILE: EmailDomain.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.Collection;

@Entity
@Table(name="EmailDomain", schema="{{schema}}")
public class EmailDomain {
    @Id @GeneratedValue(strategy=GenerationType.IDENTITY)
    @Column(name="EmailDomainId") private int EmailDomainId;
    @Column(name="Name", length=255, nullable=false) private String Name;
    @Column(name="NameHash", nullable=false, columnDefinition="binary(32)") private byte[] NameHash;
    @Column(name="CreateDate", nullable=false) private LocalDateTime CreateDate;
    @OneToMany(mappedBy="EmailDomain") private Collection<User> Users = new ArrayList<>();

    public int getEmailDomainId() { return EmailDomainId; }
    public void setEmailDomainId(int v) { EmailDomainId = v; }
    public String getName() { return Name; }
    public void setName(String v) { Name = v; }
    public byte[] getNameHash() { return NameHash; }
    public void setNameHash(byte[] v) { NameHash = v; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime v) { CreateDate = v; }
    public Collection<User> getUsers() { return Users; }
    public void setUsers(Collection<User> v) { Users = v; }
}
```
FILE: Locale.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.util.ArrayList;
import java.util.Collection;

@Entity
@Table(name="Locale", schema="{{schema}}")
public class Locale {
    @Id @GeneratedValue(strategy=GenerationType.IDENTITY)
    @Column(name="LocaleId") private int LocaleId;
    @Column(name="ParentLocaleId") private Integer ParentLocaleId;
    @ManyToOne(fetch=FetchType.LAZY)
    @JoinColumn(name="ParentLocaleId", insertable=false, updatable=false)
    private Locale ParentLocale;
    @Column(name="IETFLanguageTag", length=16, nullable=false) private String IETFLanguageTag;
    @Column(name="LocaleName", length=64, nullable=false) private String LocaleName;
    @Column(name="IsActive", nullable=false) private boolean IsActive;
    @OneToMany(mappedBy="ParentLocale") private Collection<Locale> ChildLocales = new ArrayList<>();

    public int getLocaleId() { return LocaleId; }
    public void setLocaleId(int v) { LocaleId = v; }
    public Integer getParentLocaleId() { return ParentLocaleId; }
    public void setParentLocaleId(Integer v) { ParentLocaleId = v; }
    public Locale getParentLocale() { return ParentLocale; }
    public void setParentLocale(Locale v) { ParentLocale = v; }
    public String getIETFLanguageTag() { return IETFLanguageTag; }
    public void setIETFLanguageTag(String v) { IETFLanguageTag = v; }
    public String getLocaleName() { return LocaleName; }
    public void setLocaleName(String v) { LocaleName = v; }
    public boolean getIsActive() { return IsActive; }
    public void setIsActive(boolean v) { IsActive = v; }
    public Collection<Locale> getChildLocales() { return ChildLocales; }
    public void setChildLocales(Collection<Locale> v) { ChildLocales = v; }
}
```
FILE: Tag.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@Table(name="Tag", schema="{{schema}}")
public class Tag {
    @Id @GeneratedValue(strategy=GenerationType.IDENTITY)
    @Column(name="TagId") private int TagId;
    @Column(name="TagText", nullable=false, length=32) private String TagText;
    @Column(name="CreateDate", nullable=false) private LocalDateTime CreateDate;

    public int getTagId() { return TagId; }
    public void setTagId(int v) { TagId = v; }
    public String getTagText() { return TagText; }
    public void setTagText(String v) { TagText = v; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime v) { CreateDate = v; }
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
@Table(name="ImageAsset", schema="{{schema}}")
public class ImageAsset {
    @Id @GeneratedValue(strategy=GenerationType.IDENTITY)
    @Column(name="ImageAssetId") private int ImageAssetId;
    @Column(name="FileName", nullable=false, length=130) private String FileName;
    @Column(name="FileNameOnDisk", nullable=false, length=50, columnDefinition="varchar(50)") private String FileNameOnDisk;
    @Column(name="FileExtension", nullable=false, length=30) private String FileExtension;
    @Column(name="VerificationToken", nullable=false, columnDefinition="char(6)") private String VerificationToken;
    @Column(name="WidthInPixels", nullable=false) private int WidthInPixels;
    @Column(name="HeightInPixels", nullable=false) private int HeightInPixels;
    @Column(name="ImageCropAnchorLocationId") private Integer DefaultAnchorLocation;
    @Column(name="Title", nullable=false, length=130) private String Title;
    @Column(name="FileSizeInBytes", nullable=false) private long FileSizeInBytes;
    @Column(name="FileUpdateDate", nullable=false) private LocalDateTime FileUpdateDate;
    @Column(name="CreateDate", nullable=false) private LocalDateTime CreateDate;
    @Column(name="CreatorId", nullable=false) private int CreatorId;
    @ManyToOne(fetch=FetchType.LAZY, optional=false)
    @JoinColumn(name="CreatorId", insertable=false, updatable=false)
    private User Creator;
    @Column(name="UpdateDate", nullable=false) private LocalDateTime UpdateDate;
    @Column(name="UpdaterId", nullable=false) private int UpdaterId;
    @ManyToOne(fetch=FetchType.LAZY, optional=false)
    @JoinColumn(name="UpdaterId", insertable=false, updatable=false)
    private User Updater;
    @OneToMany(mappedBy="ImageAsset") private Collection<ImageAssetGroupItem> ImageAssetGroupItems = new ArrayList<>();
    @OneToMany(mappedBy="ImageAsset") private Collection<ImageAssetTag> ImageAssetTags = new ArrayList<>();

    public int getImageAssetId() { return ImageAssetId; }
    public void setImageAssetId(int v) { ImageAssetId = v; }
    public String getFileName() { return FileName; }
    public void setFileName(String v) { FileName = v; }
    public String getFileNameOnDisk() { return FileNameOnDisk; }
    public void setFileNameOnDisk(String v) { FileNameOnDisk = v; }
    public String getFileExtension() { return FileExtension; }
    public void setFileExtension(String v) { FileExtension = v; }
    public String getVerificationToken() { return VerificationToken; }
    public void setVerificationToken(String v) { VerificationToken = v; }
    public int getWidthInPixels() { return WidthInPixels; }
    public void setWidthInPixels(int v) { WidthInPixels = v; }
    public int getHeightInPixels() { return HeightInPixels; }
    public void setHeightInPixels(int v) { HeightInPixels = v; }
    public Integer getDefaultAnchorLocation() { return DefaultAnchorLocation; }
    public void setDefaultAnchorLocation(Integer v) { DefaultAnchorLocation = v; }
    public String getTitle() { return Title; }
    public void setTitle(String v) { Title = v; }
    public long getFileSizeInBytes() { return FileSizeInBytes; }
    public void setFileSizeInBytes(long v) { FileSizeInBytes = v; }
    public LocalDateTime getFileUpdateDate() { return FileUpdateDate; }
    public void setFileUpdateDate(LocalDateTime v) { FileUpdateDate = v; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime v) { CreateDate = v; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int v) { CreatorId = v; }
    public User getCreator() { return Creator; }
    public void setCreator(User v) { Creator = v; }
    public LocalDateTime getUpdateDate() { return UpdateDate; }
    public void setUpdateDate(LocalDateTime v) { UpdateDate = v; }
    public int getUpdaterId() { return UpdaterId; }
    public void setUpdaterId(int v) { UpdaterId = v; }
    public User getUpdater() { return Updater; }
    public void setUpdater(User v) { Updater = v; }
    public Collection<ImageAssetGroupItem> getImageAssetGroupItems() { return ImageAssetGroupItems; }
    public void setImageAssetGroupItems(Collection<ImageAssetGroupItem> v) { ImageAssetGroupItems = v; }
    public Collection<ImageAssetTag> getImageAssetTags() { return ImageAssetTags; }
    public void setImageAssetTags(Collection<ImageAssetTag> v) { ImageAssetTags = v; }
}
```
FILE: ImageAssetTag.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.io.Serializable;
import java.time.LocalDateTime;
import java.util.Objects;

@Entity
@Table(name="ImageAssetTag", schema="{{schema}}")
@IdClass(ImageAssetTag.Key.class)
public class ImageAssetTag {
    public static class Key implements Serializable {
        public int ImageAssetId;
        public int TagId;
        public boolean equals(Object o) {
            return o instanceof Key k && ImageAssetId == k.ImageAssetId && TagId == k.TagId;
        }
        public int hashCode() { return Objects.hash(ImageAssetId, TagId); }
    }

    @Id @Column(name="ImageAssetId") private int ImageAssetId;
    @Id @Column(name="TagId") private int TagId;
    @ManyToOne(fetch=FetchType.LAZY, optional=false)
    @JoinColumn(name="ImageAssetId", insertable=false, updatable=false)
    private ImageAsset ImageAsset;
    @ManyToOne(fetch=FetchType.LAZY, optional=false)
    @JoinColumn(name="TagId", insertable=false, updatable=false)
    private Tag Tag;
    @Column(name="CreateDate", nullable=false) private LocalDateTime CreateDate;
    @Column(name="CreatorId", nullable=false) private int CreatorId;
    @ManyToOne(fetch=FetchType.LAZY, optional=false)
    @JoinColumn(name="CreatorId", insertable=false, updatable=false)
    private User Creator;

    public int getImageAssetId() { return ImageAssetId; }
    public void setImageAssetId(int v) { ImageAssetId = v; }
    public ImageAsset getImageAsset() { return ImageAsset; }
    public void setImageAsset(ImageAsset v) { ImageAsset = v; }
    public int getTagId() { return TagId; }
    public void setTagId(int v) { TagId = v; }
    public Tag getTag() { return Tag; }
    public void setTag(Tag v) { Tag = v; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime v) { CreateDate = v; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int v) { CreatorId = v; }
    public User getCreator() { return Creator; }
    public void setCreator(User v) { Creator = v; }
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
@Table(name="ImageAssetGroup", schema="{{schema}}")
public class ImageAssetGroup {
    @Id @GeneratedValue(strategy=GenerationType.IDENTITY)
    @Column(name="ImageAssetGroupId") private int ImageAssetGroupId;
    @Column(name="GroupName", nullable=false, length=64) private String GroupName;
    @Column(name="ParentImageAssetGroupId") private Integer ParentImageAssetGroupId;
    @ManyToOne(fetch=FetchType.LAZY)
    @JoinColumn(name="ParentImageAssetGroupId", insertable=false, updatable=false)
    private ImageAssetGroup ParentImageAssetGroup;
    @Column(name="CreateDate", nullable=false) private LocalDateTime CreateDate;
    @Column(name="CreatorId", nullable=false) private int CreatorId;
    @ManyToOne(fetch=FetchType.LAZY, optional=false)
    @JoinColumn(name="CreatorId", insertable=false, updatable=false)
    private User Creator;
    @OneToMany(mappedBy="ImageAssetGroup") private Collection<ImageAssetGroupItem> ImageAssetGroupItems = new ArrayList<>();
    @OneToMany(mappedBy="ParentImageAssetGroup") private Collection<ImageAssetGroup> ChildImageAssetGroups = new ArrayList<>();

    public int getImageAssetGroupId() { return ImageAssetGroupId; }
    public void setImageAssetGroupId(int v) { ImageAssetGroupId = v; }
    public String getGroupName() { return GroupName; }
    public void setGroupName(String v) { GroupName = v; }
    public Integer getParentImageAssetGroupId() { return ParentImageAssetGroupId; }
    public void setParentImageAssetGroupId(Integer v) { ParentImageAssetGroupId = v; }
    public ImageAssetGroup getParentImageAssetGroup() { return ParentImageAssetGroup; }
    public void setParentImageAssetGroup(ImageAssetGroup v) { ParentImageAssetGroup = v; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime v) { CreateDate = v; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int v) { CreatorId = v; }
    public User getCreator() { return Creator; }
    public void setCreator(User v) { Creator = v; }
    public Collection<ImageAssetGroupItem> getImageAssetGroupItems() { return ImageAssetGroupItems; }
    public void setImageAssetGroupItems(Collection<ImageAssetGroupItem> v) { ImageAssetGroupItems = v; }
    public Collection<ImageAssetGroup> getChildImageAssetGroups() { return ChildImageAssetGroups; }
    public void setChildImageAssetGroups(Collection<ImageAssetGroup> v) { ChildImageAssetGroups = v; }
}
```
FILE: ImageAssetGroupItem.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.io.Serializable;
import java.time.LocalDateTime;
import java.util.Objects;

@Entity
@Table(name="ImageAssetGroupItem", schema="{{schema}}")
@IdClass(ImageAssetGroupItem.Key.class)
public class ImageAssetGroupItem {
    public static class Key implements Serializable {
        public int ImageAssetId;
        public int ImageAssetGroupId;
        public boolean equals(Object o) {
            return o instanceof Key k && ImageAssetId == k.ImageAssetId && ImageAssetGroupId == k.ImageAssetGroupId;
        }
        public int hashCode() { return Objects.hash(ImageAssetId, ImageAssetGroupId); }
    }

    @Id @Column(name="ImageAssetId") private int ImageAssetId;
    @Id @Column(name="ImageAssetGroupId") private int ImageAssetGroupId;
    @ManyToOne(fetch=FetchType.LAZY, optional=false)
    @JoinColumn(name="ImageAssetId", insertable=false, updatable=false)
    private ImageAsset ImageAsset;
    @ManyToOne(fetch=FetchType.LAZY, optional=false)
    @JoinColumn(name="ImageAssetGroupId", insertable=false, updatable=false)
    private ImageAssetGroup ImageAssetGroup;
    @Column(name="Ordering", nullable=false) private int Ordering;
    @Column(name="CreateDate", nullable=false) private LocalDateTime CreateDate;
    @Column(name="CreatorId", nullable=false) private int CreatorId;
    @ManyToOne(fetch=FetchType.LAZY, optional=false)
    @JoinColumn(name="CreatorId", insertable=false, updatable=false)
    private User Creator;

    public int getImageAssetId() { return ImageAssetId; }
    public void setImageAssetId(int v) { ImageAssetId = v; }
    public ImageAsset getImageAsset() { return ImageAsset; }
    public void setImageAsset(ImageAsset v) { ImageAsset = v; }
    public int getImageAssetGroupId() { return ImageAssetGroupId; }
    public void setImageAssetGroupId(int v) { ImageAssetGroupId = v; }
    public ImageAssetGroup getImageAssetGroup() { return ImageAssetGroup; }
    public void setImageAssetGroup(ImageAssetGroup v) { ImageAssetGroup = v; }
    public int getOrdering() { return Ordering; }
    public void setOrdering(int v) { Ordering = v; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime v) { CreateDate = v; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int v) { CreatorId = v; }
    public User getCreator() { return Creator; }
    public void setCreator(User v) { Creator = v; }
}
```
FILE: PageDirectory.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.Collection;
import java.util.LinkedHashSet;
import java.util.Set;

@Entity
@Table(name="PageDirectory", schema="{{schema}}")
public class PageDirectory {
    @Id @GeneratedValue(strategy=GenerationType.IDENTITY)
    @Column(name="PageDirectoryId") private int PageDirectoryId;
    @Column(name="ParentPageDirectoryId") private Integer ParentPageDirectoryId;
    @ManyToOne(fetch=FetchType.LAZY)
    @JoinColumn(name="ParentPageDirectoryId", insertable=false, updatable=false)
    private PageDirectory ParentPageDirectory;
    @Column(name="Name", length=200) private String Name;
    @Column(name="UrlPath", nullable=false, length=200) private String UrlPath;
    @Column(name="AccessRuleViolationActionId") private Integer AccessRuleViolationActionId;
    @Column(name="UserAreaCodeForSignInRedirect", columnDefinition="char(3)") private String UserAreaCodeForSignInRedirect;
    @ManyToOne(fetch=FetchType.LAZY)
    @JoinColumn(name="UserAreaCodeForSignInRedirect", insertable=false, updatable=false)
    private UserArea UserAreaForSignInRedirect;
    @Column(name="CreateDate", nullable=false) private LocalDateTime CreateDate;
    @Column(name="CreatorId", nullable=false) private int CreatorId;
    @ManyToOne(fetch=FetchType.LAZY, optional=false)
    @JoinColumn(name="CreatorId", insertable=false, updatable=false)
    private User Creator;
    @OneToMany(mappedBy="PageDirectory") private Collection<Page> Pages = new ArrayList<>();
    @OneToMany(mappedBy="ParentPageDirectory") private Collection<PageDirectory> ChildPageDirectories = new ArrayList<>();
    @OneToMany(mappedBy="PageDirectory") private Set<PageDirectoryLocale> PageDirectoryLocales = new LinkedHashSet<>();
    @OneToMany(mappedBy="PageDirectory") private Set<PageDirectoryAccessRule> AccessRules = new LinkedHashSet<>();
    @OneToMany(mappedBy="DescendantPageDirectory") private Collection<PageDirectoryClosure> AncestorPageDirectories = new ArrayList<>();
    @OneToMany(mappedBy="AncestorPageDirectory") private Collection<PageDirectoryClosure> DescendantPageDirectories = new ArrayList<>();
    @OneToOne(mappedBy="PageDirectory", fetch=FetchType.LAZY)
    private PageDirectoryPath PageDirectoryPath;

    public int getPageDirectoryId() { return PageDirectoryId; }
    public void setPageDirectoryId(int v) { PageDirectoryId = v; }
    public Integer getParentPageDirectoryId() { return ParentPageDirectoryId; }
    public void setParentPageDirectoryId(Integer v) { ParentPageDirectoryId = v; }
    public PageDirectory getParentPageDirectory() { return ParentPageDirectory; }
    public void setParentPageDirectory(PageDirectory v) { ParentPageDirectory = v; }
    public String getName() { return Name; }
    public void setName(String v) { Name = v; }
    public String getUrlPath() { return UrlPath; }
    public void setUrlPath(String v) { UrlPath = v; }
    public Integer getAccessRuleViolationActionId() { return AccessRuleViolationActionId; }
    public void setAccessRuleViolationActionId(Integer v) { AccessRuleViolationActionId = v; }
    public String getUserAreaCodeForSignInRedirect() { return UserAreaCodeForSignInRedirect; }
    public void setUserAreaCodeForSignInRedirect(String v) { UserAreaCodeForSignInRedirect = v; }
    public UserArea getUserAreaForSignInRedirect() { return UserAreaForSignInRedirect; }
    public void setUserAreaForSignInRedirect(UserArea v) { UserAreaForSignInRedirect = v; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime v) { CreateDate = v; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int v) { CreatorId = v; }
    public User getCreator() { return Creator; }
    public void setCreator(User v) { Creator = v; }
    public Collection<Page> getPages() { return Pages; }
    public void setPages(Collection<Page> v) { Pages = v; }
    public Collection<PageDirectory> getChildPageDirectories() { return ChildPageDirectories; }
    public void setChildPageDirectories(Collection<PageDirectory> v) { ChildPageDirectories = v; }
    public Set<PageDirectoryLocale> getPageDirectoryLocales() { return PageDirectoryLocales; }
    public void setPageDirectoryLocales(Set<PageDirectoryLocale> v) { PageDirectoryLocales = v; }
    public Set<PageDirectoryAccessRule> getAccessRules() { return AccessRules; }
    public void setAccessRules(Set<PageDirectoryAccessRule> v) { AccessRules = v; }
    public Collection<PageDirectoryClosure> getAncestorPageDirectories() { return AncestorPageDirectories; }
    public void setAncestorPageDirectories(Collection<PageDirectoryClosure> v) { AncestorPageDirectories = v; }
    public Collection<PageDirectoryClosure> getDescendantPageDirectories() { return DescendantPageDirectories; }
    public void setDescendantPageDirectories(Collection<PageDirectoryClosure> v) { DescendantPageDirectories = v; }
    public PageDirectoryPath getPageDirectoryPath() { return PageDirectoryPath; }
    public void setPageDirectoryPath(PageDirectoryPath v) { PageDirectoryPath = v; }
    public int GetId() { return PageDirectoryId; }
}
```
FILE: PageDirectoryClosure.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.io.Serializable;
import java.util.Objects;

@Entity
@Table(name="PageDirectoryClosure", schema="{{schema}}")
@IdClass(PageDirectoryClosure.Key.class)
public class PageDirectoryClosure {
    public static class Key implements Serializable {
        public int AncestorPageDirectoryId;
        public int DescendantPageDirectoryId;
        public boolean equals(Object o) {
            return o instanceof Key k && AncestorPageDirectoryId == k.AncestorPageDirectoryId
                    && DescendantPageDirectoryId == k.DescendantPageDirectoryId;
        }
        public int hashCode() { return Objects.hash(AncestorPageDirectoryId, DescendantPageDirectoryId); }
    }

    @Id @Column(name="AncestorPageDirectoryId") private int AncestorPageDirectoryId;
    @Id @Column(name="DescendantPageDirectoryId") private int DescendantPageDirectoryId;
    @ManyToOne(fetch=FetchType.LAZY, optional=false)
    @JoinColumn(name="AncestorPageDirectoryId", insertable=false, updatable=false)
    private PageDirectory AncestorPageDirectory;
    @ManyToOne(fetch=FetchType.LAZY, optional=false)
    @JoinColumn(name="DescendantPageDirectoryId", insertable=false, updatable=false)
    private PageDirectory DescendantPageDirectory;
    @Column(name="Distance", nullable=false) private int Distance;

    public int getAncestorPageDirectoryId() { return AncestorPageDirectoryId; }
    public void setAncestorPageDirectoryId(int v) { AncestorPageDirectoryId = v; }
    public PageDirectory getAncestorPageDirectory() { return AncestorPageDirectory; }
    public void setAncestorPageDirectory(PageDirectory v) { AncestorPageDirectory = v; }
    public int getDescendantPageDirectoryId() { return DescendantPageDirectoryId; }
    public void setDescendantPageDirectoryId(int v) { DescendantPageDirectoryId = v; }
    public PageDirectory getDescendantPageDirectory() { return DescendantPageDirectory; }
    public void setDescendantPageDirectory(PageDirectory v) { DescendantPageDirectory = v; }
    public int getDistance() { return Distance; }
    public void setDistance(int v) { Distance = v; }
}
```
FILE: PageDirectoryPath.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;

@Entity
@Table(name="PageDirectoryPath", schema="{{schema}}")
public class PageDirectoryPath {
    @Id @Column(name="PageDirectoryId") private int PageDirectoryId;
    @OneToOne(fetch=FetchType.LAZY, optional=false)
    @JoinColumn(name="PageDirectoryId", insertable=false, updatable=false)
    private PageDirectory PageDirectory;
    @Column(name="Depth", nullable=false) private int Depth;
    @Column(name="FullUrlPath", nullable=false, columnDefinition="nvarchar(max)") private String FullUrlPath;

    public int getPageDirectoryId() { return PageDirectoryId; }
    public void setPageDirectoryId(int v) { PageDirectoryId = v; }
    public PageDirectory getPageDirectory() { return PageDirectory; }
    public void setPageDirectory(PageDirectory v) { PageDirectory = v; }
    public int getDepth() { return Depth; }
    public void setDepth(int v) { Depth = v; }
    public String getFullUrlPath() { return FullUrlPath; }
    public void setFullUrlPath(String v) { FullUrlPath = v; }
}
```
FILE: PageDirectoryLocale.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@Table(name="PageDirectoryLocale", schema="{{schema}}")
public class PageDirectoryLocale {
    @Id @GeneratedValue(strategy=GenerationType.IDENTITY)
    @Column(name="PageDirectoryLocaleId") private int PageDirectoryLocaleId;
    @Column(name="PageDirectoryId", nullable=false) private int PageDirectoryId;
    @ManyToOne(fetch=FetchType.LAZY, optional=false)
    @JoinColumn(name="PageDirectoryId", insertable=false, updatable=false)
    private PageDirectory PageDirectory;
    @Column(name="LocaleId", nullable=false) private int LocaleId;
    @ManyToOne(fetch=FetchType.LAZY, optional=false)
    @JoinColumn(name="LocaleId", insertable=false, updatable=false)
    private Locale Locale;
    @Column(name="UrlPath", nullable=false, length=64) private String UrlPath;
    @Column(name="CreateDate", nullable=false) private LocalDateTime CreateDate;
    @Column(name="CreatorId", nullable=false) private int CreatorId;
    @ManyToOne(fetch=FetchType.LAZY, optional=false)
    @JoinColumn(name="CreatorId", insertable=false, updatable=false)
    private User Creator;

    public int getPageDirectoryLocaleId() { return PageDirectoryLocaleId; }
    public void setPageDirectoryLocaleId(int v) { PageDirectoryLocaleId = v; }
    public int getPageDirectoryId() { return PageDirectoryId; }
    public void setPageDirectoryId(int v) { PageDirectoryId = v; }
    public PageDirectory getPageDirectory() { return PageDirectory; }
    public void setPageDirectory(PageDirectory v) { PageDirectory = v; }
    public int getLocaleId() { return LocaleId; }
    public void setLocaleId(int v) { LocaleId = v; }
    public Locale getLocale() { return Locale; }
    public void setLocale(Locale v) { Locale = v; }
    public String getUrlPath() { return UrlPath; }
    public void setUrlPath(String v) { UrlPath = v; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime v) { CreateDate = v; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int v) { CreatorId = v; }
    public User getCreator() { return Creator; }
    public void setCreator(User v) { Creator = v; }
}
```
FILE: PageDirectoryAccessRule.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@Table(name="PageDirectoryAccessRule", schema="{{schema}}")
public class PageDirectoryAccessRule {
    @Id @GeneratedValue(strategy=GenerationType.IDENTITY)
    @Column(name="PageDirectoryAccessRuleId") private int PageDirectoryAccessRuleId;
    @Column(name="PageDirectoryId", nullable=false) private int PageDirectoryId;
    @ManyToOne(fetch=FetchType.LAZY, optional=false)
    @JoinColumn(name="PageDirectoryId", insertable=false, updatable=false)
    private PageDirectory PageDirectory;
    @Column(name="UserAreaCode", nullable=false, columnDefinition="char(3)") private String UserAreaCode;
    @ManyToOne(fetch=FetchType.LAZY, optional=false)
    @JoinColumn(name="UserAreaCode", insertable=false, updatable=false)
    private UserArea UserArea;
    @Column(name="RoleId") private Integer RoleId;
    @ManyToOne(fetch=FetchType.LAZY)
    @JoinColumn(name="RoleId", insertable=false, updatable=false)
    private Role Role;
    @Column(name="CreateDate", nullable=false) private LocalDateTime CreateDate;
    @Column(name="CreatorId", nullable=false) private int CreatorId;
    @ManyToOne(fetch=FetchType.LAZY, optional=false)
    @JoinColumn(name="CreatorId", insertable=false, updatable=false)
    private User Creator;

    public int getPageDirectoryAccessRuleId() { return PageDirectoryAccessRuleId; }
    public void setPageDirectoryAccessRuleId(int v) { PageDirectoryAccessRuleId = v; }
    public int getPageDirectoryId() { return PageDirectoryId; }
    public void setPageDirectoryId(int v) { PageDirectoryId = v; }
    public PageDirectory getPageDirectory() { return PageDirectory; }
    public void setPageDirectory(PageDirectory v) { PageDirectory = v; }
    public String getUserAreaCode() { return UserAreaCode; }
    public void setUserAreaCode(String v) { UserAreaCode = v; }
    public UserArea getUserArea() { return UserArea; }
    public void setUserArea(UserArea v) { UserArea = v; }
    public Integer getRoleId() { return RoleId; }
    public void setRoleId(Integer v) { RoleId = v; }
    public Role getRole() { return Role; }
    public void setRole(Role v) { Role = v; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime v) { CreateDate = v; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int v) { CreatorId = v; }
    public User getCreator() { return Creator; }
    public void setCreator(User v) { Creator = v; }
    public int GetId() { return PageDirectoryAccessRuleId; }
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
@Table(name="PageTemplate", schema="{{schema}}")
public class PageTemplate {
    @Id @GeneratedValue(strategy=GenerationType.IDENTITY)
    @Column(name="PageTemplateId") private int PageTemplateId;
    @Column(name="PageTypeId", nullable=false) private int PageTypeId;
    @Column(name="FileName", nullable=false, length=100) private String FileName;
    @Column(name="FullPath", nullable=false, length=400) private String FullPath;
    @Column(name="Name", nullable=false, length=100) private String Name;
    @Column(name="Description", columnDefinition="nvarchar(max)") private String Description;
    @Column(name="CustomEntityDefinitionCode", columnDefinition="char(6)") private String CustomEntityDefinitionCode;
    @Column(name="CustomEntityModelType", length=400) private String CustomEntityModelType;
    @Column(name="IsArchived", nullable=false) private boolean IsArchived;
    @Column(name="CreateDate", nullable=false) private LocalDateTime CreateDate;
    @Column(name="UpdateDate", nullable=false) private LocalDateTime UpdateDate;
    @OneToMany(mappedBy="PageTemplate") private Collection<PageTemplateRegion> PageTemplateRegions = new ArrayList<>();
    @OneToMany(mappedBy="PageTemplate") private Collection<PageVersion> PageVersions = new ArrayList<>();

    public int getPageTemplateId() { return PageTemplateId; }
    public void setPageTemplateId(int v) { PageTemplateId = v; }
    public int getPageTypeId() { return PageTypeId; }
    public void setPageTypeId(int v) { PageTypeId = v; }
    public String getFileName() { return FileName; }
    public void setFileName(String v) { FileName = v; }
    public String getFullPath() { return FullPath; }
    public void setFullPath(String v) { FullPath = v; }
    public String getName() { return Name; }
    public void setName(String v) { Name = v; }
    public String getDescription() { return Description; }
    public void setDescription(String v) { Description = v; }
    public String getCustomEntityDefinitionCode() { return CustomEntityDefinitionCode; }
    public void setCustomEntityDefinitionCode(String v) { CustomEntityDefinitionCode = v; }
    public String getCustomEntityModelType() { return CustomEntityModelType; }
    public void setCustomEntityModelType(String v) { CustomEntityModelType = v; }
    public boolean getIsArchived() { return IsArchived; }
    public void setIsArchived(boolean v) { IsArchived = v; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime v) { CreateDate = v; }
    public LocalDateTime getUpdateDate() { return UpdateDate; }
    public void setUpdateDate(LocalDateTime v) { UpdateDate = v; }
    public Collection<PageTemplateRegion> getPageTemplateRegions() { return PageTemplateRegions; }
    public void setPageTemplateRegions(Collection<PageTemplateRegion> v) { PageTemplateRegions = v; }
    public Collection<PageVersion> getPageVersions() { return PageVersions; }
    public void setPageVersions(Collection<PageVersion> v) { PageVersions = v; }
    public boolean IsCustomEntityTemplate() {
        return CustomEntityDefinitionCode != null && !CustomEntityDefinitionCode.isBlank();
    }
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
@Table(name="PageTemplateRegion", schema="{{schema}}")
public class PageTemplateRegion {
    @Id @GeneratedValue(strategy=GenerationType.IDENTITY)
    @Column(name="PageTemplateRegionId") private int PageTemplateRegionId;
    @Column(name="PageTemplateId", nullable=false) private int PageTemplateId;
    @ManyToOne(fetch=FetchType.LAZY, optional=false)
    @JoinColumn(name="PageTemplateId", insertable=false, updatable=false)
    private PageTemplate PageTemplate;
    @Column(name="Name", nullable=false, length=50) private String Name;
    @Column(name="IsCustomEntityRegion", nullable=false) private boolean IsCustomEntityRegion;
    @Column(name="CreateDate", nullable=false) private LocalDateTime CreateDate;
    @Column(name="UpdateDate", nullable=false) private LocalDateTime UpdateDate;
    @OneToMany(mappedBy="PageTemplateRegion") private Collection<PageVersionBlock> PageVersionBlocks = new ArrayList<>();

    public int getPageTemplateRegionId() { return PageTemplateRegionId; }
    public void setPageTemplateRegionId(int v) { PageTemplateRegionId = v; }
    public int getPageTemplateId() { return PageTemplateId; }
    public void setPageTemplateId(int v) { PageTemplateId = v; }
    public PageTemplate getPageTemplate() { return PageTemplate; }
    public void setPageTemplate(PageTemplate v) { PageTemplate = v; }
    public String getName() { return Name; }
    public void setName(String v) { Name = v; }
    public boolean getIsCustomEntityRegion() { return IsCustomEntityRegion; }
    public void setIsCustomEntityRegion(boolean v) { IsCustomEntityRegion = v; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime v) { CreateDate = v; }
    public LocalDateTime getUpdateDate() { return UpdateDate; }
    public void setUpdateDate(LocalDateTime v) { UpdateDate = v; }
    public Collection<PageVersionBlock> getPageVersionBlocks() { return PageVersionBlocks; }
    public void setPageVersionBlocks(Collection<PageVersionBlock> v) { PageVersionBlocks = v; }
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
@Table(name="PageBlockType", schema="{{schema}}")
public class PageBlockType {
    @Id @GeneratedValue(strategy=GenerationType.IDENTITY)
    @Column(name="PageBlockTypeId") private int PageBlockTypeId;
    @Column(name="Name", nullable=false, length=50) private String Name;
    @Column(name="Description", columnDefinition="nvarchar(max)") private String Description;
    @Column(name="FileName", nullable=false, length=50) private String FileName;
    @Column(name="IsArchived", nullable=false) private boolean IsArchived;
    @Column(name="CreateDate", nullable=false) private LocalDateTime CreateDate;
    @Column(name="UpdateDate", nullable=false) private LocalDateTime UpdateDate;
    @OneToMany(mappedBy="PageBlockType") private Collection<PageBlockTypeTemplate> PageBlockTemplates = new ArrayList<>();
    @OneToMany(mappedBy="PageBlockType") private Collection<PageVersionBlock> PageVersionBlocks = new ArrayList<>();

    public int getPageBlockTypeId() { return PageBlockTypeId; }
    public void setPageBlockTypeId(int v) { PageBlockTypeId = v; }
    public String getName() { return Name; }
    public void setName(String v) { Name = v; }
    public String getDescription() { return Description; }
    public void setDescription(String v) { Description = v; }
    public String getFileName() { return FileName; }
    public void setFileName(String v) { FileName = v; }
    public boolean getIsArchived() { return IsArchived; }
    public void setIsArchived(boolean v) { IsArchived = v; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime v) { CreateDate = v; }
    public LocalDateTime getUpdateDate() { return UpdateDate; }
    public void setUpdateDate(LocalDateTime v) { UpdateDate = v; }
    public Collection<PageBlockTypeTemplate> getPageBlockTemplates() { return PageBlockTemplates; }
    public void setPageBlockTemplates(Collection<PageBlockTypeTemplate> v) { PageBlockTemplates = v; }
    public Collection<PageVersionBlock> getPageVersionBlocks() { return PageVersionBlocks; }
    public void setPageVersionBlocks(Collection<PageVersionBlock> v) { PageVersionBlocks = v; }
}
```
FILE: PageBlockTypeTemplate.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@Table(name="PageBlockTypeTemplate", schema="{{schema}}")
public class PageBlockTypeTemplate {
    @Id @GeneratedValue(strategy=GenerationType.IDENTITY)
    @Column(name="PageBlockTypeTemplateId") private int PageBlockTypeTemplateId;
    @Column(name="PageBlockTypeId", nullable=false) private int PageBlockTypeId;
    @ManyToOne(fetch=FetchType.LAZY, optional=false)
    @JoinColumn(name="PageBlockTypeId", insertable=false, updatable=false)
    private PageBlockType PageBlockType;
    @Column(name="Name", nullable=false, length=50) private String Name;
    @Column(name="Description", columnDefinition="nvarchar(max)") private String Description;
    @Column(name="FileName", nullable=false, length=50) private String FileName;
    @Column(name="CreateDate", nullable=false) private LocalDateTime CreateDate;

    public int getPageBlockTypeTemplateId() { return PageBlockTypeTemplateId; }
    public void setPageBlockTypeTemplateId(int v) { PageBlockTypeTemplateId = v; }
    public int getPageBlockTypeId() { return PageBlockTypeId; }
    public void setPageBlockTypeId(int v) { PageBlockTypeId = v; }
    public PageBlockType getPageBlockType() { return PageBlockType; }
    public void setPageBlockType(PageBlockType v) { PageBlockType = v; }
    public String getName() { return Name; }
    public void setName(String v) { Name = v; }
    public String getDescription() { return Description; }
    public void setDescription(String v) { Description = v; }
    public String getFileName() { return FileName; }
    public void setFileName(String v) { FileName = v; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime v) { CreateDate = v; }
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
@Table(name="Page", schema="{{schema}}")
public class Page {
    @Id @GeneratedValue(strategy=GenerationType.IDENTITY)
    @Column(name="PageId") private int PageId;
    @Column(name="PageDirectoryId", nullable=false) private int PageDirectoryId;
    @ManyToOne(fetch=FetchType.LAZY, optional=false)
    @JoinColumn(name="PageDirectoryId", insertable=false, updatable=false)
    private PageDirectory PageDirectory;
    @Column(name="LocaleId") private Integer LocaleId;
    @ManyToOne(fetch=FetchType.LAZY)
    @JoinColumn(name="LocaleId", insertable=false, updatable=false)
    private Locale Locale;
    @Column(name="UrlPath", nullable=false, length=200) private String UrlPath;
    @Column(name="PageTypeId", nullable=false) private int PageTypeId;
    @Column(name="CustomEntityDefinitionCode", columnDefinition="char(6)") private String CustomEntityDefinitionCode;
    @Column(name="PublishStatusCode", nullable=false, columnDefinition="char(1)") private String PublishStatusCode;
    @Column(name="PublishDate") private LocalDateTime PublishDate;
    @Column(name="LastPublishDate") private LocalDateTime LastPublishDate;
    @Column(name="AccessRuleViolationActionId", nullable=false) private int AccessRuleViolationActionId;
    @Column(name="UserAreaCodeForSignInRedirect", columnDefinition="char(3)") private String UserAreaCodeForSignInRedirect;
    @ManyToOne(fetch=FetchType.LAZY)
    @JoinColumn(name="UserAreaCodeForSignInRedirect", insertable=false, updatable=false)
    private UserArea UserAreaForSignInRedirect;
    @Column(name="CreateDate", nullable=false) private LocalDateTime CreateDate;
    @Column(name="CreatorId", nullable=false) private int CreatorId;
    @ManyToOne(fetch=FetchType.LAZY, optional=false)
    @JoinColumn(name="CreatorId", insertable=false, updatable=false)
    private User Creator;
    @OneToMany(mappedBy="Page") private Collection<PageGroupItem> PageGroupItems = new ArrayList<>();
    @OneToMany(mappedBy="Page") private Collection<PageTag> PageTags = new ArrayList<>();
    @OneToMany(mappedBy="Page") private Collection<PageVersion> PageVersions = new ArrayList<>();
    @OneToMany(mappedBy="Page") private Collection<PagePublishStatusQuery> PagePublishStatusQueries = new ArrayList<>();
    @OneToMany(mappedBy="Page") private Collection<PageAccessRule> AccessRules = new ArrayList<>();

    public int getPageId() { return PageId; }
    public void setPageId(int v) { PageId = v; }
    public int getPageDirectoryId() { return PageDirectoryId; }
    public void setPageDirectoryId(int v) { PageDirectoryId = v; }
    public PageDirectory getPageDirectory() { return PageDirectory; }
    public void setPageDirectory(PageDirectory v) { PageDirectory = v; }
    public Integer getLocaleId() { return LocaleId; }
    public void setLocaleId(Integer v) { LocaleId = v; }
    public Locale getLocale() { return Locale; }
    public void setLocale(Locale v) { Locale = v; }
    public String getUrlPath() { return UrlPath; }
    public void setUrlPath(String v) { UrlPath = v; }
    public int getPageTypeId() { return PageTypeId; }
    public void setPageTypeId(int v) { PageTypeId = v; }
    public String getCustomEntityDefinitionCode() { return CustomEntityDefinitionCode; }
    public void setCustomEntityDefinitionCode(String v) { CustomEntityDefinitionCode = v; }
    public String getPublishStatusCode() { return PublishStatusCode; }
    public void setPublishStatusCode(String v) { PublishStatusCode = v; }
    public LocalDateTime getPublishDate() { return PublishDate; }
    public void setPublishDate(LocalDateTime v) { PublishDate = v; }
    public LocalDateTime getLastPublishDate() { return LastPublishDate; }
    public void setLastPublishDate(LocalDateTime v) { LastPublishDate = v; }
    public int getAccessRuleViolationActionId() { return AccessRuleViolationActionId; }
    public void setAccessRuleViolationActionId(int v) { AccessRuleViolationActionId = v; }
    public String getUserAreaCodeForSignInRedirect() { return UserAreaCodeForSignInRedirect; }
    public void setUserAreaCodeForSignInRedirect(String v) { UserAreaCodeForSignInRedirect = v; }
    public UserArea getUserAreaForSignInRedirect() { return UserAreaForSignInRedirect; }
    public void setUserAreaForSignInRedirect(UserArea v) { UserAreaForSignInRedirect = v; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime v) { CreateDate = v; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int v) { CreatorId = v; }
    public User getCreator() { return Creator; }
    public void setCreator(User v) { Creator = v; }
    public Collection<PageGroupItem> getPageGroupItems() { return PageGroupItems; }
    public void setPageGroupItems(Collection<PageGroupItem> v) { PageGroupItems = v; }
    public Collection<PageTag> getPageTags() { return PageTags; }
    public void setPageTags(Collection<PageTag> v) { PageTags = v; }
    public Collection<PageVersion> getPageVersions() { return PageVersions; }
    public void setPageVersions(Collection<PageVersion> v) { PageVersions = v; }
    public Collection<PagePublishStatusQuery> getPagePublishStatusQueries() { return PagePublishStatusQueries; }
    public void setPagePublishStatusQueries(Collection<PagePublishStatusQuery> v) { PagePublishStatusQueries = v; }
    public Collection<PageAccessRule> getAccessRules() { return AccessRules; }
    public void setAccessRules(Collection<PageAccessRule> v) { AccessRules = v; }
    public int GetId() { return PageId; }
}
```
FILE: PageAccessRule.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@Table(name="PageAccessRule", schema="{{schema}}")
public class PageAccessRule {
    @Id @GeneratedValue(strategy=GenerationType.IDENTITY)
    @Column(name="PageAccessRuleId") private int PageAccessRuleId;
    @Column(name="PageId", nullable=false) private int PageId;
    @ManyToOne(fetch=FetchType.LAZY, optional=false)
    @JoinColumn(name="PageId", insertable=false, updatable=false)
    private Page Page;
    @Column(name="UserAreaCode", nullable=false, columnDefinition="char(3)") private String UserAreaCode;
    @ManyToOne(fetch=FetchType.LAZY, optional=false)
    @JoinColumn(name="UserAreaCode", insertable=false, updatable=false)
    private UserArea UserArea;
    @Column(name="RoleId") private Integer RoleId;
    @ManyToOne(fetch=FetchType.LAZY)
    @JoinColumn(name="RoleId", insertable=false, updatable=false)
    private Role Role;
    @Column(name="CreateDate", nullable=false) private LocalDateTime CreateDate;
    @Column(name="CreatorId", nullable=false) private int CreatorId;
    @ManyToOne(fetch=FetchType.LAZY, optional=false)
    @JoinColumn(name="CreatorId", insertable=false, updatable=false)
    private User Creator;

    public int getPageAccessRuleId() { return PageAccessRuleId; }
    public void setPageAccessRuleId(int v) { PageAccessRuleId = v; }
    public int getPageId() { return PageId; }
    public void setPageId(int v) { PageId = v; }
    public Page getPage() { return Page; }
    public void setPage(Page v) { Page = v; }
    public String getUserAreaCode() { return UserAreaCode; }
    public void setUserAreaCode(String v) { UserAreaCode = v; }
    public UserArea getUserArea() { return UserArea; }
    public void setUserArea(UserArea v) { UserArea = v; }
    public Integer getRoleId() { return RoleId; }
    public void setRoleId(Integer v) { RoleId = v; }
    public Role getRole() { return Role; }
    public void setRole(Role v) { Role = v; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime v) { CreateDate = v; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int v) { CreatorId = v; }
    public User getCreator() { return Creator; }
    public void setCreator(User v) { Creator = v; }
    public int GetId() { return PageAccessRuleId; }
}
```
FILE: PageTag.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.io.Serializable;
import java.time.LocalDateTime;
import java.util.Objects;

@Entity
@Table(name="PageTag", schema="{{schema}}")
@IdClass(PageTag.Key.class)
public class PageTag {
    public static class Key implements Serializable {
        public int PageId;
        public int TagId;
        public boolean equals(Object o) {
            return o instanceof Key k && PageId == k.PageId && TagId == k.TagId;
        }
        public int hashCode() { return Objects.hash(PageId, TagId); }
    }

    @Id @Column(name="PageId") private int PageId;
    @Id @Column(name="TagId") private int TagId;
    @ManyToOne(fetch=FetchType.LAZY, optional=false)
    @JoinColumn(name="PageId", insertable=false, updatable=false)
    private Page Page;
    @ManyToOne(fetch=FetchType.LAZY, optional=false)
    @JoinColumn(name="TagId", insertable=false, updatable=false)
    private Tag Tag;
    @Column(name="CreateDate", nullable=false) private LocalDateTime CreateDate;
    @Column(name="CreatorId", nullable=false) private int CreatorId;
    @ManyToOne(fetch=FetchType.LAZY, optional=false)
    @JoinColumn(name="CreatorId", insertable=false, updatable=false)
    private User Creator;

    public int getPageId() { return PageId; }
    public void setPageId(int v) { PageId = v; }
    public Page getPage() { return Page; }
    public void setPage(Page v) { Page = v; }
    public int getTagId() { return TagId; }
    public void setTagId(int v) { TagId = v; }
    public Tag getTag() { return Tag; }
    public void setTag(Tag v) { Tag = v; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime v) { CreateDate = v; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int v) { CreatorId = v; }
    public User getCreator() { return Creator; }
    public void setCreator(User v) { Creator = v; }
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
@Table(name="PageGroup", schema="{{schema}}")
public class PageGroup {
    @Id @GeneratedValue(strategy=GenerationType.IDENTITY)
    @Column(name="PageGroupId") private int PageGroupId;
    @Column(name="GroupName", nullable=false, length=64) private String GroupName;
    @Column(name="ParentPageGroupId") private Integer ParentGroupId;
    @ManyToOne(fetch=FetchType.LAZY)
    @JoinColumn(name="ParentPageGroupId", insertable=false, updatable=false)
    private PageGroup ParentPageGroup;
    @Column(name="CreateDate", nullable=false) private LocalDateTime CreateDate;
    @Column(name="CreatorId", nullable=false) private int CreatorId;
    @ManyToOne(fetch=FetchType.LAZY, optional=false)
    @JoinColumn(name="CreatorId", insertable=false, updatable=false)
    private User Creator;
    @OneToMany(mappedBy="PageGroup") private Collection<PageGroupItem> PageGroupItems = new ArrayList<>();
    @OneToMany(mappedBy="ParentPageGroup") private Collection<PageGroup> ChildPageGroups = new ArrayList<>();

    public int getPageGroupId() { return PageGroupId; }
    public void setPageGroupId(int v) { PageGroupId = v; }
    public String getGroupName() { return GroupName; }
    public void setGroupName(String v) { GroupName = v; }
    public Integer getParentGroupId() { return ParentGroupId; }
    public void setParentGroupId(Integer v) { ParentGroupId = v; }
    public PageGroup getParentPageGroup() { return ParentPageGroup; }
    public void setParentPageGroup(PageGroup v) { ParentPageGroup = v; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime v) { CreateDate = v; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int v) { CreatorId = v; }
    public User getCreator() { return Creator; }
    public void setCreator(User v) { Creator = v; }
    public Collection<PageGroupItem> getPageGroupItems() { return PageGroupItems; }
    public void setPageGroupItems(Collection<PageGroupItem> v) { PageGroupItems = v; }
    public Collection<PageGroup> getChildPageGroups() { return ChildPageGroups; }
    public void setChildPageGroups(Collection<PageGroup> v) { ChildPageGroups = v; }
}
```
FILE: PageGroupItem.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.io.Serializable;
import java.time.LocalDateTime;
import java.util.Objects;

@Entity
@Table(name="PageGroupItem", schema="{{schema}}")
@IdClass(PageGroupItem.Key.class)
public class PageGroupItem {
    public static class Key implements Serializable {
        public int PageId;
        public int PageGroupId;
        public boolean equals(Object o) {
            return o instanceof Key k && PageId == k.PageId && PageGroupId == k.PageGroupId;
        }
        public int hashCode() { return Objects.hash(PageId, PageGroupId); }
    }

    @Id @Column(name="PageId") private int PageId;
    @Id @Column(name="PageGroupId") private int PageGroupId;
    @ManyToOne(fetch=FetchType.LAZY, optional=false)
    @JoinColumn(name="PageId", insertable=false, updatable=false)
    private Page Page;
    @ManyToOne(fetch=FetchType.LAZY, optional=false)
    @JoinColumn(name="PageGroupId", insertable=false, updatable=false)
    private PageGroup PageGroup;
    @Column(name="Ordering", nullable=false) private int Ordering;
    @Column(name="CreateDate", nullable=false) private LocalDateTime CreateDate;
    @Column(name="CreatorId", nullable=false) private int CreatorId;
    @ManyToOne(fetch=FetchType.LAZY, optional=false)
    @JoinColumn(name="CreatorId", insertable=false, updatable=false)
    private User Creator;

    public int getPageId() { return PageId; }
    public void setPageId(int v) { PageId = v; }
    public Page getPage() { return Page; }
    public void setPage(Page v) { Page = v; }
    public int getPageGroupId() { return PageGroupId; }
    public void setPageGroupId(int v) { PageGroupId = v; }
    public PageGroup getPageGroup() { return PageGroup; }
    public void setPageGroup(PageGroup v) { PageGroup = v; }
    public int getOrdering() { return Ordering; }
    public void setOrdering(int v) { Ordering = v; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime v) { CreateDate = v; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int v) { CreatorId = v; }
    public User getCreator() { return Creator; }
    public void setCreator(User v) { Creator = v; }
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
@Table(name="PageVersion", schema="{{schema}}")
public class PageVersion {
    @Id @GeneratedValue(strategy=GenerationType.IDENTITY)
    @Column(name="PageVersionId") private int PageVersionId;
    @Column(name="PageId", nullable=false) private int PageId;
    @ManyToOne(fetch=FetchType.LAZY, optional=false)
    @JoinColumn(name="PageId", insertable=false, updatable=false)
    private Page Page;
    @Column(name="PageTemplateId", nullable=false) private int PageTemplateId;
    @ManyToOne(fetch=FetchType.LAZY, optional=false)
    @JoinColumn(name="PageTemplateId", insertable=false, updatable=false)
    private PageTemplate PageTemplate;
    @Column(name="DisplayVersion", nullable=false) private int DisplayVersion;
    @Column(name="Title", nullable=false, length=300) private String Title;
    @Column(name="MetaDescription", length=300) private String MetaDescription;
    @Column(name="WorkFlowStatusId", nullable=false) private int WorkFlowStatusId;
    @Column(name="ExcludeFromSitemap", nullable=false) private boolean ExcludeFromSitemap;
    @Column(name="OpenGraphTitle", length=300) private String OpenGraphTitle;
    @Column(name="OpenGraphDescription", columnDefinition="nvarchar(max)") private String OpenGraphDescription;
    @Column(name="OpenGraphImageId") private Integer OpenGraphImageId;
    @ManyToOne(fetch=FetchType.LAZY)
    @JoinColumn(name="OpenGraphImageId", insertable=false, updatable=false)
    private ImageAsset OpenGraphImageAsset;
    @Column(name="CreateDate", nullable=false) private LocalDateTime CreateDate;
    @Column(name="CreatorId", nullable=false) private int CreatorId;
    @ManyToOne(fetch=FetchType.LAZY, optional=false)
    @JoinColumn(name="CreatorId", insertable=false, updatable=false)
    private User Creator;
    @OneToMany(mappedBy="PageVersion") private Collection<PagePublishStatusQuery> PagePublishStatusQueries = new ArrayList<>();
    @OneToMany(mappedBy="PageVersion") private Collection<PageVersionBlock> PageVersionBlocks = new ArrayList<>();

    public int getPageVersionId() { return PageVersionId; }
    public void setPageVersionId(int v) { PageVersionId = v; }
    public int getPageId() { return PageId; }
    public void setPageId(int v) { PageId = v; }
    public Page getPage() { return Page; }
    public void setPage(Page v) { Page = v; }
    public int getPageTemplateId() { return PageTemplateId; }
    public void setPageTemplateId(int v) { PageTemplateId = v; }
    public PageTemplate getPageTemplate() { return PageTemplate; }
    public void setPageTemplate(PageTemplate v) { PageTemplate = v; }
    public int getDisplayVersion() { return DisplayVersion; }
    public void setDisplayVersion(int v) { DisplayVersion = v; }
    public String getTitle() { return Title; }
    public void setTitle(String v) { Title = v; }
    public String getMetaDescription() { return MetaDescription; }
    public void setMetaDescription(String v) { MetaDescription = v; }
    public int getWorkFlowStatusId() { return WorkFlowStatusId; }
    public void setWorkFlowStatusId(int v) { WorkFlowStatusId = v; }
    public boolean getExcludeFromSitemap() { return ExcludeFromSitemap; }
    public void setExcludeFromSitemap(boolean v) { ExcludeFromSitemap = v; }
    public String getOpenGraphTitle() { return OpenGraphTitle; }
    public void setOpenGraphTitle(String v) { OpenGraphTitle = v; }
    public String getOpenGraphDescription() { return OpenGraphDescription; }
    public void setOpenGraphDescription(String v) { OpenGraphDescription = v; }
    public Integer getOpenGraphImageId() { return OpenGraphImageId; }
    public void setOpenGraphImageId(Integer v) { OpenGraphImageId = v; }
    public ImageAsset getOpenGraphImageAsset() { return OpenGraphImageAsset; }
    public void setOpenGraphImageAsset(ImageAsset v) { OpenGraphImageAsset = v; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime v) { CreateDate = v; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int v) { CreatorId = v; }
    public User getCreator() { return Creator; }
    public void setCreator(User v) { Creator = v; }
    public Collection<PagePublishStatusQuery> getPagePublishStatusQueries() { return PagePublishStatusQueries; }
    public void setPagePublishStatusQueries(Collection<PagePublishStatusQuery> v) { PagePublishStatusQueries = v; }
    public Collection<PageVersionBlock> getPageVersionBlocks() { return PageVersionBlocks; }
    public void setPageVersionBlocks(Collection<PageVersionBlock> v) { PageVersionBlocks = v; }
}
```
FILE: PageVersionBlock.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@Table(name="PageVersionBlock", schema="{{schema}}")
public class PageVersionBlock {
    @Id @GeneratedValue(strategy=GenerationType.IDENTITY)
    @Column(name="PageVersionBlockId") private int PageVersionBlockId;
    @Column(name="PageVersionId", nullable=false) private int PageVersionId;
    @ManyToOne(fetch=FetchType.LAZY, optional=false)
    @JoinColumn(name="PageVersionId", insertable=false, updatable=false)
    private PageVersion PageVersion;
    @Column(name="PageTemplateRegionId", nullable=false) private int PageTemplateRegionId;
    @ManyToOne(fetch=FetchType.LAZY, optional=false)
    @JoinColumn(name="PageTemplateRegionId", insertable=false, updatable=false)
    private PageTemplateRegion PageTemplateRegion;
    @Column(name="PageBlockTypeId", nullable=false) private int PageBlockTypeId;
    @ManyToOne(fetch=FetchType.LAZY, optional=false)
    @JoinColumn(name="PageBlockTypeId", insertable=false, updatable=false)
    private PageBlockType PageBlockType;
    @Column(name="SerializedData", nullable=false, columnDefinition="nvarchar(max)") private String SerializedData;
    @Column(name="Ordering", nullable=false) private int Ordering;
    @Column(name="PageBlockTypeTemplateId") private Integer PageBlockTypeTemplateId;
    @ManyToOne(fetch=FetchType.LAZY)
    @JoinColumn(name="PageBlockTypeTemplateId", insertable=false, updatable=false)
    private PageBlockTypeTemplate PageBlockTypeTemplate;
    @Column(name="CreateDate", nullable=false) private LocalDateTime CreateDate;
    @Column(name="CreatorId", nullable=false) private int CreatorId;
    @ManyToOne(fetch=FetchType.LAZY, optional=false)
    @JoinColumn(name="CreatorId", insertable=false, updatable=false)
    private User Creator;
    @Column(name="UpdateDate", nullable=false) private LocalDateTime UpdateDate;

    public int getPageVersionBlockId() { return PageVersionBlockId; }
    public void setPageVersionBlockId(int v) { PageVersionBlockId = v; }
    public int getPageVersionId() { return PageVersionId; }
    public void setPageVersionId(int v) { PageVersionId = v; }
    public PageVersion getPageVersion() { return PageVersion; }
    public void setPageVersion(PageVersion v) { PageVersion = v; }
    public int getPageTemplateRegionId() { return PageTemplateRegionId; }
    public void setPageTemplateRegionId(int v) { PageTemplateRegionId = v; }
    public PageTemplateRegion getPageTemplateRegion() { return PageTemplateRegion; }
    public void setPageTemplateRegion(PageTemplateRegion v) { PageTemplateRegion = v; }
    public int getPageBlockTypeId() { return PageBlockTypeId; }
    public void setPageBlockTypeId(int v) { PageBlockTypeId = v; }
    public PageBlockType getPageBlockType() { return PageBlockType; }
    public void setPageBlockType(PageBlockType v) { PageBlockType = v; }
    public String getSerializedData() { return SerializedData; }
    public void setSerializedData(String v) { SerializedData = v; }
    public int getOrdering() { return Ordering; }
    public void setOrdering(int v) { Ordering = v; }
    public Integer getPageBlockTypeTemplateId() { return PageBlockTypeTemplateId; }
    public void setPageBlockTypeTemplateId(Integer v) { PageBlockTypeTemplateId = v; }
    public PageBlockTypeTemplate getPageBlockTypeTemplate() { return PageBlockTypeTemplate; }
    public void setPageBlockTypeTemplate(PageBlockTypeTemplate v) { PageBlockTypeTemplate = v; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime v) { CreateDate = v; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int v) { CreatorId = v; }
    public User getCreator() { return Creator; }
    public void setCreator(User v) { Creator = v; }
    public LocalDateTime getUpdateDate() { return UpdateDate; }
    public void setUpdateDate(LocalDateTime v) { UpdateDate = v; }
    public int GetVersionBlockId() { return PageVersionBlockId; }
}
```
FILE: PagePublishStatusQuery.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.io.Serializable;
import java.util.Objects;

@Entity
@Table(name="PagePublishStatusQuery", schema="{{schema}}")
@IdClass(PagePublishStatusQuery.Key.class)
public class PagePublishStatusQuery {
    public static class Key implements Serializable {
        public int PageId;
        public short PublishStatusQueryId;
        public boolean equals(Object o) {
            return o instanceof Key k && PageId == k.PageId && PublishStatusQueryId == k.PublishStatusQueryId;
        }
        public int hashCode() { return Objects.hash(PageId, PublishStatusQueryId); }
    }

    @Id @Column(name="PageId") private int PageId;
    @Id @Column(name="PublishStatusQueryId") private short PublishStatusQueryId;
    @Column(name="PageVersionId", nullable=false) private int PageVersionId;
    @ManyToOne(fetch=FetchType.LAZY, optional=false)
    @JoinColumn(name="PageId", insertable=false, updatable=false)
    private Page Page;
    @ManyToOne(fetch=FetchType.LAZY, optional=false)
    @JoinColumn(name="PageVersionId", insertable=false, updatable=false)
    private PageVersion PageVersion;

    public int getPageId() { return PageId; }
    public void setPageId(int v) { PageId = v; }
    public short getPublishStatusQueryId() { return PublishStatusQueryId; }
    public void setPublishStatusQueryId(short v) { PublishStatusQueryId = v; }
    public int getPageVersionId() { return PageVersionId; }
    public void setPageVersionId(int v) { PageVersionId = v; }
    public Page getPage() { return Page; }
    public void setPage(Page v) { Page = v; }
    public PageVersion getPageVersion() { return PageVersion; }
    public void setPageVersion(PageVersion v) { PageVersion = v; }
}
```
FILE: AuthenticateUserCredentialsQueryHandler.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AuthenticateUserCredentialsQueryHandler {
    public static TypedQuery<User> GetUserAsync(EntityManager em, String userAreaCode, String uniqueUsername) {
        String jpql = """
            SELECT u FROM User u
            WHERE u.UserAreaCode = :userAreaCode
              AND u.IsSystemAccount = FALSE
              AND u.DeletedDate IS NULL AND u.DeactivatedDate IS NULL
              AND u.UniqueUsername = :uniqueUsername
            """;
        return em.createQuery(jpql, User.class)
                .setParameter("userAreaCode", userAreaCode)
                .setParameter("uniqueUsername", uniqueUsername)
                .setMaxResults(1);
    }
}
```
FILE: GetUserAsync.jpql | JpqlQuery
```jpql
SELECT u FROM User u
WHERE u.UserAreaCode = :userAreaCode
  AND u.IsSystemAccount = FALSE
  AND u.DeletedDate IS NULL AND u.DeactivatedDate IS NULL
  AND u.UniqueUsername = :uniqueUsername
```
FILE: GetAllActiveLocalesQueryHandler.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllActiveLocalesQueryHandler {
    public static TypedQuery<Locale> GetAllLocales(EntityManager em) {
        String jpql = """
            SELECT l FROM Locale l
            WHERE l.IsActive = TRUE
            ORDER BY l.LocaleName
            """;
        return em.createQuery(jpql, Locale.class);
    }
}
```
FILE: GetAllLocales.jpql | JpqlQuery
```jpql
SELECT l FROM Locale l
WHERE l.IsActive = TRUE
ORDER BY l.LocaleName
```
FILE: GetAllPageBlockTypeSummariesQueryHandler.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllPageBlockTypeSummariesQueryHandler {
    public static TypedQuery<PageBlockType> Query(EntityManager em) {
        String jpql = """
            SELECT DISTINCT t FROM PageBlockType t
            LEFT JOIN FETCH t.PageBlockTemplates
            WHERE t.IsArchived = FALSE
            ORDER BY t.Name
            """;
        return em.createQuery(jpql, PageBlockType.class);
    }
}
```
FILE: GetAllPageBlockTypeSummariesQueryHandler.Query.jpql | JpqlQuery
```jpql
SELECT DISTINCT t FROM PageBlockType t
LEFT JOIN FETCH t.PageBlockTemplates
WHERE t.IsArchived = FALSE
ORDER BY t.Name
```
FILE: GetAllPageDirectoryRoutesQueryHandler.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllPageDirectoryRoutesQueryHandler {
    public static TypedQuery<PageDirectory> ExecuteAsync(EntityManager em) {
        String jpql = """
            SELECT DISTINCT d FROM PageDirectory d
            LEFT JOIN FETCH d.AccessRules
            LEFT JOIN FETCH d.PageDirectoryLocales
            """;
        return em.createQuery(jpql, PageDirectory.class);
    }
}
```
FILE: GetAllPageDirectoryRoutesQueryHandler.ExecuteAsync.jpql | JpqlQuery
```jpql
SELECT DISTINCT d FROM PageDirectory d
LEFT JOIN FETCH d.AccessRules
LEFT JOIN FETCH d.PageDirectoryLocales
```
FILE: GetAllPageGroupMicroSummariesQueryHandler.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetAllPageGroupMicroSummariesQueryHandler {
    public static Query ExecuteAsync(EntityManager em) {
        String jpql = """
            SELECT g.GroupName AS Name, g.PageGroupId, g.ParentGroupId
            FROM PageGroup g ORDER BY g.GroupName
            """;
        return em.createQuery(jpql);
    }
}
```
FILE: GetAllPageGroupMicroSummariesQueryHandler.ExecuteAsync.jpql | JpqlQuery
```jpql
SELECT g.GroupName AS Name, g.PageGroupId, g.ParentGroupId
FROM PageGroup g ORDER BY g.GroupName
```
FILE: GetAllPageGroupSummariesQueryHandler.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetAllPageGroupSummariesQueryHandler {
    public static Query ExecuteAsync(EntityManager em) {
        String jpql = """
            SELECT g, c, SIZE(g.PageGroupItems) AS NumPages
            FROM PageGroup g JOIN g.Creator c
            ORDER BY g.GroupName
            """;
        return em.createQuery(jpql);
    }
}
```
FILE: GetAllPageGroupSummariesQueryHandler.ExecuteAsync.jpql | JpqlQuery
```jpql
SELECT g, c, SIZE(g.PageGroupItems) AS NumPages
FROM PageGroup g JOIN g.Creator c
ORDER BY g.GroupName
```
FILE: GetAllPageTemplateMicroSummariesQueryHandler.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllPageTemplateMicroSummariesQueryHandler {
    public static TypedQuery<PageTemplate> ExecuteAsync(EntityManager em) {
        String jpql = """
            SELECT p FROM PageTemplate p
            WHERE p.IsArchived = FALSE
            ORDER BY p.FileName
            """;
        return em.createQuery(jpql, PageTemplate.class);
    }
}
```
FILE: GetAllPageTemplateMicroSummariesQueryHandler.ExecuteAsync.jpql | JpqlQuery
```jpql
SELECT p FROM PageTemplate p
WHERE p.IsArchived = FALSE
ORDER BY p.FileName
```
FILE: GetPageAccessRuleSetDetailsByPageIdQueryHandler.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageAccessRuleSetDetailsByPageIdQueryHandler {
    public static TypedQuery<Page> ExecuteAsync(EntityManager em, int PageId) {
        String jpql = """
            SELECT DISTINCT p FROM Page p
            LEFT JOIN FETCH p.AccessRules
            WHERE p.PageId = :PageId
            """;
        return em.createQuery(jpql, Page.class).setParameter("PageId", PageId);
    }
}
```
FILE: GetPageAccessRuleSetDetailsByPageIdQueryHandler.ExecuteAsync.jpql | JpqlQuery
```jpql
SELECT DISTINCT p FROM Page p
LEFT JOIN FETCH p.AccessRules
WHERE p.PageId = :PageId
```
FILE: GetPageAccessRuleSetDetailsByPageIdQueryHandlerMapInheritedRules.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageAccessRuleSetDetailsByPageIdQueryHandlerMapInheritedRules {
    public static TypedQuery<PageDirectoryClosure> MapInheritedRules(EntityManager em, int PageDirectoryId) {
        String jpql = """
            SELECT DISTINCT d FROM PageDirectoryClosure d
            JOIN FETCH d.AncestorPageDirectory a
            JOIN FETCH a.AccessRules
            LEFT JOIN FETCH a.PageDirectoryPath
            WHERE d.DescendantPageDirectoryId = :PageDirectoryId
            ORDER BY d.Distance DESC
            """;
        return em.createQuery(jpql, PageDirectoryClosure.class)
                .setParameter("PageDirectoryId", PageDirectoryId);
    }
}
```
FILE: GetPageAccessRuleSetDetailsByPageIdQueryHandler.MapInheritedRules.jpql | JpqlQuery
```jpql
SELECT DISTINCT d FROM PageDirectoryClosure d
JOIN FETCH d.AncestorPageDirectory a
JOIN FETCH a.AccessRules
LEFT JOIN FETCH a.PageDirectoryPath
WHERE d.DescendantPageDirectoryId = :PageDirectoryId
ORDER BY d.Distance DESC
```
FILE: GetPageDetailsByIdQueryHandler.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageDetailsByIdQueryHandler {
    public static TypedQuery<PageVersion> GetPageVersionByIdAsync(EntityManager em, int id) {
        String jpql = """
            SELECT v FROM PageVersion v
            JOIN FETCH v.Creator
            JOIN FETCH v.PageTemplate t
            JOIN FETCH v.Page p
            JOIN FETCH p.Creator
            LEFT JOIN FETCH v.OpenGraphImageAsset i
            LEFT JOIN FETCH i.Creator
            WHERE t.IsArchived = FALSE AND v.PageId = :id
            ORDER BY CASE WHEN v.WorkFlowStatusId = :draft THEN 1 ELSE 0 END DESC,
                     CASE WHEN v.WorkFlowStatusId = :published THEN 1 ELSE 0 END DESC,
                     v.CreateDate DESC
            """;
        return em.createQuery(jpql, PageVersion.class)
                .setParameter("id", id)
                .setParameter("draft", 1)
                .setParameter("published", 2)
                .setHint("eclipselink.batch", "v.Page.PageTags")
                .setHint("eclipselink.batch.type", "IN")
                .setMaxResults(1);
    }
}
```
FILE: GetPageVersionByIdAsync.jpql | JpqlQuery
```jpql
SELECT v FROM PageVersion v
JOIN FETCH v.Creator
JOIN FETCH v.PageTemplate t
JOIN FETCH v.Page p
JOIN FETCH p.Creator
LEFT JOIN FETCH v.OpenGraphImageAsset i
LEFT JOIN FETCH i.Creator
WHERE t.IsArchived = FALSE AND v.PageId = :id
ORDER BY CASE WHEN v.WorkFlowStatusId = :draft THEN 1 ELSE 0 END DESC,
         CASE WHEN v.WorkFlowStatusId = :published THEN 1 ELSE 0 END DESC,
         v.CreateDate DESC
```
FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler {
    public static TypedQuery<PageDirectory> ExecuteAsync(EntityManager em, int PageDirectoryId) {
        String jpql = """
            SELECT DISTINCT d FROM PageDirectory d
            LEFT JOIN FETCH d.AccessRules
            WHERE d.PageDirectoryId = :PageDirectoryId
            """;
        return em.createQuery(jpql, PageDirectory.class).setParameter("PageDirectoryId", PageDirectoryId);
    }
}
```
FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler.ExecuteAsync.jpql | JpqlQuery
```jpql
SELECT DISTINCT d FROM PageDirectory d
LEFT JOIN FETCH d.AccessRules
WHERE d.PageDirectoryId = :PageDirectoryId
```
FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandlerMapInheritedRules.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandlerMapInheritedRules {
    public static TypedQuery<PageDirectoryClosure> MapInheritedRules(EntityManager em, int PageDirectoryId) {
        String jpql = """
            SELECT DISTINCT d FROM PageDirectoryClosure d
            JOIN FETCH d.AncestorPageDirectory a
            JOIN FETCH a.AccessRules
            LEFT JOIN FETCH a.PageDirectoryPath
            WHERE d.DescendantPageDirectoryId = :PageDirectoryId
              AND d.AncestorPageDirectoryId <> d.DescendantPageDirectoryId
            ORDER BY d.Distance DESC
            """;
        return em.createQuery(jpql, PageDirectoryClosure.class)
                .setParameter("PageDirectoryId", PageDirectoryId);
    }
}
```
FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler.MapInheritedRules.jpql | JpqlQuery
```jpql
SELECT DISTINCT d FROM PageDirectoryClosure d
JOIN FETCH d.AncestorPageDirectory a
JOIN FETCH a.AccessRules
LEFT JOIN FETCH a.PageDirectoryPath
WHERE d.DescendantPageDirectoryId = :PageDirectoryId
  AND d.AncestorPageDirectoryId <> d.DescendantPageDirectoryId
ORDER BY d.Distance DESC
```
FILE: GetPageDirectoryEntityMicroSummariesByIdRangeQueryHandler.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;
import java.util.Collection;
import java.util.Collections;

public class GetPageDirectoryEntityMicroSummariesByIdRangeQueryHandler {
    public static Query ExecuteAsync(EntityManager em, Collection<Integer> PageDirectoryIds,
                                     String Name, String EntityDefinitionCode) {
        String jpql = """
            SELECT d.PageDirectoryId AS RootEntityId, COALESCE(d.Name, d.UrlPath) AS RootEntityTitle,
                   :Name AS EntityDefinitionName, :EntityDefinitionCode AS EntityDefinitionCode
            FROM PageDirectory d WHERE d.PageDirectoryId IN :PageDirectoryIds
            """;
        return em.createQuery(jpql)
                .setParameter("PageDirectoryIds", PageDirectoryIds.isEmpty()
                        ? Collections.singletonList((Integer) null) : PageDirectoryIds)
                .setParameter("Name", Name)
                .setParameter("EntityDefinitionCode", EntityDefinitionCode);
    }
}
```
FILE: GetPageDirectoryEntityMicroSummariesByIdRangeQueryHandler.ExecuteAsync.jpql | JpqlQuery
```jpql
SELECT d.PageDirectoryId AS RootEntityId, COALESCE(d.Name, d.UrlPath) AS RootEntityTitle,
       :Name AS EntityDefinitionName, :EntityDefinitionCode AS EntityDefinitionCode
FROM PageDirectory d WHERE d.PageDirectoryId IN :PageDirectoryIds
```
FILE: GetPageDirectoryTreeQueryHandler.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageDirectoryTreeQueryHandler {
    public static Query ExecuteAsync(EntityManager em) {
        String jpql = """
            SELECT c, d, SIZE(d.Pages) AS NumPages
            FROM PageDirectory d JOIN d.Creator c
            """;
        return em.createQuery(jpql);
    }
}
```
FILE: GetPageDirectoryTreeQueryHandler.ExecuteAsync.jpql | JpqlQuery
```jpql
SELECT c, d, SIZE(d.Pages) AS NumPages
FROM PageDirectory d JOIN d.Creator c
```
FILE: GetPageRegionDetailsByPageVersionIdQueryHandler.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageRegionDetailsByPageVersionIdQueryHandler {
    public static TypedQuery<PageVersionBlock> GetPageVersionBlocksAsync(EntityManager em, int PageVersionId) {
        String jpql = """
            SELECT b FROM PageVersionBlock b
            WHERE b.PageBlockType.IsArchived = FALSE AND b.PageVersionId = :PageVersionId
            """;
        return em.createQuery(jpql, PageVersionBlock.class).setParameter("PageVersionId", PageVersionId);
    }
}
```
FILE: GetPageVersionBlocksAsync.jpql | JpqlQuery
```jpql
SELECT b FROM PageVersionBlock b
WHERE b.PageBlockType.IsArchived = FALSE AND b.PageVersionId = :PageVersionId
```
FILE: GetRegionsAsync.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetRegionsAsync {
    public static Query GetRegionsAsync(EntityManager em, int PageVersionId) {
        String jpql = """
            SELECT r.PageTemplateRegionId, r.Name
            FROM PageVersion v JOIN v.PageTemplate t JOIN t.PageTemplateRegions r
            WHERE v.PageVersionId = :PageVersionId AND t.IsArchived = FALSE
              AND r.IsCustomEntityRegion = FALSE
            ORDER BY r.UpdateDate
            """;
        return em.createQuery(jpql).setParameter("PageVersionId", PageVersionId);
    }
}
```
FILE: GetRegionsAsync.jpql | JpqlQuery
```jpql
SELECT r.PageTemplateRegionId, r.Name
FROM PageVersion v JOIN v.PageTemplate t JOIN t.PageTemplateRegions r
WHERE v.PageVersionId = :PageVersionId AND t.IsArchived = FALSE
  AND r.IsCustomEntityRegion = FALSE
ORDER BY r.UpdateDate
```
FILE: GetPageRenderDetailsByIdQueryHandler.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageRenderDetailsByIdQueryHandler {
    public static TypedQuery<PageVersion> QueryPageAsync(EntityManager em, int PageId, int pageVersionId) {
        String jpql = """
            SELECT DISTINCT v FROM PageVersion v
            JOIN FETCH v.Page
            LEFT JOIN FETCH v.OpenGraphImageAsset
            JOIN FETCH v.PageTemplate t
            LEFT JOIN FETCH t.PageTemplateRegions
            WHERE t.IsArchived = FALSE AND v.PageId = :PageId AND v.PageVersionId = :pageVersionId
            """;
        return em.createQuery(jpql, PageVersion.class)
                .setParameter("PageId", PageId)
                .setParameter("pageVersionId", pageVersionId);
    }
}
```
FILE: GetPageRenderDetailsByIdQueryHandler.QueryPageAsync.jpql | JpqlQuery
```jpql
SELECT DISTINCT v FROM PageVersion v
JOIN FETCH v.Page
LEFT JOIN FETCH v.OpenGraphImageAsset
JOIN FETCH v.PageTemplate t
LEFT JOIN FETCH t.PageTemplateRegions
WHERE t.IsArchived = FALSE AND v.PageId = :PageId AND v.PageVersionId = :pageVersionId
```
FILE: GetPageRenderDetailsByIdQueryHandlerGetPageBlocksAsync.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageRenderDetailsByIdQueryHandlerGetPageBlocksAsync {
    public static TypedQuery<PageVersionBlock> GetPageBlocksAsync(EntityManager em, int PageVersionId) {
        String jpql = """
            SELECT b FROM PageVersionBlock b
            WHERE b.PageBlockType.IsArchived = FALSE AND b.PageVersionId = :PageVersionId
            """;
        return em.createQuery(jpql, PageVersionBlock.class).setParameter("PageVersionId", PageVersionId);
    }
}
```
FILE: GetPageRenderDetailsByIdQueryHandler.GetPageBlocksAsync.jpql | JpqlQuery
```jpql
SELECT b FROM PageVersionBlock b
WHERE b.PageBlockType.IsArchived = FALSE AND b.PageVersionId = :PageVersionId
```
FILE: GetPageRenderDetailsByIdRangeQueryHandler.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
import java.util.Collection;
import java.util.Collections;

public class GetPageRenderDetailsByIdRangeQueryHandler {
    public static TypedQuery<PageVersionBlock> GetPageBlocksAsync(EntityManager em, Collection<Integer> versionIds) {
        String jpql = """
            SELECT b FROM PageVersionBlock b
            WHERE b.PageBlockType.IsArchived = FALSE AND b.PageVersionId IN :versionIds
            """;
        return em.createQuery(jpql, PageVersionBlock.class)
                .setParameter("versionIds", versionIds.isEmpty()
                        ? Collections.singletonList((Integer) null) : versionIds);
    }
}
```
FILE: GetPageRenderDetailsByIdRangeQueryHandler.GetPageBlocksAsync.jpql | JpqlQuery
```jpql
SELECT b FROM PageVersionBlock b
WHERE b.PageBlockType.IsArchived = FALSE AND b.PageVersionId IN :versionIds
```
FILE: GetPageRenderSummaryByIdQueryHandler.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageRenderSummaryByIdQueryHandler {
    public static TypedQuery<PageVersion> QueryPageAsync(EntityManager em, int PageId, int pageVersionId) {
        String jpql = """
            SELECT v FROM PageVersion v LEFT JOIN FETCH v.OpenGraphImageAsset
            WHERE v.PageTemplate.IsArchived = FALSE
              AND v.PageId = :PageId AND v.PageVersionId = :pageVersionId
            """;
        return em.createQuery(jpql, PageVersion.class)
                .setParameter("PageId", PageId)
                .setParameter("pageVersionId", pageVersionId)
                .setMaxResults(1);
    }
}
```
FILE: GetPageRenderSummaryByIdQueryHandler.QueryPageAsync.jpql | JpqlQuery
```jpql
SELECT v FROM PageVersion v LEFT JOIN FETCH v.OpenGraphImageAsset
WHERE v.PageTemplate.IsArchived = FALSE
  AND v.PageId = :PageId AND v.PageVersionId = :pageVersionId
```
FILE: GetPageRouteLookupQueryHandler.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageRouteLookupQueryHandler {
    public static TypedQuery<Page> GetPagesAsync(EntityManager em) {
        String jpql = "SELECT DISTINCT p FROM Page p LEFT JOIN FETCH p.AccessRules";
        return em.createQuery(jpql, Page.class);
    }
}
```
FILE: GetPagesAsync.jpql | JpqlQuery
```jpql
SELECT DISTINCT p FROM Page p LEFT JOIN FETCH p.AccessRules
```
FILE: GetPageVersionsAsync.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageVersionsAsync {
    public static Query GetPageVersionsAsync(EntityManager em) {
        String jpql = """
            SELECT v.PageId, v.PageVersionId, v.Title, v.WorkFlowStatusId,
                   v.CreateDate, v.ExcludeFromSitemap, v.PageTemplateId
            FROM PageVersion v WHERE v.PageTemplate.IsArchived = FALSE
            """;
        return em.createQuery(jpql);
    }
}
```
FILE: GetPageVersionsAsync.jpql | JpqlQuery
```jpql
SELECT v.PageId, v.PageVersionId, v.Title, v.WorkFlowStatusId,
       v.CreateDate, v.ExcludeFromSitemap, v.PageTemplateId
FROM PageVersion v WHERE v.PageTemplate.IsArchived = FALSE
```
FILE: GetPageTemplatesAsync.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageTemplatesAsync {
    public static Query GetPageTemplatesAsync(EntityManager em) {
        String jpql = """
            SELECT t.PageTemplateId,
                   CASE WHEN COUNT(pr.PageTemplateRegionId) > 0 THEN TRUE ELSE FALSE END AS HasPageRegions,
                   CASE WHEN COUNT(cr.PageTemplateRegionId) > 0 THEN TRUE ELSE FALSE END AS HasCustomEntityRegions
            FROM PageTemplate t
            LEFT JOIN t.PageTemplateRegions pr ON pr.IsCustomEntityRegion = FALSE
            LEFT JOIN t.PageTemplateRegions cr ON cr.IsCustomEntityRegion = TRUE
            WHERE t.IsArchived = FALSE
            GROUP BY t.PageTemplateId
            """;
        return em.createQuery(jpql);
    }
}
```
FILE: GetPageTemplatesAsync.jpql | JpqlQuery
```jpql
SELECT t.PageTemplateId,
       CASE WHEN COUNT(pr.PageTemplateRegionId) > 0 THEN TRUE ELSE FALSE END AS HasPageRegions,
       CASE WHEN COUNT(cr.PageTemplateRegionId) > 0 THEN TRUE ELSE FALSE END AS HasCustomEntityRegions
FROM PageTemplate t
LEFT JOIN t.PageTemplateRegions pr ON pr.IsCustomEntityRegion = FALSE
LEFT JOIN t.PageTemplateRegions cr ON cr.IsCustomEntityRegion = TRUE
WHERE t.IsArchived = FALSE
GROUP BY t.PageTemplateId
```
FILE: GetAccessRulesAsync.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAccessRulesAsync {
    public static TypedQuery<PageAccessRule> GetAccessRulesAsync(EntityManager em) {
        String jpql = "SELECT r FROM PageAccessRule r ORDER BY r.UserAreaCode, r.RoleId";
        return em.createQuery(jpql, PageAccessRule.class);
    }
}
```
FILE: GetAccessRulesAsync.jpql | JpqlQuery
```jpql
SELECT r FROM PageAccessRule r ORDER BY r.UserAreaCode, r.RoleId
```
FILE: GetPageSummariesByIdRangeQueryHandler.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
import java.util.Collection;
import java.util.Collections;

public class GetPageSummariesByIdRangeQueryHandler {
    public static TypedQuery<Page> QueryPages(EntityManager em, Collection<Integer> PageIds) {
        short publishStatusQueryId = 2;
        String jpql = """
            SELECT p FROM Page p JOIN FETCH p.Creator
            JOIN p.PagePublishStatusQueries q
            WHERE q.PublishStatusQueryId = :publishStatusQueryId
              AND q.PageVersion.PageTemplate.IsArchived = FALSE
              AND p.PageId IN :PageIds
            """;
        return em.createQuery(jpql, Page.class)
                .setParameter("publishStatusQueryId", publishStatusQueryId)
                .setParameter("PageIds", PageIds.isEmpty()
                        ? Collections.singletonList((Integer) null) : PageIds);
    }
}
```
FILE: QueryPages.jpql | JpqlQuery
```jpql
SELECT p FROM Page p JOIN FETCH p.Creator
JOIN p.PagePublishStatusQueries q
WHERE q.PublishStatusQueryId = :publishStatusQueryId
  AND q.PageVersion.PageTemplate.IsArchived = FALSE
  AND p.PageId IN :PageIds
```
FILE: GetPageTemplateDetailsByIdQueryHandler.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageTemplateDetailsByIdQueryHandler {
    public static TypedQuery<PageTemplate> ExecuteAsync(EntityManager em, int PageTemplateId) {
        String jpql = """
            SELECT DISTINCT t FROM PageTemplate t LEFT JOIN FETCH t.PageTemplateRegions
            WHERE t.PageTemplateId = :PageTemplateId
            """;
        return em.createQuery(jpql, PageTemplate.class).setParameter("PageTemplateId", PageTemplateId);
    }
}
```
FILE: GetPageTemplateDetailsByIdQueryHandler.ExecuteAsync.jpql | JpqlQuery
```jpql
SELECT DISTINCT t FROM PageTemplate t LEFT JOIN FETCH t.PageTemplateRegions
WHERE t.PageTemplateId = :PageTemplateId
```
FILE: GetPageVersionBlockEntityMicroSummariesByIdRangeQueryHandler.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;
import java.util.Collection;
import java.util.Collections;

public class GetPageVersionBlockEntityMicroSummariesByIdRangeQueryHandler {
    public static Query ExecuteAsync(EntityManager em, Collection<Integer> PageVersionBlockIds,
                                     String EntityDefinitionCode, String Name) {
        String jpql = """
            SELECT b.PageVersionBlockId AS ChildEntityId, v.PageId AS RootEntityId,
                   v.Title AS RootEntityTitle, :EntityDefinitionCode AS EntityDefinitionCode,
                   :Name AS EntityDefinitionName,
                   CASE WHEN COUNT(q.PageId) = 0 THEN TRUE ELSE FALSE END AS IsPreviousVersion
            FROM PageVersionBlock b JOIN b.PageVersion v
            LEFT JOIN v.PagePublishStatusQueries q
            WHERE b.PageBlockType.IsArchived = FALSE AND b.PageVersionBlockId IN :PageVersionBlockIds
            GROUP BY b.PageVersionBlockId, v.PageId, v.Title
            """;
        return em.createQuery(jpql)
                .setParameter("PageVersionBlockIds", PageVersionBlockIds.isEmpty()
                        ? Collections.singletonList((Integer) null) : PageVersionBlockIds)
                .setParameter("EntityDefinitionCode", EntityDefinitionCode)
                .setParameter("Name", Name);
    }
}
```
FILE: GetPageVersionBlockEntityMicroSummariesByIdRangeQueryHandler.ExecuteAsync.jpql | JpqlQuery
```jpql
SELECT b.PageVersionBlockId AS ChildEntityId, v.PageId AS RootEntityId,
       v.Title AS RootEntityTitle, :EntityDefinitionCode AS EntityDefinitionCode,
       :Name AS EntityDefinitionName,
       CASE WHEN COUNT(q.PageId) = 0 THEN TRUE ELSE FALSE END AS IsPreviousVersion
FROM PageVersionBlock b JOIN b.PageVersion v
LEFT JOIN v.PagePublishStatusQueries q
WHERE b.PageBlockType.IsArchived = FALSE AND b.PageVersionBlockId IN :PageVersionBlockIds
GROUP BY b.PageVersionBlockId, v.PageId, v.Title
```
FILE: GetPageVersionBlockRenderDetailsByIdQueryHandler.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageVersionBlockRenderDetailsByIdQueryHandler {
    public static Query QueryBlock(EntityManager em, int pageVersionBlockId) {
        String jpql = """
            SELECT b, t.FileName AS BlockTypeFileName
            FROM PageVersionBlock b JOIN b.PageBlockType t
            WHERE t.IsArchived = FALSE AND b.PageVersionBlockId = :pageVersionBlockId
            """;
        return em.createQuery(jpql).setParameter("pageVersionBlockId", pageVersionBlockId);
    }
}
```
FILE: QueryBlock.jpql | JpqlQuery
```jpql
SELECT b, t.FileName AS BlockTypeFileName
FROM PageVersionBlock b JOIN b.PageBlockType t
WHERE t.IsArchived = FALSE AND b.PageVersionBlockId = :pageVersionBlockId
```
FILE: GetOrderedBlockIds.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetOrderedBlockIds {
    public static Query GetOrderedBlockIds(EntityManager em, PageVersionBlock pageVersionBlock) {
        String jpql = """
            SELECT b.PageVersionBlockId FROM PageVersionBlock b
            WHERE b.PageBlockType.IsArchived = FALSE
              AND b.PageVersionId = :PageVersionId AND b.PageTemplateRegionId = :PageTemplateRegionId
            ORDER BY b.Ordering
            """;
        return em.createQuery(jpql)
                .setParameter("PageVersionId", pageVersionBlock.getPageVersionId())
                .setParameter("PageTemplateRegionId", pageVersionBlock.getPageTemplateRegionId());
    }
}
```
FILE: GetOrderedBlockIds.jpql | JpqlQuery
```jpql
SELECT b.PageVersionBlockId FROM PageVersionBlock b
WHERE b.PageBlockType.IsArchived = FALSE
  AND b.PageVersionId = :PageVersionId AND b.PageTemplateRegionId = :PageTemplateRegionId
ORDER BY b.Ordering
```
FILE: GetPageVersionEntityMicroSummariesByIdRangeQueryHandler.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;
import java.util.Collection;
import java.util.Collections;

public class GetPageVersionEntityMicroSummariesByIdRangeQueryHandler {
    public static Query ExecuteAsync(EntityManager em, Collection<Integer> PageVersionIds,
                                     String EntityDefinitionCode, String Name) {
        String jpql = """
            SELECT v.PageVersionId AS ChildEntityId, v.PageId AS RootEntityId,
                   v.Title AS RootEntityTitle, :EntityDefinitionCode AS EntityDefinitionCode,
                   :Name AS EntityDefinitionName,
                   CASE WHEN COUNT(q.PageId) = 0 THEN TRUE ELSE FALSE END AS IsPreviousVersion
            FROM PageVersion v LEFT JOIN v.PagePublishStatusQueries q
            WHERE v.PageVersionId IN :PageVersionIds
            GROUP BY v.PageVersionId, v.PageId, v.Title
            """;
        return em.createQuery(jpql)
                .setParameter("PageVersionIds", PageVersionIds.isEmpty()
                        ? Collections.singletonList((Integer) null) : PageVersionIds)
                .setParameter("EntityDefinitionCode", EntityDefinitionCode)
                .setParameter("Name", Name);
    }
}
```
FILE: GetPageVersionEntityMicroSummariesByIdRangeQueryHandler.ExecuteAsync.jpql | JpqlQuery
```jpql
SELECT v.PageVersionId AS ChildEntityId, v.PageId AS RootEntityId,
       v.Title AS RootEntityTitle, :EntityDefinitionCode AS EntityDefinitionCode,
       :Name AS EntityDefinitionName,
       CASE WHEN COUNT(q.PageId) = 0 THEN TRUE ELSE FALSE END AS IsPreviousVersion
FROM PageVersion v LEFT JOIN v.PagePublishStatusQueries q
WHERE v.PageVersionId IN :PageVersionIds
GROUP BY v.PageVersionId, v.PageId, v.Title
```
FILE: GetPageVersionSummariesByPageIdQueryHandler.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageVersionSummariesByPageIdQueryHandler {
    public static TypedQuery<PageVersion> Query(EntityManager em, int id) {
        String jpql = """
            SELECT v FROM PageVersion v
            JOIN FETCH v.Creator
            JOIN FETCH v.PageTemplate t
            LEFT JOIN FETCH v.OpenGraphImageAsset
            WHERE t.IsArchived = FALSE AND v.PageId = :id
            ORDER BY CASE WHEN v.WorkFlowStatusId = :draft THEN 1 ELSE 0 END DESC, v.CreateDate DESC
            """;
        return em.createQuery(jpql, PageVersion.class)
                .setParameter("id", id)
                .setParameter("draft", 1);
    }
}
```
FILE: GetPageVersionSummariesByPageIdQueryHandler.Query.jpql | JpqlQuery
```jpql
SELECT v FROM PageVersion v
JOIN FETCH v.Creator
JOIN FETCH v.PageTemplate t
LEFT JOIN FETCH v.OpenGraphImageAsset
WHERE t.IsArchived = FALSE AND v.PageId = :id
ORDER BY CASE WHEN v.WorkFlowStatusId = :draft THEN 1 ELSE 0 END DESC, v.CreateDate DESC
```
FILE: GetRoleDetailsByRoleCodeQueryHandler.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetRoleDetailsByRoleCodeQueryHandler {
    public static Query GetRoleCodesAsync(EntityManager em) {
        String jpql = "SELECT r.RoleCode, r.RoleId FROM Role r WHERE r.RoleCode IS NOT NULL";
        return em.createQuery(jpql);
    }
}
```
FILE: GetRoleCodesAsync.jpql | JpqlQuery
```jpql
SELECT r.RoleCode, r.RoleId FROM Role r WHERE r.RoleCode IS NOT NULL
```
FILE: GetUpdateCurrentUserCommandByIdQueryHandler.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetUpdateCurrentUserCommandByIdQueryHandler {
    public static Query ExecuteAsync(EntityManager em, Integer userId) {
        String jpql = """
            SELECT u.Email, u.FirstName, u.LastName FROM User u
            WHERE u.IsSystemAccount = FALSE AND u.DeletedDate IS NULL
              AND u.DeactivatedDate IS NULL AND u.UserId = :userId
            """;
        return em.createQuery(jpql).setParameter("userId", userId);
    }
}
```
FILE: GetUpdateCurrentUserCommandByIdQueryHandler.ExecuteAsync.jpql | JpqlQuery
```jpql
SELECT u.Email, u.FirstName, u.LastName FROM User u
WHERE u.IsSystemAccount = FALSE AND u.DeletedDate IS NULL
  AND u.DeactivatedDate IS NULL AND u.UserId = :userId
```
FILE: GetUpdatePageAccessRuleSetCommandByIdQueryHandler.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUpdatePageAccessRuleSetCommandByIdQueryHandler {
    public static TypedQuery<Page> ExecuteAsync(EntityManager em, int Id) {
        String jpql = "SELECT DISTINCT p FROM Page p LEFT JOIN FETCH p.AccessRules WHERE p.PageId = :Id";
        return em.createQuery(jpql, Page.class).setParameter("Id", Id);
    }
}
```
FILE: GetUpdatePageAccessRuleSetCommandByIdQueryHandler.ExecuteAsync.jpql | JpqlQuery
```jpql
SELECT DISTINCT p FROM Page p LEFT JOIN FETCH p.AccessRules WHERE p.PageId = :Id
```
FILE: GetUpdatePageCommandByIdQueryHandler.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUpdatePageCommandByIdQueryHandler {
    public static TypedQuery<Page> ExecuteAsync(EntityManager em, int Id) {
        String jpql = """
            SELECT DISTINCT p FROM Page p
            LEFT JOIN FETCH p.PageTags pt LEFT JOIN FETCH pt.Tag
            WHERE p.PageId = :Id
            """;
        return em.createQuery(jpql, Page.class).setParameter("Id", Id);
    }
}
```
FILE: GetUpdatePageCommandByIdQueryHandler.ExecuteAsync.jpql | JpqlQuery
```jpql
SELECT DISTINCT p FROM Page p
LEFT JOIN FETCH p.PageTags pt LEFT JOIN FETCH pt.Tag
WHERE p.PageId = :Id
```
FILE: GetUpdatePageDirectoryAccessRuleSetCommandByIdQueryHandler.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUpdatePageDirectoryAccessRuleSetCommandByIdQueryHandler {
    public static TypedQuery<PageDirectory> ExecuteAsync(EntityManager em, int Id) {
        String jpql = """
            SELECT DISTINCT d FROM PageDirectory d
            LEFT JOIN FETCH d.AccessRules WHERE d.PageDirectoryId = :Id
            """;
        return em.createQuery(jpql, PageDirectory.class).setParameter("Id", Id);
    }
}
```
FILE: GetUpdatePageDirectoryAccessRuleSetCommandByIdQueryHandler.ExecuteAsync.jpql | JpqlQuery
```jpql
SELECT DISTINCT d FROM PageDirectory d
LEFT JOIN FETCH d.AccessRules WHERE d.PageDirectoryId = :Id
```
FILE: GetUpdatePageDirectoryCommandByIdQueryHandler.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUpdatePageDirectoryCommandByIdQueryHandler {
    public static TypedQuery<PageDirectory> ExecuteAsync(EntityManager em, int Id) {
        String jpql = "SELECT d FROM PageDirectory d WHERE d.PageDirectoryId = :Id";
        return em.createQuery(jpql, PageDirectory.class).setParameter("Id", Id);
    }
}
```
FILE: GetUpdatePageDirectoryCommandByIdQueryHandler.ExecuteAsync.jpql | JpqlQuery
```jpql
SELECT d FROM PageDirectory d WHERE d.PageDirectoryId = :Id
```
FILE: GetUpdatePageDraftVersionCommandByIdQueryHandler.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetUpdatePageDraftVersionCommandByIdQueryHandler {
    public static Query ExecuteAsync(EntityManager em, int Id) {
        int draft = 1;
        String jpql = """
            SELECT v.MetaDescription, v.OpenGraphDescription, v.OpenGraphImageId,
                   v.OpenGraphTitle, v.PageId,
                   CASE WHEN v.ExcludeFromSitemap = FALSE THEN TRUE ELSE FALSE END AS ShowInSiteMap,
                   v.Title
            FROM PageVersion v
            WHERE v.PageTemplate.IsArchived = FALSE AND v.PageId = :Id AND v.WorkFlowStatusId = :draft
            """;
        return em.createQuery(jpql).setParameter("Id", Id).setParameter("draft", draft);
    }
}
```
FILE: GetUpdatePageDraftVersionCommandByIdQueryHandler.ExecuteAsync.jpql | JpqlQuery
```jpql
SELECT v.MetaDescription, v.OpenGraphDescription, v.OpenGraphImageId,
       v.OpenGraphTitle, v.PageId,
       CASE WHEN v.ExcludeFromSitemap = FALSE THEN TRUE ELSE FALSE END AS ShowInSiteMap,
       v.Title
FROM PageVersion v
WHERE v.PageTemplate.IsArchived = FALSE AND v.PageId = :Id AND v.WorkFlowStatusId = :draft
```
FILE: GetUpdatePageVersionBlockCommandByIdQueryHandler.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetUpdatePageVersionBlockCommandByIdQueryHandler {
    public static Query ExecuteAsync(EntityManager em, int Id) {
        String jpql = """
            SELECT b, t.FileName AS BlockTypeFileName
            FROM PageVersionBlock b JOIN b.PageBlockType t
            WHERE b.PageVersionBlockId = :Id
            """;
        return em.createQuery(jpql).setParameter("Id", Id);
    }
}
```
FILE: GetUpdatePageVersionBlockCommandByIdQueryHandler.ExecuteAsync.jpql | JpqlQuery
```jpql
SELECT b, t.FileName AS BlockTypeFileName
FROM PageVersionBlock b JOIN b.PageBlockType t
WHERE b.PageVersionBlockId = :Id
```
FILE: GetUpdateUserCommandByIdQueryHandler.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUpdateUserCommandByIdQueryHandler {
    public static TypedQuery<User> ExecuteAsync(EntityManager em, int Id) {
        String jpql = """
            SELECT u FROM User u
            WHERE u.DeletedDate IS NULL AND u.IsSystemAccount = FALSE AND u.UserId = :Id
            """;
        return em.createQuery(jpql, User.class).setParameter("Id", Id);
    }
}
```
FILE: GetUpdateUserCommandByIdQueryHandler.ExecuteAsync.jpql | JpqlQuery
```jpql
SELECT u FROM User u
WHERE u.DeletedDate IS NULL AND u.IsSystemAccount = FALSE AND u.UserId = :Id
```
FILE: GetUserDetailsByIdQueryHandler.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserDetailsByIdQueryHandler {
    public static TypedQuery<User> ExecuteAsync(EntityManager em, int UserId) {
        String jpql = """
            SELECT u FROM User u LEFT JOIN FETCH u.Creator JOIN FETCH u.Role
            WHERE u.UserId = :UserId
            """;
        return em.createQuery(jpql, User.class).setParameter("UserId", UserId);
    }
}
```
FILE: GetUserDetailsByIdQueryHandler.ExecuteAsync.jpql | JpqlQuery
```jpql
SELECT u FROM User u LEFT JOIN FETCH u.Creator JOIN FETCH u.Role
WHERE u.UserId = :UserId
```
FILE: GetUserMicroSummaryByEmailQueryHandler.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserMicroSummaryByEmailQueryHandler {
    public static TypedQuery<User> ExecuteAsync(EntityManager em, String UserAreaCode, String email) {
        String jpql = "SELECT u FROM User u WHERE u.UserAreaCode = :UserAreaCode AND u.Email = :email";
        return em.createQuery(jpql, User.class)
                .setParameter("UserAreaCode", UserAreaCode)
                .setParameter("email", email);
    }
}
```
FILE: GetUserMicroSummaryByEmailQueryHandler.ExecuteAsync.jpql | JpqlQuery
```jpql
SELECT u FROM User u WHERE u.UserAreaCode = :UserAreaCode AND u.Email = :email
```
FILE: GetUserMicroSummaryByIdQueryHandler.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserMicroSummaryByIdQueryHandler {
    public static TypedQuery<User> Query(EntityManager em, int UserId) {
        String jpql = "SELECT u FROM User u WHERE u.UserId = :UserId";
        return em.createQuery(jpql, User.class).setParameter("UserId", UserId);
    }
}
```
FILE: GetUserMicroSummaryByIdQueryHandler.Query.jpql | JpqlQuery
```jpql
SELECT u FROM User u WHERE u.UserId = :UserId
```
FILE: GetUserMicroSummaryByUsernameQueryHandler.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserMicroSummaryByUsernameQueryHandler {
    public static TypedQuery<User> ExecuteAsync(EntityManager em, String UserAreaCode, String uniqueUsername) {
        String jpql = """
            SELECT u FROM User u
            WHERE u.UserAreaCode = :UserAreaCode AND u.UniqueUsername = :uniqueUsername
            """;
        return em.createQuery(jpql, User.class)
                .setParameter("UserAreaCode", UserAreaCode)
                .setParameter("uniqueUsername", uniqueUsername);
    }
}
```
FILE: GetUserMicroSummaryByUsernameQueryHandler.ExecuteAsync.jpql | JpqlQuery
```jpql
SELECT u FROM User u
WHERE u.UserAreaCode = :UserAreaCode AND u.UniqueUsername = :uniqueUsername
```
FILE: GetUserSummaryByIdQueryHandler.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserSummaryByIdQueryHandler {
    public static TypedQuery<User> ExecuteAsync(EntityManager em, int UserId) {
        String jpql = """
            SELECT u FROM User u JOIN FETCH u.Role LEFT JOIN FETCH u.Creator
            WHERE u.UserId = :UserId
            """;
        return em.createQuery(jpql, User.class).setParameter("UserId", UserId);
    }
}
```
FILE: GetUserSummaryByIdQueryHandler.ExecuteAsync.jpql | JpqlQuery
```jpql
SELECT u FROM User u JOIN FETCH u.Role LEFT JOIN FETCH u.Creator
WHERE u.UserId = :UserId
```
FILE: ValidateUserAccountVerificationByEmailQueryHandler.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class ValidateUserAccountVerificationByEmailQueryHandler {
    public static Query RunAdditionalValidationAsync(EntityManager em, int userId) {
        String jpql = "SELECT u.Email FROM User u WHERE u.UserId = :userId";
        return em.createQuery(jpql).setParameter("userId", userId);
    }
}
```
FILE: RunAdditionalValidationAsync.jpql | JpqlQuery
```jpql
SELECT u.Email FROM User u WHERE u.UserId = :userId
```
REPORT:
```json
{
  "model": "GPT-6, Codex agent. Exact build version unavailable.",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface supplied Codex instructions, tool and skill descriptions, workspace and project location, sandbox settings, prior command approvals, date, time zone and shell metadata. I ignored these as translation inputs."
  ],
  "assumptions": [
    "The supplied SQL Server DDL determines physical names, keys, nullability and column widths. The entity and mapping files determine the Java property names. I treated the differently named handler references as references to the corresponding supplied entities and properties.",
    "The 29 table mappings incorporate the source mapping classes and DbContext registration. The caller supplies the persistence unit and EntityManager. SettingMap and RewriteRuleMap have no supplied definitions or tables.",
    "I used LocalDateTime for datetime2(7) with the stated UTC environment. Nullable database values use reference types. Scalar foreign keys own their columns and navigation joins are read-only. The EmailDomain association follows the source mapping even though the DDL omits its foreign key.",
    "I interpreted a false system-account flag as SQL bit 0. A NULL IsSystemAccount fails the sign-in and update predicates. The source declares a non-nullable Boolean while the table permits NULL. The source gives no conversion rule for those rows.",
    "I assumed WorkFlowStatus.Draft = 1, WorkFlowStatus.Published = 2 and PublishStatusQuery.Latest = 2. The enum definitions are absent. These values affect version ordering, draft selection and page summaries. I assumed ANO and SUP for the missing anonymous and super-admin role codes and used COF for the admin area.",
    "Each method constructs the database query at its LINQ execution point. The caller supplies normalized email, unique username, resolved IDs and entity-definition values where the source obtains them from other services. Multi-column projections return Object[] in source initializer order. Definition Name and EntityDefinitionCode are explicit parameters because their repositories and values are absent.",
    "I preserved handler names for primary Java files and qualified repeated method filenames by handler. Additional database operations have separate classes. The caller consumes zero or one result for SingleOrDefault and applies the external paging helper to the ordered Query(int id). The paging helper, its defaults and any separate count implementation were absent.",
    "I reconstructed GetRegionsAsync from its commented expression because dbRegions is undefined. I interpreted FilterActive as an unarchived template. The non-specific render branches reference undefined queryResult or dbResults or contain only comments. Their FilterByStatus logic, enum values and execution-date behavior are unavailable. Those branches have no equivalent executable query here. The specific-version branches and all three block retrievals are included. I omitted the commented-out template page count.",
    "For GetPageVersionByIdAsync I used EclipseLink IN batch fetching for PageTags so the one-row limit applies to versions. Tag is a to-one relationship that EclipseLink can load eagerly with weaving disabled. Accessing the batched collection can require an open EntityManager. Other collection fetches use DISTINCT and retain roots with empty optional collections. The inherited-rule queries use an inner fetch of rules to enforce Any and a left fetch of the path because the DDL permits a directory without a path.",
    "The query factories cover database reads. Application caches, permission checks, credential verification, token validation, command dispatch, DTO mapping and in-memory grouping depend on services outside the supplied persistence API. The caller handles these operations. The source specifies no tie-breaker for equal ordering keys.",
    "I used no tools, automatic searches, files or external sources. Following the requested restrictions, I did not compile the Java, validate JPQL with EclipseLink or compare results on SQL Server. Exact row equivalence remains unverified."
  ]
}
```