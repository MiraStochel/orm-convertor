FILE: EmailDomain.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.*;

@Entity
@Table(name = "EmailDomain", schema = "{{schema}}")
public class EmailDomain {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "EmailDomainId")
    private Integer EmailDomainId;

    @Column(name = "Name", nullable = false, length = 255)
    private String Name;

    @Column(name = "NameHash", nullable = false, length = 32)
    private byte[] NameHash;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @OneToMany(mappedBy = "EmailDomain")
    private List<User> Users = new ArrayList<>();

    public Integer getEmailDomainId() { return EmailDomainId; }
    public void setEmailDomainId(Integer value) { EmailDomainId = value; }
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
FILE: User.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@Table(name = "[User]", schema = "{{schema}}")
public class User {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "UserId")
    private Integer UserId;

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
    private Boolean RequirePasswordChange;

    @Column(name = "RoleId", nullable = false)
    private Integer RoleId;

    @Column(name = "UserAreaCode", nullable = false, length = 3)
    private String UserAreaCode;

    @Column(name = "IsSystemAccount")
    private Boolean IsSystemAccount;

    @Column(name = "AccountVerifiedDate")
    private LocalDateTime AccountVerifiedDate;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId")
    private Integer CreatorId;

    @ManyToOne
    @JoinColumn(name = "EmailDomainId", insertable = false, updatable = false)
    private EmailDomain EmailDomain;

    @ManyToOne
    @JoinColumn(name = "RoleId", insertable = false, updatable = false)
    private Role Role;

    @ManyToOne
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;

    @ManyToOne
    @JoinColumn(name = "UserAreaCode", insertable = false, updatable = false)
    private UserArea UserArea;

    public Integer getUserId() { return UserId; }
    public void setUserId(Integer value) { UserId = value; }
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
    public Boolean getRequirePasswordChange() { return RequirePasswordChange; }
    public void setRequirePasswordChange(Boolean value) { RequirePasswordChange = value; }
    public Integer getRoleId() { return RoleId; }
    public void setRoleId(Integer value) { RoleId = value; }
    public String getUserAreaCode() { return UserAreaCode; }
    public void setUserAreaCode(String value) { UserAreaCode = value; }
    public Boolean getIsSystemAccount() { return IsSystemAccount; }
    public void setIsSystemAccount(Boolean value) { IsSystemAccount = value; }
    public LocalDateTime getAccountVerifiedDate() { return AccountVerifiedDate; }
    public void setAccountVerifiedDate(LocalDateTime value) { AccountVerifiedDate = value; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { CreateDate = value; }
    public Integer getCreatorId() { return CreatorId; }
    public void setCreatorId(Integer value) { CreatorId = value; }
    public EmailDomain getEmailDomain() { return EmailDomain; }
    public void setEmailDomain(EmailDomain value) { EmailDomain = value; }
    public Role getRole() { return Role; }
    public void setRole(Role value) { Role = value; }
    public User getCreator() { return Creator; }
    public void setCreator(User value) { Creator = value; }
    public UserArea getUserArea() { return UserArea; }
    public void setUserArea(UserArea value) { UserArea = value; }
}
```
FILE: UserArea.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.util.*;

@Entity
@Table(name = "UserArea", schema = "{{schema}}")
public class UserArea {

    @Id
    @Column(name = "UserAreaCode", nullable = false, length = 3)
    private String UserAreaCode;

    @Column(name = "Name", nullable = false, length = 20)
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
FILE: Role.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.util.*;

@Entity
@Table(name = "Role", schema = "{{schema}}")
public class Role {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "RoleId")
    private Integer RoleId;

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
    private List<RolePermission> RolePermissions = new ArrayList<>();

    @OneToMany(mappedBy = "Role")
    private List<PageAccessRule> PageAccessRules = new ArrayList<>();

    @OneToMany(mappedBy = "Role")
    private List<PageDirectoryAccessRule> PageDirectoryAccessRules = new ArrayList<>();

    public Integer getRoleId() { return RoleId; }
    public void setRoleId(Integer value) { RoleId = value; }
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
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.util.*;

@Entity
@Table(name = "Permission", schema = "{{schema}}")
public class Permission {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PermissionId")
    private Integer PermissionId;

    @Column(name = "EntityDefinitionCode", length = 6)
    private String EntityDefinitionCode;

    @Column(name = "PermissionCode", nullable = false, length = 6)
    private String PermissionCode;

    @OneToMany(mappedBy = "Permission")
    private List<RolePermission> RolePermissions = new ArrayList<>();

    public Integer getPermissionId() { return PermissionId; }
    public void setPermissionId(Integer value) { PermissionId = value; }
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
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.io.Serializable;
import java.util.Objects;

@Entity
@Table(name = "RolePermission", schema = "{{schema}}")
@IdClass(RolePermission.RolePermissionId.class)
public class RolePermission {

    @Id
    @Column(name = "RoleId", nullable = false)
    private Integer RoleId;

    @Id
    @Column(name = "PermissionId", nullable = false)
    private Integer PermissionId;

    @ManyToOne
    @JoinColumn(name = "RoleId", insertable = false, updatable = false)
    private Role Role;

    @ManyToOne
    @JoinColumn(name = "PermissionId", insertable = false, updatable = false)
    private Permission Permission;

    public Integer getRoleId() { return RoleId; }
    public void setRoleId(Integer value) { RoleId = value; }
    public Integer getPermissionId() { return PermissionId; }
    public void setPermissionId(Integer value) { PermissionId = value; }
    public Role getRole() { return Role; }
    public void setRole(Role value) { Role = value; }
    public Permission getPermission() { return Permission; }
    public void setPermission(Permission value) { Permission = value; }

    public static class RolePermissionId implements Serializable {
        public Integer RoleId;
        public Integer PermissionId;

        public RolePermissionId() {
        }

        public RolePermissionId(Integer RoleId, Integer PermissionId) {
            this.RoleId = RoleId;
            this.PermissionId = PermissionId;
        }

        public Integer getRoleId() { return RoleId; }
        public void setRoleId(Integer value) { RoleId = value; }
        public Integer getPermissionId() { return PermissionId; }
        public void setPermissionId(Integer value) { PermissionId = value; }

        @Override
        public boolean equals(Object o) {
            if (this == o) return true;
            if (!(o instanceof RolePermissionId)) return false;
            RolePermissionId other = (RolePermissionId) o;
            return Objects.equals(RoleId, other.RoleId) && Objects.equals(PermissionId, other.PermissionId);
        }

        @Override
        public int hashCode() {
            return Objects.hash(RoleId, PermissionId);
        }
    }
}
```
FILE: Locale.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.util.*;

@Entity
@Table(name = "Locale", schema = "{{schema}}")
public class Locale {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "LocaleId")
    private Integer LocaleId;

    @Column(name = "ParentLocaleId")
    private Integer ParentLocaleId;

    @Column(name = "IETFLanguageTag", nullable = false, length = 16)
    private String IETFLanguageTag;

    @Column(name = "LocaleName", nullable = false, length = 64)
    private String LocaleName;

    @Column(name = "IsActive", nullable = false)
    private Boolean IsActive;

    @ManyToOne
    @JoinColumn(name = "ParentLocaleId", insertable = false, updatable = false)
    private Locale ParentLocale;

    @OneToMany(mappedBy = "ParentLocale")
    private List<Locale> ChildLocales = new ArrayList<>();

    public Integer getLocaleId() { return LocaleId; }
    public void setLocaleId(Integer value) { LocaleId = value; }
    public Integer getParentLocaleId() { return ParentLocaleId; }
    public void setParentLocaleId(Integer value) { ParentLocaleId = value; }
    public String getIETFLanguageTag() { return IETFLanguageTag; }
    public void setIETFLanguageTag(String value) { IETFLanguageTag = value; }
    public String getLocaleName() { return LocaleName; }
    public void setLocaleName(String value) { LocaleName = value; }
    public Boolean getIsActive() { return IsActive; }
    public void setIsActive(Boolean value) { IsActive = value; }
    public Locale getParentLocale() { return ParentLocale; }
    public void setParentLocale(Locale value) { ParentLocale = value; }
    public List<Locale> getChildLocales() { return ChildLocales; }
    public void setChildLocales(List<Locale> value) { ChildLocales = value; }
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

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "TagId")
    private Integer TagId;

    @Column(name = "TagText", nullable = false, length = 32)
    private String TagText;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    public Integer getTagId() { return TagId; }
    public void setTagId(Integer value) { TagId = value; }
    public String getTagText() { return TagText; }
    public void setTagText(String value) { TagText = value; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { CreateDate = value; }
}
```
FILE: ImageAsset.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.*;

@Entity
@Table(name = "ImageAsset", schema = "{{schema}}")
public class ImageAsset {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "ImageAssetId")
    private Integer ImageAssetId;

    @Column(name = "FileName", nullable = false, length = 130)
    private String FileName;

    @Column(name = "WidthInPixels", nullable = false)
    private Integer WidthInPixels;

    @Column(name = "HeightInPixels", nullable = false)
    private Integer HeightInPixels;

    @Column(name = "FileExtension", nullable = false, length = 30)
    private String FileExtension;

    @Column(name = "FileSizeInBytes", nullable = false)
    private Long FileSizeInBytes;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId", nullable = false)
    private Integer CreatorId;

    @Column(name = "UpdateDate", nullable = false)
    private LocalDateTime UpdateDate;

    @Column(name = "ImageCropAnchorLocationId")
    private Integer DefaultAnchorLocation;

    @Column(name = "UpdaterId", nullable = false)
    private Integer UpdaterId;

    @Column(name = "Title", nullable = false, length = 130)
    private String Title;

    @Column(name = "FileUpdateDate", nullable = false)
    private LocalDateTime FileUpdateDate;

    @Column(name = "FileNameOnDisk", nullable = false, length = 50)
    private String FileNameOnDisk;

    @Column(name = "VerificationToken", nullable = false, length = 6)
    private String VerificationToken;

    @ManyToOne
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;

    @ManyToOne
    @JoinColumn(name = "UpdaterId", insertable = false, updatable = false)
    private User Updater;

    @OneToMany(mappedBy = "ImageAsset")
    private List<ImageAssetGroupItem> ImageAssetGroupItems = new ArrayList<>();

    @OneToMany(mappedBy = "ImageAsset")
    private List<ImageAssetTag> ImageAssetTags = new ArrayList<>();

    public Integer getImageAssetId() { return ImageAssetId; }
    public void setImageAssetId(Integer value) { ImageAssetId = value; }
    public String getFileName() { return FileName; }
    public void setFileName(String value) { FileName = value; }
    public Integer getWidthInPixels() { return WidthInPixels; }
    public void setWidthInPixels(Integer value) { WidthInPixels = value; }
    public Integer getHeightInPixels() { return HeightInPixels; }
    public void setHeightInPixels(Integer value) { HeightInPixels = value; }
    public String getFileExtension() { return FileExtension; }
    public void setFileExtension(String value) { FileExtension = value; }
    public Long getFileSizeInBytes() { return FileSizeInBytes; }
    public void setFileSizeInBytes(Long value) { FileSizeInBytes = value; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { CreateDate = value; }
    public Integer getCreatorId() { return CreatorId; }
    public void setCreatorId(Integer value) { CreatorId = value; }
    public LocalDateTime getUpdateDate() { return UpdateDate; }
    public void setUpdateDate(LocalDateTime value) { UpdateDate = value; }
    public Integer getDefaultAnchorLocation() { return DefaultAnchorLocation; }
    public void setDefaultAnchorLocation(Integer value) { DefaultAnchorLocation = value; }
    public Integer getUpdaterId() { return UpdaterId; }
    public void setUpdaterId(Integer value) { UpdaterId = value; }
    public String getTitle() { return Title; }
    public void setTitle(String value) { Title = value; }
    public LocalDateTime getFileUpdateDate() { return FileUpdateDate; }
    public void setFileUpdateDate(LocalDateTime value) { FileUpdateDate = value; }
    public String getFileNameOnDisk() { return FileNameOnDisk; }
    public void setFileNameOnDisk(String value) { FileNameOnDisk = value; }
    public String getVerificationToken() { return VerificationToken; }
    public void setVerificationToken(String value) { VerificationToken = value; }
    public User getCreator() { return Creator; }
    public void setCreator(User value) { Creator = value; }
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
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.*;

@Entity
@Table(name = "ImageAssetGroup", schema = "{{schema}}")
public class ImageAssetGroup {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "ImageAssetGroupId")
    private Integer ImageAssetGroupId;

    @Column(name = "GroupName", nullable = false, length = 64)
    private String GroupName;

    @Column(name = "ParentImageAssetGroupId")
    private Integer ParentImageAssetGroupId;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId", nullable = false)
    private Integer CreatorId;

    @ManyToOne
    @JoinColumn(name = "ParentImageAssetGroupId", insertable = false, updatable = false)
    private ImageAssetGroup ParentImageAssetGroup;

    @ManyToOne
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;

    @OneToMany(mappedBy = "ParentImageAssetGroup")
    private List<ImageAssetGroup> ChildImageAssetGroups = new ArrayList<>();

    @OneToMany(mappedBy = "ImageAssetGroup")
    private List<ImageAssetGroupItem> ImageAssetGroupItems = new ArrayList<>();

    public Integer getImageAssetGroupId() { return ImageAssetGroupId; }
    public void setImageAssetGroupId(Integer value) { ImageAssetGroupId = value; }
    public String getGroupName() { return GroupName; }
    public void setGroupName(String value) { GroupName = value; }
    public Integer getParentImageAssetGroupId() { return ParentImageAssetGroupId; }
    public void setParentImageAssetGroupId(Integer value) { ParentImageAssetGroupId = value; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { CreateDate = value; }
    public Integer getCreatorId() { return CreatorId; }
    public void setCreatorId(Integer value) { CreatorId = value; }
    public ImageAssetGroup getParentImageAssetGroup() { return ParentImageAssetGroup; }
    public void setParentImageAssetGroup(ImageAssetGroup value) { ParentImageAssetGroup = value; }
    public User getCreator() { return Creator; }
    public void setCreator(User value) { Creator = value; }
    public List<ImageAssetGroup> getChildImageAssetGroups() { return ChildImageAssetGroups; }
    public void setChildImageAssetGroups(List<ImageAssetGroup> value) { ChildImageAssetGroups = value; }
    public List<ImageAssetGroupItem> getImageAssetGroupItems() { return ImageAssetGroupItems; }
    public void setImageAssetGroupItems(List<ImageAssetGroupItem> value) { ImageAssetGroupItems = value; }
}
```
FILE: ImageAssetGroupItem.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.io.Serializable;
import java.time.LocalDateTime;
import java.util.Objects;

@Entity
@Table(name = "ImageAssetGroupItem", schema = "{{schema}}")
@IdClass(ImageAssetGroupItem.ImageAssetGroupItemId.class)
public class ImageAssetGroupItem {

    @Id
    @Column(name = "ImageAssetId", nullable = false)
    private Integer ImageAssetId;

    @Id
    @Column(name = "ImageAssetGroupId", nullable = false)
    private Integer ImageAssetGroupId;

    @Column(name = "Ordering", nullable = false)
    private Integer Ordering;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId", nullable = false)
    private Integer CreatorId;

    @ManyToOne
    @JoinColumn(name = "ImageAssetId", insertable = false, updatable = false)
    private ImageAsset ImageAsset;

    @ManyToOne
    @JoinColumn(name = "ImageAssetGroupId", insertable = false, updatable = false)
    private ImageAssetGroup ImageAssetGroup;

    @ManyToOne
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;

    public Integer getImageAssetId() { return ImageAssetId; }
    public void setImageAssetId(Integer value) { ImageAssetId = value; }
    public Integer getImageAssetGroupId() { return ImageAssetGroupId; }
    public void setImageAssetGroupId(Integer value) { ImageAssetGroupId = value; }
    public Integer getOrdering() { return Ordering; }
    public void setOrdering(Integer value) { Ordering = value; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { CreateDate = value; }
    public Integer getCreatorId() { return CreatorId; }
    public void setCreatorId(Integer value) { CreatorId = value; }
    public ImageAsset getImageAsset() { return ImageAsset; }
    public void setImageAsset(ImageAsset value) { ImageAsset = value; }
    public ImageAssetGroup getImageAssetGroup() { return ImageAssetGroup; }
    public void setImageAssetGroup(ImageAssetGroup value) { ImageAssetGroup = value; }
    public User getCreator() { return Creator; }
    public void setCreator(User value) { Creator = value; }

    public static class ImageAssetGroupItemId implements Serializable {
        public Integer ImageAssetId;
        public Integer ImageAssetGroupId;

        public ImageAssetGroupItemId() {
        }

        public ImageAssetGroupItemId(Integer ImageAssetId, Integer ImageAssetGroupId) {
            this.ImageAssetId = ImageAssetId;
            this.ImageAssetGroupId = ImageAssetGroupId;
        }

        public Integer getImageAssetId() { return ImageAssetId; }
        public void setImageAssetId(Integer value) { ImageAssetId = value; }
        public Integer getImageAssetGroupId() { return ImageAssetGroupId; }
        public void setImageAssetGroupId(Integer value) { ImageAssetGroupId = value; }

        @Override
        public boolean equals(Object o) {
            if (this == o) return true;
            if (!(o instanceof ImageAssetGroupItemId)) return false;
            ImageAssetGroupItemId other = (ImageAssetGroupItemId) o;
            return Objects.equals(ImageAssetId, other.ImageAssetId) && Objects.equals(ImageAssetGroupId, other.ImageAssetGroupId);
        }

        @Override
        public int hashCode() {
            return Objects.hash(ImageAssetId, ImageAssetGroupId);
        }
    }
}
```
FILE: ImageAssetTag.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.io.Serializable;
import java.time.LocalDateTime;
import java.util.Objects;

@Entity
@Table(name = "ImageAssetTag", schema = "{{schema}}")
@IdClass(ImageAssetTag.ImageAssetTagId.class)
public class ImageAssetTag {

    @Id
    @Column(name = "ImageAssetId", nullable = false)
    private Integer ImageAssetId;

    @Id
    @Column(name = "TagId", nullable = false)
    private Integer TagId;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId", nullable = false)
    private Integer CreatorId;

    @ManyToOne
    @JoinColumn(name = "ImageAssetId", insertable = false, updatable = false)
    private ImageAsset ImageAsset;

    @ManyToOne
    @JoinColumn(name = "TagId", insertable = false, updatable = false)
    private Tag Tag;

    @ManyToOne
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;

    public Integer getImageAssetId() { return ImageAssetId; }
    public void setImageAssetId(Integer value) { ImageAssetId = value; }
    public Integer getTagId() { return TagId; }
    public void setTagId(Integer value) { TagId = value; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { CreateDate = value; }
    public Integer getCreatorId() { return CreatorId; }
    public void setCreatorId(Integer value) { CreatorId = value; }
    public ImageAsset getImageAsset() { return ImageAsset; }
    public void setImageAsset(ImageAsset value) { ImageAsset = value; }
    public Tag getTag() { return Tag; }
    public void setTag(Tag value) { Tag = value; }
    public User getCreator() { return Creator; }
    public void setCreator(User value) { Creator = value; }

    public static class ImageAssetTagId implements Serializable {
        public Integer ImageAssetId;
        public Integer TagId;

        public ImageAssetTagId() {
        }

        public ImageAssetTagId(Integer ImageAssetId, Integer TagId) {
            this.ImageAssetId = ImageAssetId;
            this.TagId = TagId;
        }

        public Integer getImageAssetId() { return ImageAssetId; }
        public void setImageAssetId(Integer value) { ImageAssetId = value; }
        public Integer getTagId() { return TagId; }
        public void setTagId(Integer value) { TagId = value; }

        @Override
        public boolean equals(Object o) {
            if (this == o) return true;
            if (!(o instanceof ImageAssetTagId)) return false;
            ImageAssetTagId other = (ImageAssetTagId) o;
            return Objects.equals(ImageAssetId, other.ImageAssetId) && Objects.equals(TagId, other.TagId);
        }

        @Override
        public int hashCode() {
            return Objects.hash(ImageAssetId, TagId);
        }
    }
}
```
FILE: PageDirectory.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.*;

@Entity
@Table(name = "PageDirectory", schema = "{{schema}}")
public class PageDirectory {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageDirectoryId")
    private Integer PageDirectoryId;

    @Column(name = "ParentPageDirectoryId")
    private Integer ParentPageDirectoryId;

    @Column(name = "Name", length = 200)
    private String Name;

    @Column(name = "UrlPath", nullable = false, length = 200)
    private String UrlPath;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId", nullable = false)
    private Integer CreatorId;

    @Column(name = "AccessRuleViolationActionId")
    private Integer AccessRuleViolationActionId;

    @Column(name = "UserAreaCodeForSignInRedirect", length = 3)
    private String UserAreaCodeForSignInRedirect;

    @ManyToOne
    @JoinColumn(name = "ParentPageDirectoryId", insertable = false, updatable = false)
    private PageDirectory ParentPageDirectory;

    @ManyToOne
    @JoinColumn(name = "UserAreaCodeForSignInRedirect", insertable = false, updatable = false)
    private UserArea UserAreaForSignInRedirect;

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

    public Integer getPageDirectoryId() { return PageDirectoryId; }
    public void setPageDirectoryId(Integer value) { PageDirectoryId = value; }
    public Integer getParentPageDirectoryId() { return ParentPageDirectoryId; }
    public void setParentPageDirectoryId(Integer value) { ParentPageDirectoryId = value; }
    public String getName() { return Name; }
    public void setName(String value) { Name = value; }
    public String getUrlPath() { return UrlPath; }
    public void setUrlPath(String value) { UrlPath = value; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { CreateDate = value; }
    public Integer getCreatorId() { return CreatorId; }
    public void setCreatorId(Integer value) { CreatorId = value; }
    public Integer getAccessRuleViolationActionId() { return AccessRuleViolationActionId; }
    public void setAccessRuleViolationActionId(Integer value) { AccessRuleViolationActionId = value; }
    public String getUserAreaCodeForSignInRedirect() { return UserAreaCodeForSignInRedirect; }
    public void setUserAreaCodeForSignInRedirect(String value) { UserAreaCodeForSignInRedirect = value; }
    public PageDirectory getParentPageDirectory() { return ParentPageDirectory; }
    public void setParentPageDirectory(PageDirectory value) { ParentPageDirectory = value; }
    public UserArea getUserAreaForSignInRedirect() { return UserAreaForSignInRedirect; }
    public void setUserAreaForSignInRedirect(UserArea value) { UserAreaForSignInRedirect = value; }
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
FILE: PageDirectoryAccessRule.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@Table(name = "PageDirectoryAccessRule", schema = "{{schema}}")
public class PageDirectoryAccessRule {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageDirectoryAccessRuleId")
    private Integer PageDirectoryAccessRuleId;

    @Column(name = "PageDirectoryId", nullable = false)
    private Integer PageDirectoryId;

    @Column(name = "UserAreaCode", nullable = false, length = 3)
    private String UserAreaCode;

    @Column(name = "RoleId")
    private Integer RoleId;

    @Column(name = "CreatorId", nullable = false)
    private Integer CreatorId;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @ManyToOne
    @JoinColumn(name = "PageDirectoryId", insertable = false, updatable = false)
    private PageDirectory PageDirectory;

    @ManyToOne
    @JoinColumn(name = "UserAreaCode", insertable = false, updatable = false)
    private UserArea UserArea;

    @ManyToOne
    @JoinColumn(name = "RoleId", insertable = false, updatable = false)
    private Role Role;

    @ManyToOne
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;

    public Integer getPageDirectoryAccessRuleId() { return PageDirectoryAccessRuleId; }
    public void setPageDirectoryAccessRuleId(Integer value) { PageDirectoryAccessRuleId = value; }
    public Integer getPageDirectoryId() { return PageDirectoryId; }
    public void setPageDirectoryId(Integer value) { PageDirectoryId = value; }
    public String getUserAreaCode() { return UserAreaCode; }
    public void setUserAreaCode(String value) { UserAreaCode = value; }
    public Integer getRoleId() { return RoleId; }
    public void setRoleId(Integer value) { RoleId = value; }
    public Integer getCreatorId() { return CreatorId; }
    public void setCreatorId(Integer value) { CreatorId = value; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { CreateDate = value; }
    public PageDirectory getPageDirectory() { return PageDirectory; }
    public void setPageDirectory(PageDirectory value) { PageDirectory = value; }
    public UserArea getUserArea() { return UserArea; }
    public void setUserArea(UserArea value) { UserArea = value; }
    public Role getRole() { return Role; }
    public void setRole(Role value) { Role = value; }
    public User getCreator() { return Creator; }
    public void setCreator(User value) { Creator = value; }
}
```
FILE: PageDirectoryClosure.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.io.Serializable;
import java.util.Objects;

@Entity
@Table(name = "PageDirectoryClosure", schema = "{{schema}}")
@IdClass(PageDirectoryClosure.PageDirectoryClosureId.class)
public class PageDirectoryClosure {

    @Id
    @Column(name = "AncestorPageDirectoryId", nullable = false)
    private Integer AncestorPageDirectoryId;

    @Id
    @Column(name = "DescendantPageDirectoryId", nullable = false)
    private Integer DescendantPageDirectoryId;

    @Column(name = "Distance", nullable = false)
    private Integer Distance;

    @ManyToOne
    @JoinColumn(name = "AncestorPageDirectoryId", insertable = false, updatable = false)
    private PageDirectory AncestorPageDirectory;

    @ManyToOne
    @JoinColumn(name = "DescendantPageDirectoryId", insertable = false, updatable = false)
    private PageDirectory DescendantPageDirectory;

    public Integer getAncestorPageDirectoryId() { return AncestorPageDirectoryId; }
    public void setAncestorPageDirectoryId(Integer value) { AncestorPageDirectoryId = value; }
    public Integer getDescendantPageDirectoryId() { return DescendantPageDirectoryId; }
    public void setDescendantPageDirectoryId(Integer value) { DescendantPageDirectoryId = value; }
    public Integer getDistance() { return Distance; }
    public void setDistance(Integer value) { Distance = value; }
    public PageDirectory getAncestorPageDirectory() { return AncestorPageDirectory; }
    public void setAncestorPageDirectory(PageDirectory value) { AncestorPageDirectory = value; }
    public PageDirectory getDescendantPageDirectory() { return DescendantPageDirectory; }
    public void setDescendantPageDirectory(PageDirectory value) { DescendantPageDirectory = value; }

    public static class PageDirectoryClosureId implements Serializable {
        public Integer AncestorPageDirectoryId;
        public Integer DescendantPageDirectoryId;

        public PageDirectoryClosureId() {
        }

        public PageDirectoryClosureId(Integer AncestorPageDirectoryId, Integer DescendantPageDirectoryId) {
            this.AncestorPageDirectoryId = AncestorPageDirectoryId;
            this.DescendantPageDirectoryId = DescendantPageDirectoryId;
        }

        public Integer getAncestorPageDirectoryId() { return AncestorPageDirectoryId; }
        public void setAncestorPageDirectoryId(Integer value) { AncestorPageDirectoryId = value; }
        public Integer getDescendantPageDirectoryId() { return DescendantPageDirectoryId; }
        public void setDescendantPageDirectoryId(Integer value) { DescendantPageDirectoryId = value; }

        @Override
        public boolean equals(Object o) {
            if (this == o) return true;
            if (!(o instanceof PageDirectoryClosureId)) return false;
            PageDirectoryClosureId other = (PageDirectoryClosureId) o;
            return Objects.equals(AncestorPageDirectoryId, other.AncestorPageDirectoryId) && Objects.equals(DescendantPageDirectoryId, other.DescendantPageDirectoryId);
        }

        @Override
        public int hashCode() {
            return Objects.hash(AncestorPageDirectoryId, DescendantPageDirectoryId);
        }
    }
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

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageDirectoryLocaleId")
    private Integer PageDirectoryLocaleId;

    @Column(name = "PageDirectoryId", nullable = false)
    private Integer PageDirectoryId;

    @Column(name = "LocaleId", nullable = false)
    private Integer LocaleId;

    @Column(name = "UrlPath", nullable = false, length = 64)
    private String UrlPath;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId", nullable = false)
    private Integer CreatorId;

    @ManyToOne
    @JoinColumn(name = "PageDirectoryId", insertable = false, updatable = false)
    private PageDirectory PageDirectory;

    @ManyToOne
    @JoinColumn(name = "LocaleId", insertable = false, updatable = false)
    private Locale Locale;

    @ManyToOne
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;

    public Integer getPageDirectoryLocaleId() { return PageDirectoryLocaleId; }
    public void setPageDirectoryLocaleId(Integer value) { PageDirectoryLocaleId = value; }
    public Integer getPageDirectoryId() { return PageDirectoryId; }
    public void setPageDirectoryId(Integer value) { PageDirectoryId = value; }
    public Integer getLocaleId() { return LocaleId; }
    public void setLocaleId(Integer value) { LocaleId = value; }
    public String getUrlPath() { return UrlPath; }
    public void setUrlPath(String value) { UrlPath = value; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { CreateDate = value; }
    public Integer getCreatorId() { return CreatorId; }
    public void setCreatorId(Integer value) { CreatorId = value; }
    public PageDirectory getPageDirectory() { return PageDirectory; }
    public void setPageDirectory(PageDirectory value) { PageDirectory = value; }
    public Locale getLocale() { return Locale; }
    public void setLocale(Locale value) { Locale = value; }
    public User getCreator() { return Creator; }
    public void setCreator(User value) { Creator = value; }
}
```
FILE: PageDirectoryPath.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;

@Entity
@Table(name = "PageDirectoryPath", schema = "{{schema}}")
public class PageDirectoryPath {

    @Id
    @Column(name = "PageDirectoryId", nullable = false)
    private Integer PageDirectoryId;

    @Column(name = "FullUrlPath", nullable = false)
    private String FullUrlPath;

    @Column(name = "Depth", nullable = false)
    private Integer Depth;

    @OneToOne
    @JoinColumn(name = "PageDirectoryId", insertable = false, updatable = false)
    private PageDirectory PageDirectory;

    public Integer getPageDirectoryId() { return PageDirectoryId; }
    public void setPageDirectoryId(Integer value) { PageDirectoryId = value; }
    public String getFullUrlPath() { return FullUrlPath; }
    public void setFullUrlPath(String value) { FullUrlPath = value; }
    public Integer getDepth() { return Depth; }
    public void setDepth(Integer value) { Depth = value; }
    public PageDirectory getPageDirectory() { return PageDirectory; }
    public void setPageDirectory(PageDirectory value) { PageDirectory = value; }
}
```
FILE: Page.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.*;

@Entity
@Table(name = "Page", schema = "{{schema}}")
public class Page {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageId")
    private Integer PageId;

    @Column(name = "PageDirectoryId", nullable = false)
    private Integer PageDirectoryId;

    @Column(name = "LocaleId")
    private Integer LocaleId;

    @Column(name = "UrlPath", nullable = false, length = 200)
    private String UrlPath;

    @Column(name = "PageTypeId", nullable = false)
    private Integer PageTypeId;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId", nullable = false)
    private Integer CreatorId;

    @Column(name = "CustomEntityDefinitionCode", length = 6)
    private String CustomEntityDefinitionCode;

    @Column(name = "PublishStatusCode", nullable = false, length = 1)
    private String PublishStatusCode;

    @Column(name = "PublishDate")
    private LocalDateTime PublishDate;

    @Column(name = "AccessRuleViolationActionId", nullable = false)
    private Integer AccessRuleViolationActionId;

    @Column(name = "UserAreaCodeForSignInRedirect", length = 3)
    private String UserAreaCodeForSignInRedirect;

    @Column(name = "LastPublishDate")
    private LocalDateTime LastPublishDate;

    @ManyToOne
    @JoinColumn(name = "PageDirectoryId", insertable = false, updatable = false)
    private PageDirectory PageDirectory;

    @ManyToOne
    @JoinColumn(name = "LocaleId", insertable = false, updatable = false)
    private Locale Locale;

    @ManyToOne
    @JoinColumn(name = "UserAreaCodeForSignInRedirect", insertable = false, updatable = false)
    private UserArea UserAreaForSignInRedirect;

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

    public Integer getPageId() { return PageId; }
    public void setPageId(Integer value) { PageId = value; }
    public Integer getPageDirectoryId() { return PageDirectoryId; }
    public void setPageDirectoryId(Integer value) { PageDirectoryId = value; }
    public Integer getLocaleId() { return LocaleId; }
    public void setLocaleId(Integer value) { LocaleId = value; }
    public String getUrlPath() { return UrlPath; }
    public void setUrlPath(String value) { UrlPath = value; }
    public Integer getPageTypeId() { return PageTypeId; }
    public void setPageTypeId(Integer value) { PageTypeId = value; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { CreateDate = value; }
    public Integer getCreatorId() { return CreatorId; }
    public void setCreatorId(Integer value) { CreatorId = value; }
    public String getCustomEntityDefinitionCode() { return CustomEntityDefinitionCode; }
    public void setCustomEntityDefinitionCode(String value) { CustomEntityDefinitionCode = value; }
    public String getPublishStatusCode() { return PublishStatusCode; }
    public void setPublishStatusCode(String value) { PublishStatusCode = value; }
    public LocalDateTime getPublishDate() { return PublishDate; }
    public void setPublishDate(LocalDateTime value) { PublishDate = value; }
    public Integer getAccessRuleViolationActionId() { return AccessRuleViolationActionId; }
    public void setAccessRuleViolationActionId(Integer value) { AccessRuleViolationActionId = value; }
    public String getUserAreaCodeForSignInRedirect() { return UserAreaCodeForSignInRedirect; }
    public void setUserAreaCodeForSignInRedirect(String value) { UserAreaCodeForSignInRedirect = value; }
    public LocalDateTime getLastPublishDate() { return LastPublishDate; }
    public void setLastPublishDate(LocalDateTime value) { LastPublishDate = value; }
    public PageDirectory getPageDirectory() { return PageDirectory; }
    public void setPageDirectory(PageDirectory value) { PageDirectory = value; }
    public Locale getLocale() { return Locale; }
    public void setLocale(Locale value) { Locale = value; }
    public UserArea getUserAreaForSignInRedirect() { return UserAreaForSignInRedirect; }
    public void setUserAreaForSignInRedirect(UserArea value) { UserAreaForSignInRedirect = value; }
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
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@Table(name = "PageAccessRule", schema = "{{schema}}")
public class PageAccessRule {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageAccessRuleId")
    private Integer PageAccessRuleId;

    @Column(name = "PageId", nullable = false)
    private Integer PageId;

    @Column(name = "UserAreaCode", nullable = false, length = 3)
    private String UserAreaCode;

    @Column(name = "RoleId")
    private Integer RoleId;

    @Column(name = "CreatorId", nullable = false)
    private Integer CreatorId;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @ManyToOne
    @JoinColumn(name = "PageId", insertable = false, updatable = false)
    private Page Page;

    @ManyToOne
    @JoinColumn(name = "UserAreaCode", insertable = false, updatable = false)
    private UserArea UserArea;

    @ManyToOne
    @JoinColumn(name = "RoleId", insertable = false, updatable = false)
    private Role Role;

    @ManyToOne
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;

    public Integer getPageAccessRuleId() { return PageAccessRuleId; }
    public void setPageAccessRuleId(Integer value) { PageAccessRuleId = value; }
    public Integer getPageId() { return PageId; }
    public void setPageId(Integer value) { PageId = value; }
    public String getUserAreaCode() { return UserAreaCode; }
    public void setUserAreaCode(String value) { UserAreaCode = value; }
    public Integer getRoleId() { return RoleId; }
    public void setRoleId(Integer value) { RoleId = value; }
    public Integer getCreatorId() { return CreatorId; }
    public void setCreatorId(Integer value) { CreatorId = value; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { CreateDate = value; }
    public Page getPage() { return Page; }
    public void setPage(Page value) { Page = value; }
    public UserArea getUserArea() { return UserArea; }
    public void setUserArea(UserArea value) { UserArea = value; }
    public Role getRole() { return Role; }
    public void setRole(Role value) { Role = value; }
    public User getCreator() { return Creator; }
    public void setCreator(User value) { Creator = value; }
}
```
FILE: PageBlockType.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.*;

@Entity
@Table(name = "PageBlockType", schema = "{{schema}}")
public class PageBlockType {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageBlockTypeId")
    private Integer PageBlockTypeId;

    @Column(name = "Name", nullable = false, length = 50)
    private String Name;

    @Column(name = "Description")
    private String Description;

    @Column(name = "FileName", nullable = false, length = 50)
    private String FileName;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "IsArchived", nullable = false)
    private Boolean IsArchived;

    @Column(name = "UpdateDate", nullable = false)
    private LocalDateTime UpdateDate;

    @OneToMany(mappedBy = "PageBlockType")
    private List<PageBlockTypeTemplate> PageBlockTemplates = new ArrayList<>();

    @OneToMany(mappedBy = "PageBlockType")
    private List<PageVersionBlock> PageVersionBlocks = new ArrayList<>();

    public Integer getPageBlockTypeId() { return PageBlockTypeId; }
    public void setPageBlockTypeId(Integer value) { PageBlockTypeId = value; }
    public String getName() { return Name; }
    public void setName(String value) { Name = value; }
    public String getDescription() { return Description; }
    public void setDescription(String value) { Description = value; }
    public String getFileName() { return FileName; }
    public void setFileName(String value) { FileName = value; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { CreateDate = value; }
    public Boolean getIsArchived() { return IsArchived; }
    public void setIsArchived(Boolean value) { IsArchived = value; }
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
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@Table(name = "PageBlockTypeTemplate", schema = "{{schema}}")
public class PageBlockTypeTemplate {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageBlockTypeTemplateId")
    private Integer PageBlockTypeTemplateId;

    @Column(name = "PageBlockTypeId", nullable = false)
    private Integer PageBlockTypeId;

    @Column(name = "Name", nullable = false, length = 50)
    private String Name;

    @Column(name = "FileName", nullable = false, length = 50)
    private String FileName;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "Description")
    private String Description;

    @ManyToOne
    @JoinColumn(name = "PageBlockTypeId", insertable = false, updatable = false)
    private PageBlockType PageBlockType;

    public Integer getPageBlockTypeTemplateId() { return PageBlockTypeTemplateId; }
    public void setPageBlockTypeTemplateId(Integer value) { PageBlockTypeTemplateId = value; }
    public Integer getPageBlockTypeId() { return PageBlockTypeId; }
    public void setPageBlockTypeId(Integer value) { PageBlockTypeId = value; }
    public String getName() { return Name; }
    public void setName(String value) { Name = value; }
    public String getFileName() { return FileName; }
    public void setFileName(String value) { FileName = value; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { CreateDate = value; }
    public String getDescription() { return Description; }
    public void setDescription(String value) { Description = value; }
    public PageBlockType getPageBlockType() { return PageBlockType; }
    public void setPageBlockType(PageBlockType value) { PageBlockType = value; }
}
```
FILE: PageGroup.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.*;

@Entity
@Table(name = "PageGroup", schema = "{{schema}}")
public class PageGroup {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageGroupId")
    private Integer PageGroupId;

    @Column(name = "GroupName", nullable = false, length = 64)
    private String GroupName;

    @Column(name = "ParentPageGroupId")
    private Integer ParentGroupId;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId", nullable = false)
    private Integer CreatorId;

    @ManyToOne
    @JoinColumn(name = "ParentPageGroupId", insertable = false, updatable = false)
    private PageGroup ParentPageGroup;

    @ManyToOne
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;

    @OneToMany(mappedBy = "PageGroup")
    private List<PageGroupItem> PageGroupItems = new ArrayList<>();

    @OneToMany(mappedBy = "ParentPageGroup")
    private List<PageGroup> ChildPageGroups = new ArrayList<>();

    public Integer getPageGroupId() { return PageGroupId; }
    public void setPageGroupId(Integer value) { PageGroupId = value; }
    public String getGroupName() { return GroupName; }
    public void setGroupName(String value) { GroupName = value; }
    public Integer getParentGroupId() { return ParentGroupId; }
    public void setParentGroupId(Integer value) { ParentGroupId = value; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { CreateDate = value; }
    public Integer getCreatorId() { return CreatorId; }
    public void setCreatorId(Integer value) { CreatorId = value; }
    public PageGroup getParentPageGroup() { return ParentPageGroup; }
    public void setParentPageGroup(PageGroup value) { ParentPageGroup = value; }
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
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.io.Serializable;
import java.time.LocalDateTime;
import java.util.Objects;

@Entity
@Table(name = "PageGroupItem", schema = "{{schema}}")
@IdClass(PageGroupItem.PageGroupItemId.class)
public class PageGroupItem {

    @Id
    @Column(name = "PageId", nullable = false)
    private Integer PageId;

    @Id
    @Column(name = "PageGroupId", nullable = false)
    private Integer PageGroupId;

    @Column(name = "Ordering", nullable = false)
    private Integer Ordering;

    @Column(name = "CreatorId", nullable = false)
    private Integer CreatorId;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @ManyToOne
    @JoinColumn(name = "PageId", insertable = false, updatable = false)
    private Page Page;

    @ManyToOne
    @JoinColumn(name = "PageGroupId", insertable = false, updatable = false)
    private PageGroup PageGroup;

    @ManyToOne
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;

    public Integer getPageId() { return PageId; }
    public void setPageId(Integer value) { PageId = value; }
    public Integer getPageGroupId() { return PageGroupId; }
    public void setPageGroupId(Integer value) { PageGroupId = value; }
    public Integer getOrdering() { return Ordering; }
    public void setOrdering(Integer value) { Ordering = value; }
    public Integer getCreatorId() { return CreatorId; }
    public void setCreatorId(Integer value) { CreatorId = value; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { CreateDate = value; }
    public Page getPage() { return Page; }
    public void setPage(Page value) { Page = value; }
    public PageGroup getPageGroup() { return PageGroup; }
    public void setPageGroup(PageGroup value) { PageGroup = value; }
    public User getCreator() { return Creator; }
    public void setCreator(User value) { Creator = value; }

    public static class PageGroupItemId implements Serializable {
        public Integer PageId;
        public Integer PageGroupId;

        public PageGroupItemId() {
        }

        public PageGroupItemId(Integer PageId, Integer PageGroupId) {
            this.PageId = PageId;
            this.PageGroupId = PageGroupId;
        }

        public Integer getPageId() { return PageId; }
        public void setPageId(Integer value) { PageId = value; }
        public Integer getPageGroupId() { return PageGroupId; }
        public void setPageGroupId(Integer value) { PageGroupId = value; }

        @Override
        public boolean equals(Object o) {
            if (this == o) return true;
            if (!(o instanceof PageGroupItemId)) return false;
            PageGroupItemId other = (PageGroupItemId) o;
            return Objects.equals(PageId, other.PageId) && Objects.equals(PageGroupId, other.PageGroupId);
        }

        @Override
        public int hashCode() {
            return Objects.hash(PageId, PageGroupId);
        }
    }
}
```
FILE: PagePublishStatusQuery.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.io.Serializable;
import java.util.Objects;

@Entity
@Table(name = "PagePublishStatusQuery", schema = "{{schema}}")
@IdClass(PagePublishStatusQuery.PagePublishStatusQueryId.class)
public class PagePublishStatusQuery {

    @Id
    @Column(name = "PageId", nullable = false)
    private Integer PageId;

    @Id
    @Column(name = "PublishStatusQueryId", nullable = false)
    private Short PublishStatusQueryId;

    @Column(name = "PageVersionId", nullable = false)
    private Integer PageVersionId;

    @ManyToOne
    @JoinColumn(name = "PageId", insertable = false, updatable = false)
    private Page Page;

    @ManyToOne
    @JoinColumn(name = "PageVersionId", insertable = false, updatable = false)
    private PageVersion PageVersion;

    public Integer getPageId() { return PageId; }
    public void setPageId(Integer value) { PageId = value; }
    public Short getPublishStatusQueryId() { return PublishStatusQueryId; }
    public void setPublishStatusQueryId(Short value) { PublishStatusQueryId = value; }
    public Integer getPageVersionId() { return PageVersionId; }
    public void setPageVersionId(Integer value) { PageVersionId = value; }
    public Page getPage() { return Page; }
    public void setPage(Page value) { Page = value; }
    public PageVersion getPageVersion() { return PageVersion; }
    public void setPageVersion(PageVersion value) { PageVersion = value; }

    public static class PagePublishStatusQueryId implements Serializable {
        public Integer PageId;
        public Short PublishStatusQueryId;

        public PagePublishStatusQueryId() {
        }

        public PagePublishStatusQueryId(Integer PageId, Short PublishStatusQueryId) {
            this.PageId = PageId;
            this.PublishStatusQueryId = PublishStatusQueryId;
        }

        public Integer getPageId() { return PageId; }
        public void setPageId(Integer value) { PageId = value; }
        public Short getPublishStatusQueryId() { return PublishStatusQueryId; }
        public void setPublishStatusQueryId(Short value) { PublishStatusQueryId = value; }

        @Override
        public boolean equals(Object o) {
            if (this == o) return true;
            if (!(o instanceof PagePublishStatusQueryId)) return false;
            PagePublishStatusQueryId other = (PagePublishStatusQueryId) o;
            return Objects.equals(PageId, other.PageId) && Objects.equals(PublishStatusQueryId, other.PublishStatusQueryId);
        }

        @Override
        public int hashCode() {
            return Objects.hash(PageId, PublishStatusQueryId);
        }
    }
}
```
FILE: PageTag.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.io.Serializable;
import java.time.LocalDateTime;
import java.util.Objects;

@Entity
@Table(name = "PageTag", schema = "{{schema}}")
@IdClass(PageTag.PageTagId.class)
public class PageTag {

    @Id
    @Column(name = "PageId", nullable = false)
    private Integer PageId;

    @Id
    @Column(name = "TagId", nullable = false)
    private Integer TagId;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId", nullable = false)
    private Integer CreatorId;

    @ManyToOne
    @JoinColumn(name = "PageId", insertable = false, updatable = false)
    private Page Page;

    @ManyToOne
    @JoinColumn(name = "TagId", insertable = false, updatable = false)
    private Tag Tag;

    @ManyToOne
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;

    public Integer getPageId() { return PageId; }
    public void setPageId(Integer value) { PageId = value; }
    public Integer getTagId() { return TagId; }
    public void setTagId(Integer value) { TagId = value; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { CreateDate = value; }
    public Integer getCreatorId() { return CreatorId; }
    public void setCreatorId(Integer value) { CreatorId = value; }
    public Page getPage() { return Page; }
    public void setPage(Page value) { Page = value; }
    public Tag getTag() { return Tag; }
    public void setTag(Tag value) { Tag = value; }
    public User getCreator() { return Creator; }
    public void setCreator(User value) { Creator = value; }

    public static class PageTagId implements Serializable {
        public Integer PageId;
        public Integer TagId;

        public PageTagId() {
        }

        public PageTagId(Integer PageId, Integer TagId) {
            this.PageId = PageId;
            this.TagId = TagId;
        }

        public Integer getPageId() { return PageId; }
        public void setPageId(Integer value) { PageId = value; }
        public Integer getTagId() { return TagId; }
        public void setTagId(Integer value) { TagId = value; }

        @Override
        public boolean equals(Object o) {
            if (this == o) return true;
            if (!(o instanceof PageTagId)) return false;
            PageTagId other = (PageTagId) o;
            return Objects.equals(PageId, other.PageId) && Objects.equals(TagId, other.TagId);
        }

        @Override
        public int hashCode() {
            return Objects.hash(PageId, TagId);
        }
    }
}
```
FILE: PageTemplate.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.*;

@Entity
@Table(name = "PageTemplate", schema = "{{schema}}")
public class PageTemplate {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageTemplateId")
    private Integer PageTemplateId;

    @Column(name = "FileName", nullable = false, length = 100)
    private String FileName;

    @Column(name = "Description")
    private String Description;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "FullPath", nullable = false, length = 400)
    private String FullPath;

    @Column(name = "Name", nullable = false, length = 100)
    private String Name;

    @Column(name = "CustomEntityDefinitionCode", length = 6)
    private String CustomEntityDefinitionCode;

    @Column(name = "CustomEntityModelType", length = 400)
    private String CustomEntityModelType;

    @Column(name = "PageTypeId", nullable = false)
    private Integer PageTypeId;

    @Column(name = "IsArchived", nullable = false)
    private Boolean IsArchived;

    @Column(name = "UpdateDate", nullable = false)
    private LocalDateTime UpdateDate;

    @OneToMany(mappedBy = "PageTemplate")
    private List<PageTemplateRegion> PageTemplateRegions = new ArrayList<>();

    @OneToMany(mappedBy = "PageTemplate")
    private List<PageVersion> PageVersions = new ArrayList<>();

    public Integer getPageTemplateId() { return PageTemplateId; }
    public void setPageTemplateId(Integer value) { PageTemplateId = value; }
    public String getFileName() { return FileName; }
    public void setFileName(String value) { FileName = value; }
    public String getDescription() { return Description; }
    public void setDescription(String value) { Description = value; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { CreateDate = value; }
    public String getFullPath() { return FullPath; }
    public void setFullPath(String value) { FullPath = value; }
    public String getName() { return Name; }
    public void setName(String value) { Name = value; }
    public String getCustomEntityDefinitionCode() { return CustomEntityDefinitionCode; }
    public void setCustomEntityDefinitionCode(String value) { CustomEntityDefinitionCode = value; }
    public String getCustomEntityModelType() { return CustomEntityModelType; }
    public void setCustomEntityModelType(String value) { CustomEntityModelType = value; }
    public Integer getPageTypeId() { return PageTypeId; }
    public void setPageTypeId(Integer value) { PageTypeId = value; }
    public Boolean getIsArchived() { return IsArchived; }
    public void setIsArchived(Boolean value) { IsArchived = value; }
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
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.*;

@Entity
@Table(name = "PageTemplateRegion", schema = "{{schema}}")
public class PageTemplateRegion {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageTemplateRegionId")
    private Integer PageTemplateRegionId;

    @Column(name = "PageTemplateId", nullable = false)
    private Integer PageTemplateId;

    @Column(name = "Name", nullable = false, length = 50)
    private String Name;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "IsCustomEntityRegion", nullable = false)
    private Boolean IsCustomEntityRegion;

    @Column(name = "UpdateDate", nullable = false)
    private LocalDateTime UpdateDate;

    @ManyToOne
    @JoinColumn(name = "PageTemplateId", insertable = false, updatable = false)
    private PageTemplate PageTemplate;

    @OneToMany(mappedBy = "PageTemplateRegion")
    private List<PageVersionBlock> PageVersionBlocks = new ArrayList<>();

    public Integer getPageTemplateRegionId() { return PageTemplateRegionId; }
    public void setPageTemplateRegionId(Integer value) { PageTemplateRegionId = value; }
    public Integer getPageTemplateId() { return PageTemplateId; }
    public void setPageTemplateId(Integer value) { PageTemplateId = value; }
    public String getName() { return Name; }
    public void setName(String value) { Name = value; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { CreateDate = value; }
    public Boolean getIsCustomEntityRegion() { return IsCustomEntityRegion; }
    public void setIsCustomEntityRegion(Boolean value) { IsCustomEntityRegion = value; }
    public LocalDateTime getUpdateDate() { return UpdateDate; }
    public void setUpdateDate(LocalDateTime value) { UpdateDate = value; }
    public PageTemplate getPageTemplate() { return PageTemplate; }
    public void setPageTemplate(PageTemplate value) { PageTemplate = value; }
    public List<PageVersionBlock> getPageVersionBlocks() { return PageVersionBlocks; }
    public void setPageVersionBlocks(List<PageVersionBlock> value) { PageVersionBlocks = value; }
}
```
FILE: PageVersion.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.*;

@Entity
@Table(name = "PageVersion", schema = "{{schema}}")
public class PageVersion {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageVersionId")
    private Integer PageVersionId;

    @Column(name = "PageId", nullable = false)
    private Integer PageId;

    @Column(name = "PageTemplateId", nullable = false)
    private Integer PageTemplateId;

    @Column(name = "Title", nullable = false, length = 300)
    private String Title;

    @Column(name = "MetaDescription", length = 300)
    private String MetaDescription;

    @Column(name = "WorkFlowStatusId", nullable = false)
    private Integer WorkFlowStatusId;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId", nullable = false)
    private Integer CreatorId;

    @Column(name = "ExcludeFromSitemap", nullable = false)
    private Boolean ExcludeFromSitemap;

    @Column(name = "OpenGraphTitle", length = 300)
    private String OpenGraphTitle;

    @Column(name = "OpenGraphDescription")
    private String OpenGraphDescription;

    @Column(name = "OpenGraphImageId")
    private Integer OpenGraphImageId;

    @Column(name = "DisplayVersion", nullable = false)
    private Integer DisplayVersion;

    @ManyToOne
    @JoinColumn(name = "PageId", insertable = false, updatable = false)
    private Page Page;

    @ManyToOne
    @JoinColumn(name = "PageTemplateId", insertable = false, updatable = false)
    private PageTemplate PageTemplate;

    @ManyToOne
    @JoinColumn(name = "OpenGraphImageId", insertable = false, updatable = false)
    private ImageAsset OpenGraphImageAsset;

    @ManyToOne
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;

    @OneToMany(mappedBy = "PageVersion")
    private List<PagePublishStatusQuery> PagePublishStatusQueries = new ArrayList<>();

    @OneToMany(mappedBy = "PageVersion")
    private List<PageVersionBlock> PageVersionBlocks = new ArrayList<>();

    public Integer getPageVersionId() { return PageVersionId; }
    public void setPageVersionId(Integer value) { PageVersionId = value; }
    public Integer getPageId() { return PageId; }
    public void setPageId(Integer value) { PageId = value; }
    public Integer getPageTemplateId() { return PageTemplateId; }
    public void setPageTemplateId(Integer value) { PageTemplateId = value; }
    public String getTitle() { return Title; }
    public void setTitle(String value) { Title = value; }
    public String getMetaDescription() { return MetaDescription; }
    public void setMetaDescription(String value) { MetaDescription = value; }
    public Integer getWorkFlowStatusId() { return WorkFlowStatusId; }
    public void setWorkFlowStatusId(Integer value) { WorkFlowStatusId = value; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { CreateDate = value; }
    public Integer getCreatorId() { return CreatorId; }
    public void setCreatorId(Integer value) { CreatorId = value; }
    public Boolean getExcludeFromSitemap() { return ExcludeFromSitemap; }
    public void setExcludeFromSitemap(Boolean value) { ExcludeFromSitemap = value; }
    public String getOpenGraphTitle() { return OpenGraphTitle; }
    public void setOpenGraphTitle(String value) { OpenGraphTitle = value; }
    public String getOpenGraphDescription() { return OpenGraphDescription; }
    public void setOpenGraphDescription(String value) { OpenGraphDescription = value; }
    public Integer getOpenGraphImageId() { return OpenGraphImageId; }
    public void setOpenGraphImageId(Integer value) { OpenGraphImageId = value; }
    public Integer getDisplayVersion() { return DisplayVersion; }
    public void setDisplayVersion(Integer value) { DisplayVersion = value; }
    public Page getPage() { return Page; }
    public void setPage(Page value) { Page = value; }
    public PageTemplate getPageTemplate() { return PageTemplate; }
    public void setPageTemplate(PageTemplate value) { PageTemplate = value; }
    public ImageAsset getOpenGraphImageAsset() { return OpenGraphImageAsset; }
    public void setOpenGraphImageAsset(ImageAsset value) { OpenGraphImageAsset = value; }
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
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@Table(name = "PageVersionBlock", schema = "{{schema}}")
public class PageVersionBlock {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageVersionBlockId")
    private Integer PageVersionBlockId;

    @Column(name = "PageVersionId", nullable = false)
    private Integer PageVersionId;

    @Column(name = "PageTemplateRegionId", nullable = false)
    private Integer PageTemplateRegionId;

    @Column(name = "PageBlockTypeId", nullable = false)
    private Integer PageBlockTypeId;

    @Column(name = "SerializedData", nullable = false)
    private String SerializedData;

    @Column(name = "Ordering", nullable = false)
    private Integer Ordering;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId", nullable = false)
    private Integer CreatorId;

    @Column(name = "UpdateDate", nullable = false)
    private LocalDateTime UpdateDate;

    @Column(name = "PageBlockTypeTemplateId")
    private Integer PageBlockTypeTemplateId;

    @ManyToOne
    @JoinColumn(name = "PageVersionId", insertable = false, updatable = false)
    private PageVersion PageVersion;

    @ManyToOne
    @JoinColumn(name = "PageTemplateRegionId", insertable = false, updatable = false)
    private PageTemplateRegion PageTemplateRegion;

    @ManyToOne
    @JoinColumn(name = "PageBlockTypeId", insertable = false, updatable = false)
    private PageBlockType PageBlockType;

    @ManyToOne
    @JoinColumn(name = "PageBlockTypeTemplateId", insertable = false, updatable = false)
    private PageBlockTypeTemplate PageBlockTypeTemplate;

    @ManyToOne
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;

    public Integer getPageVersionBlockId() { return PageVersionBlockId; }
    public void setPageVersionBlockId(Integer value) { PageVersionBlockId = value; }
    public Integer getPageVersionId() { return PageVersionId; }
    public void setPageVersionId(Integer value) { PageVersionId = value; }
    public Integer getPageTemplateRegionId() { return PageTemplateRegionId; }
    public void setPageTemplateRegionId(Integer value) { PageTemplateRegionId = value; }
    public Integer getPageBlockTypeId() { return PageBlockTypeId; }
    public void setPageBlockTypeId(Integer value) { PageBlockTypeId = value; }
    public String getSerializedData() { return SerializedData; }
    public void setSerializedData(String value) { SerializedData = value; }
    public Integer getOrdering() { return Ordering; }
    public void setOrdering(Integer value) { Ordering = value; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { CreateDate = value; }
    public Integer getCreatorId() { return CreatorId; }
    public void setCreatorId(Integer value) { CreatorId = value; }
    public LocalDateTime getUpdateDate() { return UpdateDate; }
    public void setUpdateDate(LocalDateTime value) { UpdateDate = value; }
    public Integer getPageBlockTypeTemplateId() { return PageBlockTypeTemplateId; }
    public void setPageBlockTypeTemplateId(Integer value) { PageBlockTypeTemplateId = value; }
    public PageVersion getPageVersion() { return PageVersion; }
    public void setPageVersion(PageVersion value) { PageVersion = value; }
    public PageTemplateRegion getPageTemplateRegion() { return PageTemplateRegion; }
    public void setPageTemplateRegion(PageTemplateRegion value) { PageTemplateRegion = value; }
    public PageBlockType getPageBlockType() { return PageBlockType; }
    public void setPageBlockType(PageBlockType value) { PageBlockType = value; }
    public PageBlockTypeTemplate getPageBlockTypeTemplate() { return PageBlockTypeTemplate; }
    public void setPageBlockTypeTemplate(PageBlockTypeTemplate value) { PageBlockTypeTemplate = value; }
    public User getCreator() { return Creator; }
    public void setCreator(User value) { Creator = value; }
}
```
FILE: AuthenticateUserCredentialsQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AuthenticateUserCredentialsQuery {

    public static TypedQuery<User> AuthenticateUserCredentialsQuery(EntityManager em, String userAreaCode, String uniqueUsername) {
        TypedQuery<User> query = em.createQuery(
            "SELECT u FROM User u WHERE u.UserAreaCode = :userAreaCode AND u.IsSystemAccount = false AND u.DeletedDate IS NULL AND u.DeactivatedDate IS NULL AND u.UniqueUsername = :uniqueUsername",
            User.class);
        query.setParameter("userAreaCode", userAreaCode);
        query.setParameter("uniqueUsername", uniqueUsername);
        query.setMaxResults(1);
        return query;
    }
}
```
FILE: AuthenticateUserCredentialsQuery.jpql | JpqlQuery
```sql
SELECT u FROM User u WHERE u.UserAreaCode = :userAreaCode AND u.IsSystemAccount = false AND u.DeletedDate IS NULL AND u.DeactivatedDate IS NULL AND u.UniqueUsername = :uniqueUsername
```
FILE: GetAllActiveLocalesQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllActiveLocalesQuery {

    public static TypedQuery<Locale> GetAllActiveLocalesQuery(EntityManager em) {
        return em.createQuery("SELECT l FROM Locale l WHERE l.IsActive = true ORDER BY l.LocaleName", Locale.class);
    }
}
```
FILE: GetAllActiveLocalesQuery.jpql | JpqlQuery
```sql
SELECT l FROM Locale l WHERE l.IsActive = true ORDER BY l.LocaleName
```
FILE: GetAllPageBlockTypeSummariesQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllPageBlockTypeSummariesQuery {

    public static TypedQuery<PageBlockType> GetAllPageBlockTypeSummariesQuery(EntityManager em) {
        return em.createQuery("SELECT p FROM PageBlockType p WHERE p.IsArchived = false ORDER BY p.Name", PageBlockType.class);
    }
}
```
FILE: GetAllPageBlockTypeSummariesQuery.jpql | JpqlQuery
```sql
SELECT p FROM PageBlockType p WHERE p.IsArchived = false ORDER BY p.Name
```
FILE: GetAllPageDirectoryRoutesQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllPageDirectoryRoutesQuery {

    public static TypedQuery<PageDirectory> GetAllPageDirectoryRoutesQuery(EntityManager em) {
        return em.createQuery("SELECT d FROM PageDirectory d", PageDirectory.class);
    }
}
```
FILE: GetAllPageDirectoryRoutesQuery.jpql | JpqlQuery
```sql
SELECT d FROM PageDirectory d
```
FILE: GetAllPageGroupMicroSummariesQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetAllPageGroupMicroSummariesQuery {

    public static Query GetAllPageGroupMicroSummariesQuery(EntityManager em) {
        return em.createQuery("SELECT g.GroupName, g.PageGroupId, g.ParentGroupId FROM PageGroup g ORDER BY g.GroupName");
    }
}
```
FILE: GetAllPageGroupMicroSummariesQuery.jpql | JpqlQuery
```sql
SELECT g.GroupName, g.PageGroupId, g.ParentGroupId FROM PageGroup g ORDER BY g.GroupName
```
FILE: GetAllPageGroupSummariesQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetAllPageGroupSummariesQuery {

    public static Query GetAllPageGroupSummariesQuery(EntityManager em) {
        return em.createQuery("SELECT g, g.Creator, SIZE(g.PageGroupItems) FROM PageGroup g ORDER BY g.GroupName");
    }
}
```
FILE: GetAllPageGroupSummariesQuery.jpql | JpqlQuery
```sql
SELECT g, g.Creator, SIZE(g.PageGroupItems) FROM PageGroup g ORDER BY g.GroupName
```
FILE: GetAllPageTemplateMicroSummariesQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllPageTemplateMicroSummariesQuery {

    public static TypedQuery<PageTemplate> GetAllPageTemplateMicroSummariesQuery(EntityManager em) {
        return em.createQuery("SELECT t FROM PageTemplate t WHERE t.IsArchived = false ORDER BY t.FileName", PageTemplate.class);
    }
}
```
FILE: GetAllPageTemplateMicroSummariesQuery.jpql | JpqlQuery
```sql
SELECT t FROM PageTemplate t WHERE t.IsArchived = false ORDER BY t.FileName
```
FILE: GetPageAccessRuleSetDetailsByPageIdQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageAccessRuleSetDetailsByPageIdQuery {

    public static TypedQuery<Page> GetPageAccessRuleSetDetailsByPageIdQuery(EntityManager em, Integer pageId) {
        TypedQuery<Page> query = em.createQuery("SELECT p FROM Page p WHERE p.PageId = :pageId", Page.class);
        query.setParameter("pageId", pageId);
        query.setMaxResults(1);
        return query;
    }
}
```
FILE: GetPageAccessRuleSetDetailsByPageIdQuery.jpql | JpqlQuery
```sql
SELECT p FROM Page p WHERE p.PageId = :pageId
```
FILE: GetPageDetailsByIdQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageDetailsByIdQuery {

    public static TypedQuery<PageVersion> GetPageDetailsByIdQuery(EntityManager em, Integer pageId) {
        TypedQuery<PageVersion> query = em.createQuery(
            "SELECT v FROM PageVersion v WHERE v.PageTemplate.IsArchived = false AND v.PageId = :pageId ORDER BY CASE WHEN v.WorkFlowStatusId = 1 THEN 1 ELSE 0 END DESC, CASE WHEN v.WorkFlowStatusId = 2 THEN 1 ELSE 0 END DESC, v.CreateDate DESC",
            PageVersion.class);
        query.setParameter("pageId", pageId);
        query.setMaxResults(1);
        return query;
    }
}
```
FILE: GetPageDetailsByIdQuery.jpql | JpqlQuery
```sql
SELECT v FROM PageVersion v WHERE v.PageTemplate.IsArchived = false AND v.PageId = :pageId ORDER BY CASE WHEN v.WorkFlowStatusId = 1 THEN 1 ELSE 0 END DESC, CASE WHEN v.WorkFlowStatusId = 2 THEN 1 ELSE 0 END DESC, v.CreateDate DESC
```
FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageDirectoryAccessDetailsByPageDirectoryIdQuery {

    public static TypedQuery<PageDirectory> GetPageDirectoryAccessDetailsByPageDirectoryIdQuery(EntityManager em, Integer pageDirectoryId) {
        TypedQuery<PageDirectory> query = em.createQuery("SELECT d FROM PageDirectory d WHERE d.PageDirectoryId = :pageDirectoryId", PageDirectory.class);
        query.setParameter("pageDirectoryId", pageDirectoryId);
        query.setMaxResults(1);
        return query;
    }
}
```
FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdQuery.jpql | JpqlQuery
```sql
SELECT d FROM PageDirectory d WHERE d.PageDirectoryId = :pageDirectoryId
```
FILE: GetPageDirectoryEntityMicroSummariesByIdRangeQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;
import java.util.List;

public class GetPageDirectoryEntityMicroSummariesByIdRangeQuery {

    public static Query GetPageDirectoryEntityMicroSummariesByIdRangeQuery(EntityManager em, List<Integer> pageDirectoryIds) {
        Query query = em.createQuery("SELECT d.PageDirectoryId, COALESCE(d.Name, d.UrlPath) FROM PageDirectory d WHERE d.PageDirectoryId IN :pageDirectoryIds");
        query.setParameter("pageDirectoryIds", pageDirectoryIds);
        return query;
    }
}
```
FILE: GetPageDirectoryEntityMicroSummariesByIdRangeQuery.jpql | JpqlQuery
```sql
SELECT d.PageDirectoryId, COALESCE(d.Name, d.UrlPath) FROM PageDirectory d WHERE d.PageDirectoryId IN :pageDirectoryIds
```
FILE: GetPageDirectoryTreeQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageDirectoryTreeQuery {

    public static Query GetPageDirectoryTreeQuery(EntityManager em) {
        return em.createQuery("SELECT d, d.Creator, SIZE(d.Pages) FROM PageDirectory d");
    }
}
```
FILE: GetPageDirectoryTreeQuery.jpql | JpqlQuery
```sql
SELECT d, d.Creator, SIZE(d.Pages) FROM PageDirectory d
```
FILE: GetPageRegionDetailsByPageVersionIdQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageRegionDetailsByPageVersionIdQuery {

    public static TypedQuery<PageVersionBlock> GetPageRegionDetailsByPageVersionIdQuery(EntityManager em, Integer pageVersionId) {
        TypedQuery<PageVersionBlock> query = em.createQuery("SELECT b FROM PageVersionBlock b WHERE b.PageBlockType.IsArchived = false AND b.PageVersionId = :pageVersionId", PageVersionBlock.class);
        query.setParameter("pageVersionId", pageVersionId);
        return query;
    }
}
```
FILE: GetPageRegionDetailsByPageVersionIdQuery.jpql | JpqlQuery
```sql
SELECT b FROM PageVersionBlock b WHERE b.PageBlockType.IsArchived = false AND b.PageVersionId = :pageVersionId
```
FILE: GetPageRenderDetailsByIdQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageRenderDetailsByIdQuery {

    public static TypedQuery<PageVersion> GetPageRenderDetailsByIdQuery(EntityManager em, Integer pageId, Integer pageVersionId) {
        TypedQuery<PageVersion> query = em.createQuery(
            "SELECT v FROM PageVersion v WHERE v.PageTemplate.IsArchived = false AND v.PageId = :pageId AND v.PageVersionId = :pageVersionId",
            PageVersion.class);
        query.setParameter("pageId", pageId);
        query.setParameter("pageVersionId", pageVersionId);
        query.setMaxResults(1);
        return query;
    }
}
```
FILE: GetPageRenderDetailsByIdQuery.jpql | JpqlQuery
```sql
SELECT v FROM PageVersion v WHERE v.PageTemplate.IsArchived = false AND v.PageId = :pageId AND v.PageVersionId = :pageVersionId
```
FILE: GetPageRenderDetailsByIdRangeQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
import java.util.List;

public class GetPageRenderDetailsByIdRangeQuery {

    public static TypedQuery<PageVersion> GetPageRenderDetailsByIdRangeQuery(EntityManager em, Short publishStatusQueryId, List<Integer> pageIds) {
        TypedQuery<PageVersion> query = em.createQuery(
            "SELECT q.PageVersion FROM PagePublishStatusQuery q WHERE q.PublishStatusQueryId = :publishStatusQueryId AND q.PageId IN :pageIds",
            PageVersion.class);
        query.setParameter("publishStatusQueryId", publishStatusQueryId);
        query.setParameter("pageIds", pageIds);
        return query;
    }
}
```
FILE: GetPageRenderDetailsByIdRangeQuery.jpql | JpqlQuery
```sql
SELECT q.PageVersion FROM PagePublishStatusQuery q WHERE q.PublishStatusQueryId = :publishStatusQueryId AND q.PageId IN :pageIds
```
FILE: GetPageRenderSummaryByIdQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageRenderSummaryByIdQuery {

    public static TypedQuery<PageVersion> GetPageRenderSummaryByIdQuery(EntityManager em, Integer pageId, Integer pageVersionId) {
        TypedQuery<PageVersion> query = em.createQuery(
            "SELECT v FROM PageVersion v WHERE v.PageTemplate.IsArchived = false AND v.PageId = :pageId AND v.PageVersionId = :pageVersionId",
            PageVersion.class);
        query.setParameter("pageId", pageId);
        query.setParameter("pageVersionId", pageVersionId);
        query.setMaxResults(1);
        return query;
    }
}
```
FILE: GetPageRenderSummaryByIdQuery.jpql | JpqlQuery
```sql
SELECT v FROM PageVersion v WHERE v.PageTemplate.IsArchived = false AND v.PageId = :pageId AND v.PageVersionId = :pageVersionId
```
FILE: GetPageRouteLookupQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageRouteLookupQuery {

    public static TypedQuery<Page> GetPageRouteLookupQuery(EntityManager em) {
        return em.createQuery("SELECT p FROM Page p", Page.class);
    }
}
```
FILE: GetPageRouteLookupQuery.jpql | JpqlQuery
```sql
SELECT p FROM Page p
```
FILE: GetPageSummariesByIdRangeQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
import java.util.List;

public class GetPageSummariesByIdRangeQuery {

    public static TypedQuery<Page> GetPageSummariesByIdRangeQuery(EntityManager em, Short publishStatusQueryId, List<Integer> pageIds) {
        TypedQuery<Page> query = em.createQuery(
            "SELECT q.Page FROM PagePublishStatusQuery q WHERE q.PublishStatusQueryId = :publishStatusQueryId AND q.PageVersion.PageTemplate.IsArchived = false AND q.PageId IN :pageIds",
            Page.class);
        query.setParameter("publishStatusQueryId", publishStatusQueryId);
        query.setParameter("pageIds", pageIds);
        return query;
    }
}
```
FILE: GetPageSummariesByIdRangeQuery.jpql | JpqlQuery
```sql
SELECT q.Page FROM PagePublishStatusQuery q WHERE q.PublishStatusQueryId = :publishStatusQueryId AND q.PageVersion.PageTemplate.IsArchived = false AND q.PageId IN :pageIds
```
FILE: GetPageTemplateDetailsByIdQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageTemplateDetailsByIdQuery {

    public static TypedQuery<PageTemplate> GetPageTemplateDetailsByIdQuery(EntityManager em, Integer pageTemplateId) {
        TypedQuery<PageTemplate> query = em.createQuery("SELECT t FROM PageTemplate t WHERE t.PageTemplateId = :pageTemplateId", PageTemplate.class);
        query.setParameter("pageTemplateId", pageTemplateId);
        query.setMaxResults(1);
        return query;
    }
}
```
FILE: GetPageTemplateDetailsByIdQuery.jpql | JpqlQuery
```sql
SELECT t FROM PageTemplate t WHERE t.PageTemplateId = :pageTemplateId
```
FILE: GetPageVersionBlockEntityMicroSummariesByIdRangeQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;
import java.util.List;

public class GetPageVersionBlockEntityMicroSummariesByIdRangeQuery {

    public static Query GetPageVersionBlockEntityMicroSummariesByIdRangeQuery(EntityManager em, List<Integer> pageVersionBlockIds) {
        Query query = em.createQuery("SELECT b.PageVersionBlockId, b.PageVersion.PageId, b.PageVersion.Title, (SELECT COUNT(q) FROM PagePublishStatusQuery q WHERE q.PageVersion = b.PageVersion) FROM PageVersionBlock b WHERE b.PageBlockType.IsArchived = false AND b.PageVersionBlockId IN :pageVersionBlockIds");
        query.setParameter("pageVersionBlockIds", pageVersionBlockIds);
        return query;
    }
}
```
FILE: GetPageVersionBlockEntityMicroSummariesByIdRangeQuery.jpql | JpqlQuery
```sql
SELECT b.PageVersionBlockId, b.PageVersion.PageId, b.PageVersion.Title, (SELECT COUNT(q) FROM PagePublishStatusQuery q WHERE q.PageVersion = b.PageVersion) FROM PageVersionBlock b WHERE b.PageBlockType.IsArchived = false AND b.PageVersionBlockId IN :pageVersionBlockIds
```
FILE: GetPageVersionBlockRenderDetailsByIdQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageVersionBlockRenderDetailsByIdQuery {

    public static TypedQuery<PageVersionBlock> GetPageVersionBlockRenderDetailsByIdQuery(EntityManager em, Integer pageVersionBlockId) {
        TypedQuery<PageVersionBlock> query = em.createQuery("SELECT b FROM PageVersionBlock b WHERE b.PageBlockType.IsArchived = false AND b.PageVersionBlockId = :pageVersionBlockId", PageVersionBlock.class);
        query.setParameter("pageVersionBlockId", pageVersionBlockId);
        query.setMaxResults(1);
        return query;
    }
}
```
FILE: GetPageVersionBlockRenderDetailsByIdQuery.jpql | JpqlQuery
```sql
SELECT b FROM PageVersionBlock b WHERE b.PageBlockType.IsArchived = false AND b.PageVersionBlockId = :pageVersionBlockId
```
FILE: GetPageVersionEntityMicroSummariesByIdRangeQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;
import java.util.List;

public class GetPageVersionEntityMicroSummariesByIdRangeQuery {

    public static Query GetPageVersionEntityMicroSummariesByIdRangeQuery(EntityManager em, List<Integer> pageVersionIds) {
        Query query = em.createQuery("SELECT v.PageVersionId, v.PageId, v.Title, (SELECT COUNT(q) FROM PagePublishStatusQuery q WHERE q.PageVersion = v) FROM PageVersion v WHERE v.PageVersionId IN :pageVersionIds");
        query.setParameter("pageVersionIds", pageVersionIds);
        return query;
    }
}
```
FILE: GetPageVersionEntityMicroSummariesByIdRangeQuery.jpql | JpqlQuery
```sql
SELECT v.PageVersionId, v.PageId, v.Title, (SELECT COUNT(q) FROM PagePublishStatusQuery q WHERE q.PageVersion = v) FROM PageVersion v WHERE v.PageVersionId IN :pageVersionIds
```
FILE: GetPageVersionSummariesByPageIdQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageVersionSummariesByPageIdQuery {

    public static TypedQuery<PageVersion> GetPageVersionSummariesByPageIdQuery(EntityManager em, Integer pageId) {
        TypedQuery<PageVersion> query = em.createQuery(
            "SELECT v FROM PageVersion v WHERE v.PageTemplate.IsArchived = false AND v.PageId = :pageId ORDER BY CASE WHEN v.WorkFlowStatusId = 1 THEN 1 ELSE 0 END DESC, v.CreateDate DESC",
            PageVersion.class);
        query.setParameter("pageId", pageId);
        return query;
    }
}
```
FILE: GetPageVersionSummariesByPageIdQuery.jpql | JpqlQuery
```sql
SELECT v FROM PageVersion v WHERE v.PageTemplate.IsArchived = false AND v.PageId = :pageId ORDER BY CASE WHEN v.WorkFlowStatusId = 1 THEN 1 ELSE 0 END DESC, v.CreateDate DESC
```
FILE: GetRoleDetailsByRoleCodeQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetRoleDetailsByRoleCodeQuery {

    public static TypedQuery<Role> GetRoleDetailsByRoleCodeQuery(EntityManager em) {
        return em.createQuery("SELECT r FROM Role r WHERE r.RoleCode IS NOT NULL", Role.class);
    }
}
```
FILE: GetRoleDetailsByRoleCodeQuery.jpql | JpqlQuery
```sql
SELECT r FROM Role r WHERE r.RoleCode IS NOT NULL
```
FILE: GetUpdateCurrentUserCommandByIdQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetUpdateCurrentUserCommandByIdQuery {

    public static Query GetUpdateCurrentUserCommandByIdQuery(EntityManager em, Integer userId) {
        Query query = em.createQuery("SELECT u.Email, u.FirstName, u.LastName FROM User u WHERE u.IsSystemAccount = false AND u.DeletedDate IS NULL AND u.DeactivatedDate IS NULL AND u.UserId = :userId");
        query.setParameter("userId", userId);
        return query;
    }
}
```
FILE: GetUpdateCurrentUserCommandByIdQuery.jpql | JpqlQuery
```sql
SELECT u.Email, u.FirstName, u.LastName FROM User u WHERE u.IsSystemAccount = false AND u.DeletedDate IS NULL AND u.DeactivatedDate IS NULL AND u.UserId = :userId
```
FILE: GetUpdatePageAccessRuleSetCommandByIdQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUpdatePageAccessRuleSetCommandByIdQuery {

    public static TypedQuery<Page> GetUpdatePageAccessRuleSetCommandByIdQuery(EntityManager em, Integer pageId) {
        TypedQuery<Page> query = em.createQuery("SELECT p FROM Page p WHERE p.PageId = :pageId", Page.class);
        query.setParameter("pageId", pageId);
        query.setMaxResults(1);
        return query;
    }
}
```
FILE: GetUpdatePageAccessRuleSetCommandByIdQuery.jpql | JpqlQuery
```sql
SELECT p FROM Page p WHERE p.PageId = :pageId
```
FILE: GetUpdatePageCommandByIdQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUpdatePageCommandByIdQuery {

    public static TypedQuery<Page> GetUpdatePageCommandByIdQuery(EntityManager em, Integer pageId) {
        TypedQuery<Page> query = em.createQuery("SELECT p FROM Page p WHERE p.PageId = :pageId", Page.class);
        query.setParameter("pageId", pageId);
        query.setMaxResults(1);
        return query;
    }
}
```
FILE: GetUpdatePageCommandByIdQuery.jpql | JpqlQuery
```sql
SELECT p FROM Page p WHERE p.PageId = :pageId
```
FILE: GetUpdatePageDirectoryAccessRuleSetCommandByIdQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUpdatePageDirectoryAccessRuleSetCommandByIdQuery {

    public static TypedQuery<PageDirectory> GetUpdatePageDirectoryAccessRuleSetCommandByIdQuery(EntityManager em, Integer pageDirectoryId) {
        TypedQuery<PageDirectory> query = em.createQuery("SELECT d FROM PageDirectory d WHERE d.PageDirectoryId = :pageDirectoryId", PageDirectory.class);
        query.setParameter("pageDirectoryId", pageDirectoryId);
        query.setMaxResults(1);
        return query;
    }
}
```
FILE: GetUpdatePageDirectoryAccessRuleSetCommandByIdQuery.jpql | JpqlQuery
```sql
SELECT d FROM PageDirectory d WHERE d.PageDirectoryId = :pageDirectoryId
```
FILE: GetUpdatePageDirectoryCommandByIdQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUpdatePageDirectoryCommandByIdQuery {

    public static TypedQuery<PageDirectory> GetUpdatePageDirectoryCommandByIdQuery(EntityManager em, Integer pageDirectoryId) {
        TypedQuery<PageDirectory> query = em.createQuery("SELECT d FROM PageDirectory d WHERE d.PageDirectoryId = :pageDirectoryId", PageDirectory.class);
        query.setParameter("pageDirectoryId", pageDirectoryId);
        query.setMaxResults(1);
        return query;
    }
}
```
FILE: GetUpdatePageDirectoryCommandByIdQuery.jpql | JpqlQuery
```sql
SELECT d FROM PageDirectory d WHERE d.PageDirectoryId = :pageDirectoryId
```
FILE: GetUpdatePageDraftVersionCommandByIdQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetUpdatePageDraftVersionCommandByIdQuery {

    public static Query GetUpdatePageDraftVersionCommandByIdQuery(EntityManager em, Integer pageId) {
        Query query = em.createQuery("SELECT v.MetaDescription, v.OpenGraphDescription, v.OpenGraphImageId, v.OpenGraphTitle, v.PageId, CASE WHEN v.ExcludeFromSitemap = true THEN false ELSE true END, v.Title FROM PageVersion v WHERE v.PageTemplate.IsArchived = false AND v.PageId = :pageId AND v.WorkFlowStatusId = 1");
        query.setParameter("pageId", pageId);
        return query;
    }
}
```
FILE: GetUpdatePageDraftVersionCommandByIdQuery.jpql | JpqlQuery
```sql
SELECT v.MetaDescription, v.OpenGraphDescription, v.OpenGraphImageId, v.OpenGraphTitle, v.PageId, CASE WHEN v.ExcludeFromSitemap = true THEN false ELSE true END, v.Title FROM PageVersion v WHERE v.PageTemplate.IsArchived = false AND v.PageId = :pageId AND v.WorkFlowStatusId = 1
```
FILE: GetUpdatePageVersionBlockCommandByIdQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUpdatePageVersionBlockCommandByIdQuery {

    public static TypedQuery<PageVersionBlock> GetUpdatePageVersionBlockCommandByIdQuery(EntityManager em, Integer pageVersionBlockId) {
        TypedQuery<PageVersionBlock> query = em.createQuery("SELECT b FROM PageVersionBlock b WHERE b.PageVersionBlockId = :pageVersionBlockId", PageVersionBlock.class);
        query.setParameter("pageVersionBlockId", pageVersionBlockId);
        query.setMaxResults(1);
        return query;
    }
}
```
FILE: GetUpdatePageVersionBlockCommandByIdQuery.jpql | JpqlQuery
```sql
SELECT b FROM PageVersionBlock b WHERE b.PageVersionBlockId = :pageVersionBlockId
```
FILE: GetUpdateUserCommandByIdQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUpdateUserCommandByIdQuery {

    public static TypedQuery<User> GetUpdateUserCommandByIdQuery(EntityManager em, Integer userId) {
        TypedQuery<User> query = em.createQuery("SELECT u FROM User u WHERE u.DeletedDate IS NULL AND u.IsSystemAccount = false AND u.UserId = :userId", User.class);
        query.setParameter("userId", userId);
        query.setMaxResults(1);
        return query;
    }
}
```
FILE: GetUpdateUserCommandByIdQuery.jpql | JpqlQuery
```sql
SELECT u FROM User u WHERE u.DeletedDate IS NULL AND u.IsSystemAccount = false AND u.UserId = :userId
```
FILE: GetUserDetailsByIdQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserDetailsByIdQuery {

    public static TypedQuery<User> GetUserDetailsByIdQuery(EntityManager em, Integer userId) {
        TypedQuery<User> query = em.createQuery("SELECT u FROM User u WHERE u.UserId = :userId", User.class);
        query.setParameter("userId", userId);
        query.setMaxResults(1);
        return query;
    }
}
```
FILE: GetUserDetailsByIdQuery.jpql | JpqlQuery
```sql
SELECT u FROM User u WHERE u.UserId = :userId
```
FILE: GetUserMicroSummaryByEmailQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserMicroSummaryByEmailQuery {

    public static TypedQuery<User> GetUserMicroSummaryByEmailQuery(EntityManager em, String userAreaCode, String email) {
        TypedQuery<User> query = em.createQuery("SELECT u FROM User u WHERE u.UserAreaCode = :userAreaCode AND u.Email = :email", User.class);
        query.setParameter("userAreaCode", userAreaCode);
        query.setParameter("email", email);
        query.setMaxResults(1);
        return query;
    }
}
```
FILE: GetUserMicroSummaryByEmailQuery.jpql | JpqlQuery
```sql
SELECT u FROM User u WHERE u.UserAreaCode = :userAreaCode AND u.Email = :email
```
FILE: GetUserMicroSummaryByIdQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserMicroSummaryByIdQuery {

    public static TypedQuery<User> GetUserMicroSummaryByIdQuery(EntityManager em, Integer userId) {
        TypedQuery<User> query = em.createQuery("SELECT u FROM User u WHERE u.UserId = :userId", User.class);
        query.setParameter("userId", userId);
        query.setMaxResults(1);
        return query;
    }
}
```
FILE: GetUserMicroSummaryByIdQuery.jpql | JpqlQuery
```sql
SELECT u FROM User u WHERE u.UserId = :userId
```
FILE: GetUserMicroSummaryByUsernameQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserMicroSummaryByUsernameQuery {

    public static TypedQuery<User> GetUserMicroSummaryByUsernameQuery(EntityManager em, String userAreaCode, String uniqueUsername) {
        TypedQuery<User> query = em.createQuery("SELECT u FROM User u WHERE u.UserAreaCode = :userAreaCode AND u.UniqueUsername = :uniqueUsername", User.class);
        query.setParameter("userAreaCode", userAreaCode);
        query.setParameter("uniqueUsername", uniqueUsername);
        query.setMaxResults(1);
        return query;
    }
}
```
FILE: GetUserMicroSummaryByUsernameQuery.jpql | JpqlQuery
```sql
SELECT u FROM User u WHERE u.UserAreaCode = :userAreaCode AND u.UniqueUsername = :uniqueUsername
```
FILE: GetUserSummaryByIdQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserSummaryByIdQuery {

    public static TypedQuery<User> GetUserSummaryByIdQuery(EntityManager em, Integer userId) {
        TypedQuery<User> query = em.createQuery("SELECT u FROM User u WHERE u.UserId = :userId", User.class);
        query.setParameter("userId", userId);
        query.setMaxResults(1);
        return query;
    }
}
```
FILE: GetUserSummaryByIdQuery.jpql | JpqlQuery
```sql
SELECT u FROM User u WHERE u.UserId = :userId
```
FILE: ValidateUserAccountVerificationByEmailQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class ValidateUserAccountVerificationByEmailQuery {

    public static Query ValidateUserAccountVerificationByEmailQuery(EntityManager em, Integer userId) {
        Query query = em.createQuery("SELECT u.Email FROM User u WHERE u.UserId = :userId");
        query.setParameter("userId", userId);
        query.setMaxResults(1);
        return query;
    }
}
```
FILE: ValidateUserAccountVerificationByEmailQuery.jpql | JpqlQuery
```sql
SELECT u.Email FROM User u WHERE u.UserId = :userId
```
REPORT:
```json
{
  "model": "Claude",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "All classes are placed in the package Cofoundry.Domain.Data, the namespace of the input entities.",
    "Each query file is named after the C# query handler without the Handler suffix (e.g. GetAllActiveLocalesQueryHandler -> GetAllActiveLocalesQuery); its single public static method carries the same name, and the JPQL file carries the same name with the .jpql extension.",
    "WorkFlowStatus.Draft is assumed to be 1 and WorkFlowStatus.Published to be 2 (the enum is not part of the input), used in the ordering of the page version queries and in the draft filter.",
    "The table User is mapped with the name [User] because USER is a reserved word in T-SQL; the schema placeholder {{schema}} is written on every table annotation.",
    "Columns that hold a foreign key are mapped twice: as a basic attribute with the C# property name and as a read-only (@JoinColumn insertable=false, updatable=false) many-to-one/one-to-one association, so that both the FK properties and the navigation properties of the input exist.",
    "Nullable int/short/bit columns are mapped to wrapper types (Integer, Short, Boolean), long to Long, datetime2(7) to java.time.LocalDateTime, binary(32) to byte[], char(n)/varchar/nvarchar to String.",
    "Composite primary keys are mapped with @IdClass using a public static nested id class holding public fields with the same names and types as the @Id attributes.",
    "For handlers that issue more than one database query, the query file holds the primary query of the handler (the one that fetches the main entity); for the elided/commented-out EF queries in the input, the JPQL follows the commented-out query shape and the parameters the handler would need.",
    "First/SingleOrDefault semantics are expressed by setMaxResults(1) on the returned query, and EF Include calls are not translated to fetch joins so that a query returns one row per entity.",
    "The check tool reported level 3 of 3 (files read, compiled, mapping accepted and queries built) with no errors and stated that no query is executed for this task."
  ]
}
```