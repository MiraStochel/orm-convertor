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

    @Id
    @Column(name = "UserAreaCode")
    private String UserAreaCode;

    @Column(name = "Name")
    private String Name;

    public String getUserAreaCode() { return UserAreaCode; }
    public void setUserAreaCode(String value) { UserAreaCode = value; }

    public String getName() { return Name; }
    public void setName(String value) { Name = value; }
}
```

FILE: EmailDomain.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.time.LocalDateTime;

@Entity
@Table(name = "EmailDomain", schema = "{{schema}}")
public class EmailDomain {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "EmailDomainId")
    private Integer EmailDomainId;

    @Column(name = "Name", nullable = false)
    private String Name;

    @Column(name = "NameHash", nullable = false)
    private byte[] NameHash;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    public Integer getEmailDomainId() { return EmailDomainId; }
    public void setEmailDomainId(Integer value) { EmailDomainId = value; }

    public String getName() { return Name; }
    public void setName(String value) { Name = value; }

    public byte[] getNameHash() { return NameHash; }
    public void setNameHash(byte[] value) { NameHash = value; }

    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { CreateDate = value; }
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

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PermissionId")
    private Integer PermissionId;

    @Column(name = "EntityDefinitionCode")
    private String EntityDefinitionCode;

    @Column(name = "PermissionCode", nullable = false)
    private String PermissionCode;

    public Integer getPermissionId() { return PermissionId; }
    public void setPermissionId(Integer value) { PermissionId = value; }

    public String getEntityDefinitionCode() { return EntityDefinitionCode; }
    public void setEntityDefinitionCode(String value) { EntityDefinitionCode = value; }

    public String getPermissionCode() { return PermissionCode; }
    public void setPermissionCode(String value) { PermissionCode = value; }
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

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "RoleId")
    private Integer RoleId;

    @Column(name = "Title", nullable = false)
    private String Title;

    @Column(name = "RoleCode")
    private String RoleCode;

    @Column(name = "UserAreaCode", nullable = false)
    private String UserAreaCode;

    public Integer getRoleId() { return RoleId; }
    public void setRoleId(Integer value) { RoleId = value; }

    public String getTitle() { return Title; }
    public void setTitle(String value) { Title = value; }

    public String getRoleCode() { return RoleCode; }
    public void setRoleCode(String value) { RoleCode = value; }

    public String getUserAreaCode() { return UserAreaCode; }
    public void setUserAreaCode(String value) { UserAreaCode = value; }
}
```

FILE: RolePermission.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;
import java.io.Serializable;
import java.util.Objects;

@Entity
@Table(name = "RolePermission", schema = "{{schema}}")
@IdClass(RolePermission.RolePermissionKey.class)
public class RolePermission {

    @Id
    @Column(name = "RoleId")
    private Integer RoleId;

    @Id
    @Column(name = "PermissionId")
    private Integer PermissionId;

    public Integer getRoleId() { return RoleId; }
    public void setRoleId(Integer value) { RoleId = value; }

    public Integer getPermissionId() { return PermissionId; }
    public void setPermissionId(Integer value) { PermissionId = value; }

    public static class RolePermissionKey implements Serializable {
        private Integer RoleId;
        private Integer PermissionId;

        public RolePermissionKey() {
        }

        @Override
        public boolean equals(Object obj) {
            return obj instanceof RolePermissionKey other
                && Objects.equals(RoleId, other.RoleId)
                && Objects.equals(PermissionId, other.PermissionId);
        }

        @Override
        public int hashCode() {
            return Objects.hash(RoleId, PermissionId);
        }
    }
}
```

FILE: User.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.Column;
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
    @Column(name = "UserId")
    private Integer UserId;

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

    @Column(name = "Username", nullable = false)
    private String Username;

    @Column(name = "UniqueUsername", nullable = false)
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
    private boolean RequirePasswordChange;

    @Column(name = "RoleId", nullable = false)
    private Integer RoleId;

    @ManyToOne
    @JoinColumn(name = "RoleId", insertable = false, updatable = false)
    private Role Role;

    @Column(name = "UserAreaCode", nullable = false)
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
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;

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

    public boolean isRequirePasswordChange() { return RequirePasswordChange; }
    public void setRequirePasswordChange(boolean value) { RequirePasswordChange = value; }

    public Integer getRoleId() { return RoleId; }
    public void setRoleId(Integer value) { RoleId = value; }

    public Role getRole() { return Role; }
    public void setRole(Role value) { Role = value; }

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

    public User getCreator() { return Creator; }
    public void setCreator(User value) { Creator = value; }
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

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "LocaleId")
    private Integer LocaleId;

    @Column(name = "ParentLocaleId")
    private Integer ParentLocaleId;

    @Column(name = "IETFLanguageTag", nullable = false)
    private String IETFLanguageTag;

    @Column(name = "LocaleName", nullable = false)
    private String LocaleName;

    @Column(name = "IsActive", nullable = false)
    private boolean IsActive;

    public Integer getLocaleId() { return LocaleId; }
    public void setLocaleId(Integer value) { LocaleId = value; }

    public Integer getParentLocaleId() { return ParentLocaleId; }
    public void setParentLocaleId(Integer value) { ParentLocaleId = value; }

    public String getIETFLanguageTag() { return IETFLanguageTag; }
    public void setIETFLanguageTag(String value) { IETFLanguageTag = value; }

    public String getLocaleName() { return LocaleName; }
    public void setLocaleName(String value) { LocaleName = value; }

    public boolean isIsActive() { return IsActive; }
    public void setIsActive(boolean value) { IsActive = value; }
}
```

FILE: Tag.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.Column;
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
    @Column(name = "TagId")
    private Integer TagId;

    @Column(name = "TagText", nullable = false)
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

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;
import java.time.LocalDateTime;

@Entity
@Table(name = "ImageAsset", schema = "{{schema}}")
public class ImageAsset {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "ImageAssetId")
    private Integer ImageAssetId;

    @Column(name = "FileName", nullable = false)
    private String FileName;

    @Column(name = "WidthInPixels", nullable = false)
    private int WidthInPixels;

    @Column(name = "HeightInPixels", nullable = false)
    private int HeightInPixels;

    @Column(name = "FileExtension", nullable = false)
    private String FileExtension;

    @Column(name = "FileSizeInBytes", nullable = false)
    private long FileSizeInBytes;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId", nullable = false)
    private int CreatorId;

    @ManyToOne
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;

    @Column(name = "UpdateDate", nullable = false)
    private LocalDateTime UpdateDate;

    @Column(name = "ImageCropAnchorLocationId")
    private Integer DefaultAnchorLocation;

    @Column(name = "UpdaterId", nullable = false)
    private int UpdaterId;

    @Column(name = "Title", nullable = false)
    private String Title;

    @Column(name = "FileUpdateDate", nullable = false)
    private LocalDateTime FileUpdateDate;

    @Column(name = "FileNameOnDisk", nullable = false)
    private String FileNameOnDisk;

    @Column(name = "VerificationToken", nullable = false)
    private String VerificationToken;

    public Integer getImageAssetId() { return ImageAssetId; }
    public void setImageAssetId(Integer value) { ImageAssetId = value; }

    public String getFileName() { return FileName; }
    public void setFileName(String value) { FileName = value; }

    public int getWidthInPixels() { return WidthInPixels; }
    public void setWidthInPixels(int value) { WidthInPixels = value; }

    public int getHeightInPixels() { return HeightInPixels; }
    public void setHeightInPixels(int value) { HeightInPixels = value; }

    public String getFileExtension() { return FileExtension; }
    public void setFileExtension(String value) { FileExtension = value; }

    public long getFileSizeInBytes() { return FileSizeInBytes; }
    public void setFileSizeInBytes(long value) { FileSizeInBytes = value; }

    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { CreateDate = value; }

    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int value) { CreatorId = value; }

    public User getCreator() { return Creator; }
    public void setCreator(User value) { Creator = value; }

    public LocalDateTime getUpdateDate() { return UpdateDate; }
    public void setUpdateDate(LocalDateTime value) { UpdateDate = value; }

    public Integer getDefaultAnchorLocation() { return DefaultAnchorLocation; }
    public void setDefaultAnchorLocation(Integer value) { DefaultAnchorLocation = value; }

    public int getUpdaterId() { return UpdaterId; }
    public void setUpdaterId(int value) { UpdaterId = value; }

    public String getTitle() { return Title; }
    public void setTitle(String value) { Title = value; }

    public LocalDateTime getFileUpdateDate() { return FileUpdateDate; }
    public void setFileUpdateDate(LocalDateTime value) { FileUpdateDate = value; }

    public String getFileNameOnDisk() { return FileNameOnDisk; }
    public void setFileNameOnDisk(String value) { FileNameOnDisk = value; }

    public String getVerificationToken() { return VerificationToken; }
    public void setVerificationToken(String value) { VerificationToken = value; }
}
```

FILE: ImageAssetTag.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;
import java.io.Serializable;
import java.time.LocalDateTime;
import java.util.Objects;

@Entity
@Table(name = "ImageAssetTag", schema = "{{schema}}")
@IdClass(ImageAssetTag.ImageAssetTagKey.class)
public class ImageAssetTag {

    @Id
    @Column(name = "ImageAssetId")
    private Integer ImageAssetId;

    @Id
    @Column(name = "TagId")
    private Integer TagId;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId", nullable = false)
    private int CreatorId;

    public Integer getImageAssetId() { return ImageAssetId; }
    public void setImageAssetId(Integer value) { ImageAssetId = value; }

    public Integer getTagId() { return TagId; }
    public void setTagId(Integer value) { TagId = value; }

    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { CreateDate = value; }

    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int value) { CreatorId = value; }

    public static class ImageAssetTagKey implements Serializable {
        private Integer ImageAssetId;
        private Integer TagId;

        public ImageAssetTagKey() {
        }

        @Override
        public boolean equals(Object obj) {
            return obj instanceof ImageAssetTagKey other
                && Objects.equals(ImageAssetId, other.ImageAssetId)
                && Objects.equals(TagId, other.TagId);
        }

        @Override
        public int hashCode() {
            return Objects.hash(ImageAssetId, TagId);
        }
    }
}
```

FILE: ImageAssetGroup.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.time.LocalDateTime;

@Entity
@Table(name = "ImageAssetGroup", schema = "{{schema}}")
public class ImageAssetGroup {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "ImageAssetGroupId")
    private Integer ImageAssetGroupId;

    @Column(name = "GroupName", nullable = false)
    private String GroupName;

    @Column(name = "ParentImageAssetGroupId")
    private Integer ParentImageAssetGroupId;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId", nullable = false)
    private int CreatorId;

    public Integer getImageAssetGroupId() { return ImageAssetGroupId; }
    public void setImageAssetGroupId(Integer value) { ImageAssetGroupId = value; }

    public String getGroupName() { return GroupName; }
    public void setGroupName(String value) { GroupName = value; }

    public Integer getParentImageAssetGroupId() { return ParentImageAssetGroupId; }
    public void setParentImageAssetGroupId(Integer value) { ParentImageAssetGroupId = value; }

    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { CreateDate = value; }

    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int value) { CreatorId = value; }
}
```

FILE: ImageAssetGroupItem.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;
import java.io.Serializable;
import java.time.LocalDateTime;
import java.util.Objects;

@Entity
@Table(name = "ImageAssetGroupItem", schema = "{{schema}}")
@IdClass(ImageAssetGroupItem.ImageAssetGroupItemKey.class)
public class ImageAssetGroupItem {

    @Id
    @Column(name = "ImageAssetId")
    private Integer ImageAssetId;

    @Id
    @Column(name = "ImageAssetGroupId")
    private Integer ImageAssetGroupId;

    @Column(name = "CreatorId", nullable = false)
    private int CreatorId;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "Ordering", nullable = false)
    private int Ordering;

    public Integer getImageAssetId() { return ImageAssetId; }
    public void setImageAssetId(Integer value) { ImageAssetId = value; }

    public Integer getImageAssetGroupId() { return ImageAssetGroupId; }
    public void setImageAssetGroupId(Integer value) { ImageAssetGroupId = value; }

    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int value) { CreatorId = value; }

    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { CreateDate = value; }

    public int getOrdering() { return Ordering; }
    public void setOrdering(int value) { Ordering = value; }

    public static class ImageAssetGroupItemKey implements Serializable {
        private Integer ImageAssetId;
        private Integer ImageAssetGroupId;

        public ImageAssetGroupItemKey() {
        }

        @Override
        public boolean equals(Object obj) {
            return obj instanceof ImageAssetGroupItemKey other
                && Objects.equals(ImageAssetId, other.ImageAssetId)
                && Objects.equals(ImageAssetGroupId, other.ImageAssetGroupId);
        }

        @Override
        public int hashCode() {
            return Objects.hash(ImageAssetId, ImageAssetGroupId);
        }
    }
}
```

FILE: PageDirectory.java | JavaEntity
```java
package Cofoundry.Domain.Data;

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
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "PageDirectory", schema = "{{schema}}")
public class PageDirectory {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageDirectoryId")
    private Integer PageDirectoryId;

    @Column(name = "ParentPageDirectoryId")
    private Integer ParentPageDirectoryId;

    @Column(name = "Name")
    private String Name;

    @Column(name = "UrlPath", nullable = false)
    private String UrlPath;

    @Column(name = "AccessRuleViolationActionId", nullable = false)
    private int AccessRuleViolationActionId;

    @Column(name = "UserAreaCodeForSignInRedirect")
    private String UserAreaCodeForSignInRedirect;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId", nullable = false)
    private int CreatorId;

    @ManyToOne
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;

    @OneToMany(mappedBy = "PageDirectory")
    private List<Page> Pages = new ArrayList<>();

    @OneToMany(mappedBy = "PageDirectory")
    private List<PageDirectoryAccessRule> AccessRules = new ArrayList<>();

    @OneToMany(mappedBy = "PageDirectory")
    private List<PageDirectoryLocale> PageDirectoryLocales = new ArrayList<>();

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

    public int getAccessRuleViolationActionId() { return AccessRuleViolationActionId; }
    public void setAccessRuleViolationActionId(int value) { AccessRuleViolationActionId = value; }

    public String getUserAreaCodeForSignInRedirect() { return UserAreaCodeForSignInRedirect; }
    public void setUserAreaCodeForSignInRedirect(String value) { UserAreaCodeForSignInRedirect = value; }

    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { CreateDate = value; }

    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int value) { CreatorId = value; }

    public User getCreator() { return Creator; }
    public void setCreator(User value) { Creator = value; }

    public List<Page> getPages() { return Pages; }
    public void setPages(List<Page> value) { Pages = value; }

    public List<PageDirectoryAccessRule> getAccessRules() { return AccessRules; }
    public void setAccessRules(List<PageDirectoryAccessRule> value) { AccessRules = value; }

    public List<PageDirectoryLocale> getPageDirectoryLocales() { return PageDirectoryLocales; }
    public void setPageDirectoryLocales(List<PageDirectoryLocale> value) { PageDirectoryLocales = value; }

    public PageDirectoryPath getPageDirectoryPath() { return PageDirectoryPath; }
    public void setPageDirectoryPath(PageDirectoryPath value) { PageDirectoryPath = value; }
}
```

FILE: PageDirectoryClosure.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;
import java.io.Serializable;
import java.util.Objects;

@Entity
@Table(name = "PageDirectoryClosure", schema = "{{schema}}")
@IdClass(PageDirectoryClosure.PageDirectoryClosureKey.class)
public class PageDirectoryClosure {

    @Id
    @Column(name = "AncestorPageDirectoryId")
    private Integer AncestorPageDirectoryId;

    @ManyToOne
    @JoinColumn(name = "AncestorPageDirectoryId", insertable = false, updatable = false)
    private PageDirectory AncestorPageDirectory;

    @Id
    @Column(name = "DescendantPageDirectoryId")
    private Integer DescendantPageDirectoryId;

    @Column(name = "Distance", nullable = false)
    private int Distance;

    public Integer getAncestorPageDirectoryId() { return AncestorPageDirectoryId; }
    public void setAncestorPageDirectoryId(Integer value) { AncestorPageDirectoryId = value; }

    public PageDirectory getAncestorPageDirectory() { return AncestorPageDirectory; }
    public void setAncestorPageDirectory(PageDirectory value) { AncestorPageDirectory = value; }

    public Integer getDescendantPageDirectoryId() { return DescendantPageDirectoryId; }
    public void setDescendantPageDirectoryId(Integer value) { DescendantPageDirectoryId = value; }

    public int getDistance() { return Distance; }
    public void setDistance(int value) { Distance = value; }

    public static class PageDirectoryClosureKey implements Serializable {
        private Integer AncestorPageDirectoryId;
        private Integer DescendantPageDirectoryId;

        public PageDirectoryClosureKey() {
        }

        @Override
        public boolean equals(Object obj) {
            return obj instanceof PageDirectoryClosureKey other
                && Objects.equals(AncestorPageDirectoryId, other.AncestorPageDirectoryId)
                && Objects.equals(DescendantPageDirectoryId, other.DescendantPageDirectoryId);
        }

        @Override
        public int hashCode() {
            return Objects.hash(AncestorPageDirectoryId, DescendantPageDirectoryId);
        }
    }
}
```

FILE: PageDirectoryPath.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.MapsId;
import jakarta.persistence.OneToOne;
import jakarta.persistence.Table;

@Entity
@Table(name = "PageDirectoryPath", schema = "{{schema}}")
public class PageDirectoryPath {

    @Id
    @Column(name = "PageDirectoryId")
    private Integer PageDirectoryId;

    @OneToOne(optional = false)
    @MapsId
    @JoinColumn(name = "PageDirectoryId")
    private PageDirectory PageDirectory;

    @Column(name = "FullUrlPath", nullable = false)
    private String FullUrlPath;

    @Column(name = "Depth", nullable = false)
    private int Depth;

    public Integer getPageDirectoryId() { return PageDirectoryId; }
    public void setPageDirectoryId(Integer value) { PageDirectoryId = value; }

    public PageDirectory getPageDirectory() { return PageDirectory; }
    public void setPageDirectory(PageDirectory value) { PageDirectory = value; }

    public String getFullUrlPath() { return FullUrlPath; }
    public void setFullUrlPath(String value) { FullUrlPath = value; }

    public int getDepth() { return Depth; }
    public void setDepth(int value) { Depth = value; }
}
```

FILE: PageDirectoryLocale.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.Column;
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
    @Column(name = "PageDirectoryLocaleId")
    private Integer PageDirectoryLocaleId;

    @Column(name = "PageDirectoryId", nullable = false)
    private int PageDirectoryId;

    @ManyToOne
    @JoinColumn(name = "PageDirectoryId", insertable = false, updatable = false)
    private PageDirectory PageDirectory;

    @Column(name = "LocaleId", nullable = false)
    private int LocaleId;

    @Column(name = "UrlPath", nullable = false)
    private String UrlPath;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId", nullable = false)
    private int CreatorId;

    public Integer getPageDirectoryLocaleId() { return PageDirectoryLocaleId; }
    public void setPageDirectoryLocaleId(Integer value) { PageDirectoryLocaleId = value; }

    public int getPageDirectoryId() { return PageDirectoryId; }
    public void setPageDirectoryId(int value) { PageDirectoryId = value; }

    public PageDirectory getPageDirectory() { return PageDirectory; }
    public void setPageDirectory(PageDirectory value) { PageDirectory = value; }

    public int getLocaleId() { return LocaleId; }
    public void setLocaleId(int value) { LocaleId = value; }

    public String getUrlPath() { return UrlPath; }
    public void setUrlPath(String value) { UrlPath = value; }

    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { CreateDate = value; }

    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int value) { CreatorId = value; }
}
```

FILE: PageDirectoryAccessRule.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.Column;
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
    @Column(name = "PageDirectoryAccessRuleId")
    private Integer PageDirectoryAccessRuleId;

    @Column(name = "PageDirectoryId", nullable = false)
    private int PageDirectoryId;

    @ManyToOne
    @JoinColumn(name = "PageDirectoryId", insertable = false, updatable = false)
    private PageDirectory PageDirectory;

    @Column(name = "UserAreaCode", nullable = false)
    private String UserAreaCode;

    @Column(name = "RoleId")
    private Integer RoleId;

    @Column(name = "CreatorId", nullable = false)
    private int CreatorId;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    public Integer getPageDirectoryAccessRuleId() { return PageDirectoryAccessRuleId; }
    public void setPageDirectoryAccessRuleId(Integer value) { PageDirectoryAccessRuleId = value; }

    public int getPageDirectoryId() { return PageDirectoryId; }
    public void setPageDirectoryId(int value) { PageDirectoryId = value; }

    public PageDirectory getPageDirectory() { return PageDirectory; }
    public void setPageDirectory(PageDirectory value) { PageDirectory = value; }

    public String getUserAreaCode() { return UserAreaCode; }
    public void setUserAreaCode(String value) { UserAreaCode = value; }

    public Integer getRoleId() { return RoleId; }
    public void setRoleId(Integer value) { RoleId = value; }

    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int value) { CreatorId = value; }

    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { CreateDate = value; }
}
```

FILE: PageTemplate.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.Column;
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
    @Column(name = "PageTemplateId")
    private Integer PageTemplateId;

    @Column(name = "FileName", nullable = false)
    private String FileName;

    @Column(name = "Description")
    private String Description;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "FullPath", nullable = false)
    private String FullPath;

    @Column(name = "Name", nullable = false)
    private String Name;

    @Column(name = "CustomEntityDefinitionCode")
    private String CustomEntityDefinitionCode;

    @Column(name = "CustomEntityModelType")
    private String CustomEntityModelType;

    @Column(name = "PageTypeId", nullable = false)
    private int PageTypeId;

    @Column(name = "IsArchived", nullable = false)
    private boolean IsArchived;

    @Column(name = "UpdateDate", nullable = false)
    private LocalDateTime UpdateDate;

    @OneToMany(mappedBy = "PageTemplate")
    private List<PageTemplateRegion> PageTemplateRegions = new ArrayList<>();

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

    public int getPageTypeId() { return PageTypeId; }
    public void setPageTypeId(int value) { PageTypeId = value; }

    public boolean isIsArchived() { return IsArchived; }
    public void setIsArchived(boolean value) { IsArchived = value; }

    public LocalDateTime getUpdateDate() { return UpdateDate; }
    public void setUpdateDate(LocalDateTime value) { UpdateDate = value; }

    public List<PageTemplateRegion> getPageTemplateRegions() { return PageTemplateRegions; }
    public void setPageTemplateRegions(List<PageTemplateRegion> value) { PageTemplateRegions = value; }
}
```

FILE: PageTemplateRegion.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;
import java.time.LocalDateTime;

@Entity
@Table(name = "PageTemplateRegion", schema = "{{schema}}")
public class PageTemplateRegion {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageTemplateRegionId")
    private Integer PageTemplateRegionId;

    @Column(name = "PageTemplateId", nullable = false)
    private int PageTemplateId;

    @ManyToOne
    @JoinColumn(name = "PageTemplateId", insertable = false, updatable = false)
    private PageTemplate PageTemplate;

    @Column(name = "Name", nullable = false)
    private String Name;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "IsCustomEntityRegion", nullable = false)
    private boolean IsCustomEntityRegion;

    @Column(name = "UpdateDate", nullable = false)
    private LocalDateTime UpdateDate;

    public Integer getPageTemplateRegionId() { return PageTemplateRegionId; }
    public void setPageTemplateRegionId(Integer value) { PageTemplateRegionId = value; }

    public int getPageTemplateId() { return PageTemplateId; }
    public void setPageTemplateId(int value) { PageTemplateId = value; }

    public PageTemplate getPageTemplate() { return PageTemplate; }
    public void setPageTemplate(PageTemplate value) { PageTemplate = value; }

    public String getName() { return Name; }
    public void setName(String value) { Name = value; }

    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { CreateDate = value; }

    public boolean isIsCustomEntityRegion() { return IsCustomEntityRegion; }
    public void setIsCustomEntityRegion(boolean value) { IsCustomEntityRegion = value; }

    public LocalDateTime getUpdateDate() { return UpdateDate; }
    public void setUpdateDate(LocalDateTime value) { UpdateDate = value; }
}
```

FILE: PageBlockType.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.Column;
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
    @Column(name = "PageBlockTypeId")
    private Integer PageBlockTypeId;

    @Column(name = "Name", nullable = false)
    private String Name;

    @Column(name = "Description")
    private String Description;

    @Column(name = "FileName", nullable = false)
    private String FileName;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "IsArchived", nullable = false)
    private boolean IsArchived;

    @Column(name = "UpdateDate", nullable = false)
    private LocalDateTime UpdateDate;

    @OneToMany(mappedBy = "PageBlockType")
    private List<PageBlockTypeTemplate> PageBlockTemplates = new ArrayList<>();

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

    public boolean isIsArchived() { return IsArchived; }
    public void setIsArchived(boolean value) { IsArchived = value; }

    public LocalDateTime getUpdateDate() { return UpdateDate; }
    public void setUpdateDate(LocalDateTime value) { UpdateDate = value; }

    public List<PageBlockTypeTemplate> getPageBlockTemplates() { return PageBlockTemplates; }
    public void setPageBlockTemplates(List<PageBlockTypeTemplate> value) { PageBlockTemplates = value; }
}
```

FILE: PageBlockTypeTemplate.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.Column;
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
    @Column(name = "PageBlockTypeTemplateId")
    private Integer PageBlockTypeTemplateId;

    @Column(name = "PageBlockTypeId", nullable = false)
    private int PageBlockTypeId;

    @ManyToOne
    @JoinColumn(name = "PageBlockTypeId", insertable = false, updatable = false)
    private PageBlockType PageBlockType;

    @Column(name = "Name", nullable = false)
    private String Name;

    @Column(name = "FileName", nullable = false)
    private String FileName;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "Description")
    private String Description;

    public Integer getPageBlockTypeTemplateId() { return PageBlockTypeTemplateId; }
    public void setPageBlockTypeTemplateId(Integer value) { PageBlockTypeTemplateId = value; }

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

FILE: Page.java | JavaEntity
```java
package Cofoundry.Domain.Data;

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
@Table(name = "Page", schema = "{{schema}}")
public class Page {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageId")
    private Integer PageId;

    @Column(name = "PageDirectoryId", nullable = false)
    private int PageDirectoryId;

    @ManyToOne
    @JoinColumn(name = "PageDirectoryId", insertable = false, updatable = false)
    private PageDirectory PageDirectory;

    @Column(name = "LocaleId")
    private Integer LocaleId;

    @Column(name = "UrlPath", nullable = false)
    private String UrlPath;

    @Column(name = "PageTypeId", nullable = false)
    private int PageTypeId;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId", nullable = false)
    private int CreatorId;

    @ManyToOne
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;

    @Column(name = "CustomEntityDefinitionCode")
    private String CustomEntityDefinitionCode;

    @Column(name = "PublishStatusCode", nullable = false)
    private String PublishStatusCode;

    @Column(name = "PublishDate")
    private LocalDateTime PublishDate;

    @Column(name = "AccessRuleViolationActionId", nullable = false)
    private int AccessRuleViolationActionId;

    @Column(name = "UserAreaCodeForSignInRedirect")
    private String UserAreaCodeForSignInRedirect;

    @Column(name = "LastPublishDate")
    private LocalDateTime LastPublishDate;

    @OneToMany(mappedBy = "Page")
    private List<PageTag> PageTags = new ArrayList<>();

    @OneToMany(mappedBy = "Page")
    private List<PageAccessRule> AccessRules = new ArrayList<>();

    public Integer getPageId() { return PageId; }
    public void setPageId(Integer value) { PageId = value; }

    public int getPageDirectoryId() { return PageDirectoryId; }
    public void setPageDirectoryId(int value) { PageDirectoryId = value; }

    public PageDirectory getPageDirectory() { return PageDirectory; }
    public void setPageDirectory(PageDirectory value) { PageDirectory = value; }

    public Integer getLocaleId() { return LocaleId; }
    public void setLocaleId(Integer value) { LocaleId = value; }

    public String getUrlPath() { return UrlPath; }
    public void setUrlPath(String value) { UrlPath = value; }

    public int getPageTypeId() { return PageTypeId; }
    public void setPageTypeId(int value) { PageTypeId = value; }

    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { CreateDate = value; }

    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int value) { CreatorId = value; }

    public User getCreator() { return Creator; }
    public void setCreator(User value) { Creator = value; }

    public String getCustomEntityDefinitionCode() { return CustomEntityDefinitionCode; }
    public void setCustomEntityDefinitionCode(String value) { CustomEntityDefinitionCode = value; }

    public String getPublishStatusCode() { return PublishStatusCode; }
    public void setPublishStatusCode(String value) { PublishStatusCode = value; }

    public LocalDateTime getPublishDate() { return PublishDate; }
    public void setPublishDate(LocalDateTime value) { PublishDate = value; }

    public int getAccessRuleViolationActionId() { return AccessRuleViolationActionId; }
    public void setAccessRuleViolationActionId(int value) { AccessRuleViolationActionId = value; }

    public String getUserAreaCodeForSignInRedirect() { return UserAreaCodeForSignInRedirect; }
    public void setUserAreaCodeForSignInRedirect(String value) { UserAreaCodeForSignInRedirect = value; }

    public LocalDateTime getLastPublishDate() { return LastPublishDate; }
    public void setLastPublishDate(LocalDateTime value) { LastPublishDate = value; }

    public List<PageTag> getPageTags() { return PageTags; }
    public void setPageTags(List<PageTag> value) { PageTags = value; }

    public List<PageAccessRule> getAccessRules() { return AccessRules; }
    public void setAccessRules(List<PageAccessRule> value) { AccessRules = value; }
}
```

FILE: PageAccessRule.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.Column;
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
    @Column(name = "PageAccessRuleId")
    private Integer PageAccessRuleId;

    @Column(name = "PageId", nullable = false)
    private int PageId;

    @ManyToOne
    @JoinColumn(name = "PageId", insertable = false, updatable = false)
    private Page Page;

    @Column(name = "UserAreaCode", nullable = false)
    private String UserAreaCode;

    @Column(name = "RoleId")
    private Integer RoleId;

    @Column(name = "CreatorId", nullable = false)
    private int CreatorId;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    public Integer getPageAccessRuleId() { return PageAccessRuleId; }
    public void setPageAccessRuleId(Integer value) { PageAccessRuleId = value; }

    public int getPageId() { return PageId; }
    public void setPageId(int value) { PageId = value; }

    public Page getPage() { return Page; }
    public void setPage(Page value) { Page = value; }

    public String getUserAreaCode() { return UserAreaCode; }
    public void setUserAreaCode(String value) { UserAreaCode = value; }

    public Integer getRoleId() { return RoleId; }
    public void setRoleId(Integer value) { RoleId = value; }

    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int value) { CreatorId = value; }

    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { CreateDate = value; }
}
```

FILE: PageTag.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;
import java.io.Serializable;
import java.time.LocalDateTime;
import java.util.Objects;

@Entity
@Table(name = "PageTag", schema = "{{schema}}")
@IdClass(PageTag.PageTagKey.class)
public class PageTag {

    @Id
    @Column(name = "PageId")
    private Integer PageId;

    @ManyToOne
    @JoinColumn(name = "PageId", insertable = false, updatable = false)
    private Page Page;

    @Id
    @Column(name = "TagId")
    private Integer TagId;

    @ManyToOne
    @JoinColumn(name = "TagId", insertable = false, updatable = false)
    private Tag Tag;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId", nullable = false)
    private int CreatorId;

    public Integer getPageId() { return PageId; }
    public void setPageId(Integer value) { PageId = value; }

    public Page getPage() { return Page; }
    public void setPage(Page value) { Page = value; }

    public Integer getTagId() { return TagId; }
    public void setTagId(Integer value) { TagId = value; }

    public Tag getTag() { return Tag; }
    public void setTag(Tag value) { Tag = value; }

    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { CreateDate = value; }

    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int value) { CreatorId = value; }

    public static class PageTagKey implements Serializable {
        private Integer PageId;
        private Integer TagId;

        public PageTagKey() {
        }

        @Override
        public boolean equals(Object obj) {
            return obj instanceof PageTagKey other
                && Objects.equals(PageId, other.PageId)
                && Objects.equals(TagId, other.TagId);
        }

        @Override
        public int hashCode() {
            return Objects.hash(PageId, TagId);
        }
    }
}
```

FILE: PageGroup.java | JavaEntity
```java
package Cofoundry.Domain.Data;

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
    @Column(name = "PageGroupId")
    private Integer PageGroupId;

    @Column(name = "GroupName", nullable = false)
    private String GroupName;

    @Column(name = "ParentPageGroupId")
    private Integer ParentGroupId;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId", nullable = false)
    private int CreatorId;

    @ManyToOne
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;

    @OneToMany(mappedBy = "PageGroup")
    private List<PageGroupItem> PageGroupItems = new ArrayList<>();

    public Integer getPageGroupId() { return PageGroupId; }
    public void setPageGroupId(Integer value) { PageGroupId = value; }

    public String getGroupName() { return GroupName; }
    public void setGroupName(String value) { GroupName = value; }

    public Integer getParentGroupId() { return ParentGroupId; }
    public void setParentGroupId(Integer value) { ParentGroupId = value; }

    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { CreateDate = value; }

    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int value) { CreatorId = value; }

    public User getCreator() { return Creator; }
    public void setCreator(User value) { Creator = value; }

    public List<PageGroupItem> getPageGroupItems() { return PageGroupItems; }
    public void setPageGroupItems(List<PageGroupItem> value) { PageGroupItems = value; }
}
```

FILE: PageGroupItem.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;
import java.io.Serializable;
import java.time.LocalDateTime;
import java.util.Objects;

@Entity
@Table(name = "PageGroupItem", schema = "{{schema}}")
@IdClass(PageGroupItem.PageGroupItemKey.class)
public class PageGroupItem {

    @Id
    @Column(name = "PageId")
    private Integer PageId;

    @ManyToOne
    @JoinColumn(name = "PageId", insertable = false, updatable = false)
    private Page Page;

    @Id
    @Column(name = "PageGroupId")
    private Integer PageGroupId;

    @ManyToOne
    @JoinColumn(name = "PageGroupId", insertable = false, updatable = false)
    private PageGroup PageGroup;

    @Column(name = "Ordering", nullable = false)
    private int Ordering;

    @Column(name = "CreatorId", nullable = false)
    private int CreatorId;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    public Integer getPageId() { return PageId; }
    public void setPageId(Integer value) { PageId = value; }

    public Page getPage() { return Page; }
    public void setPage(Page value) { Page = value; }

    public Integer getPageGroupId() { return PageGroupId; }
    public void setPageGroupId(Integer value) { PageGroupId = value; }

    public PageGroup getPageGroup() { return PageGroup; }
    public void setPageGroup(PageGroup value) { PageGroup = value; }

    public int getOrdering() { return Ordering; }
    public void setOrdering(int value) { Ordering = value; }

    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int value) { CreatorId = value; }

    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { CreateDate = value; }

    public static class PageGroupItemKey implements Serializable {
        private Integer PageId;
        private Integer PageGroupId;

        public PageGroupItemKey() {
        }

        @Override
        public boolean equals(Object obj) {
            return obj instanceof PageGroupItemKey other
                && Objects.equals(PageId, other.PageId)
                && Objects.equals(PageGroupId, other.PageGroupId);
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

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;
import java.io.Serializable;
import java.util.Objects;

@Entity
@Table(name = "PagePublishStatusQuery", schema = "{{schema}}")
@IdClass(PagePublishStatusQuery.PagePublishStatusQueryKey.class)
public class PagePublishStatusQuery {

    @Id
    @Column(name = "PageId")
    private Integer PageId;

    @ManyToOne
    @JoinColumn(name = "PageId", insertable = false, updatable = false)
    private Page Page;

    @Id
    @Column(name = "PublishStatusQueryId")
    private Short PublishStatusQueryId;

    @Column(name = "PageVersionId", nullable = false)
    private int PageVersionId;

    @ManyToOne
    @JoinColumn(name = "PageVersionId", insertable = false, updatable = false)
    private PageVersion PageVersion;

    public Integer getPageId() { return PageId; }
    public void setPageId(Integer value) { PageId = value; }

    public Page getPage() { return Page; }
    public void setPage(Page value) { Page = value; }

    public Short getPublishStatusQueryId() { return PublishStatusQueryId; }
    public void setPublishStatusQueryId(Short value) { PublishStatusQueryId = value; }

    public int getPageVersionId() { return PageVersionId; }
    public void setPageVersionId(int value) { PageVersionId = value; }

    public PageVersion getPageVersion() { return PageVersion; }
    public void setPageVersion(PageVersion value) { PageVersion = value; }

    public static class PagePublishStatusQueryKey implements Serializable {
        private Integer PageId;
        private Short PublishStatusQueryId;

        public PagePublishStatusQueryKey() {
        }

        @Override
        public boolean equals(Object obj) {
            return obj instanceof PagePublishStatusQueryKey other
                && Objects.equals(PageId, other.PageId)
                && Objects.equals(PublishStatusQueryId, other.PublishStatusQueryId);
        }

        @Override
        public int hashCode() {
            return Objects.hash(PageId, PublishStatusQueryId);
        }
    }
}
```

FILE: PageVersion.java | JavaEntity
```java
package Cofoundry.Domain.Data;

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
@Table(name = "PageVersion", schema = "{{schema}}")
public class PageVersion {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageVersionId")
    private Integer PageVersionId;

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

    @Column(name = "Title", nullable = false)
    private String Title;

    @Column(name = "MetaDescription")
    private String MetaDescription;

    @Column(name = "WorkFlowStatusId", nullable = false)
    private int WorkFlowStatusId;

    @Column(name = "ExcludeFromSitemap", nullable = false)
    private boolean ExcludeFromSitemap;

    @Column(name = "OpenGraphTitle")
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
    private List<PagePublishStatusQuery> PagePublishStatusQueries = new ArrayList<>();

    public Integer getPageVersionId() { return PageVersionId; }
    public void setPageVersionId(Integer value) { PageVersionId = value; }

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

    public boolean isExcludeFromSitemap() { return ExcludeFromSitemap; }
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
}
```

FILE: PageVersionBlock.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.Column;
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
    @Column(name = "PageVersionBlockId")
    private Integer PageVersionBlockId;

    @Column(name = "PageVersionId", nullable = false)
    private int PageVersionId;

    @ManyToOne
    @JoinColumn(name = "PageVersionId", insertable = false, updatable = false)
    private PageVersion PageVersion;

    @Column(name = "PageTemplateRegionId", nullable = false)
    private int PageTemplateRegionId;

    @Column(name = "PageBlockTypeId", nullable = false)
    private int PageBlockTypeId;

    @ManyToOne
    @JoinColumn(name = "PageBlockTypeId", insertable = false, updatable = false)
    private PageBlockType PageBlockType;

    @Column(name = "SerializedData", nullable = false)
    private String SerializedData;

    @Column(name = "Ordering", nullable = false)
    private int Ordering;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId", nullable = false)
    private int CreatorId;

    @Column(name = "UpdateDate", nullable = false)
    private LocalDateTime UpdateDate;

    @Column(name = "PageBlockTypeTemplateId")
    private Integer PageBlockTypeTemplateId;

    public Integer getPageVersionBlockId() { return PageVersionBlockId; }
    public void setPageVersionBlockId(Integer value) { PageVersionBlockId = value; }

    public int getPageVersionId() { return PageVersionId; }
    public void setPageVersionId(int value) { PageVersionId = value; }

    public PageVersion getPageVersion() { return PageVersion; }
    public void setPageVersion(PageVersion value) { PageVersion = value; }

    public int getPageTemplateRegionId() { return PageTemplateRegionId; }
    public void setPageTemplateRegionId(int value) { PageTemplateRegionId = value; }

    public int getPageBlockTypeId() { return PageBlockTypeId; }
    public void setPageBlockTypeId(int value) { PageBlockTypeId = value; }

    public PageBlockType getPageBlockType() { return PageBlockType; }
    public void setPageBlockType(PageBlockType value) { PageBlockType = value; }

    public String getSerializedData() { return SerializedData; }
    public void setSerializedData(String value) { SerializedData = value; }

    public int getOrdering() { return Ordering; }
    public void setOrdering(int value) { Ordering = value; }

    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { CreateDate = value; }

    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int value) { CreatorId = value; }

    public LocalDateTime getUpdateDate() { return UpdateDate; }
    public void setUpdateDate(LocalDateTime value) { UpdateDate = value; }

    public Integer getPageBlockTypeTemplateId() { return PageBlockTypeTemplateId; }
    public void setPageBlockTypeTemplateId(Integer value) { PageBlockTypeTemplateId = value; }
}
```

FILE: GetUserByUniqueUsernameQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetUserByUniqueUsernameQuery {

    public static TypedQuery<User> getUserByUniqueUsername(EntityManager em, String userAreaCode, String uniqueUsername) {
        return em.createQuery(
                "select u from User u where u.UserAreaCode = :userAreaCode and u.IsSystemAccount = false and u.DeletedDate is null and u.DeactivatedDate is null and u.UniqueUsername = :uniqueUsername",
                User.class)
            .setParameter("userAreaCode", userAreaCode)
            .setParameter("uniqueUsername", uniqueUsername);
    }
}
```

FILE: GetUserByUniqueUsername.jpql | JpqlQuery
```jpql
select u from User u where u.UserAreaCode = :userAreaCode and u.IsSystemAccount = false and u.DeletedDate is null and u.DeactivatedDate is null and u.UniqueUsername = :uniqueUsername
```

FILE: GetAllActiveLocalesQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetAllActiveLocalesQuery {

    public static TypedQuery<Locale> getAllActiveLocales(EntityManager em) {
        return em.createQuery(
                "select l from Locale l where l.IsActive = true order by l.LocaleName",
                Locale.class);
    }
}
```

FILE: GetAllActiveLocales.jpql | JpqlQuery
```jpql
select l from Locale l where l.IsActive = true order by l.LocaleName
```

FILE: GetAllPageBlockTypeSummariesQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetAllPageBlockTypeSummariesQuery {

    public static TypedQuery<PageBlockType> getAllPageBlockTypeSummaries(EntityManager em) {
        return em.createQuery(
                "select distinct t from PageBlockType t left join fetch t.PageBlockTemplates where t.IsArchived = false order by t.Name",
                PageBlockType.class);
    }
}
```

FILE: GetAllPageBlockTypeSummaries.jpql | JpqlQuery
```jpql
select distinct t from PageBlockType t left join fetch t.PageBlockTemplates where t.IsArchived = false order by t.Name
```

FILE: GetAllPageDirectoryRoutesQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetAllPageDirectoryRoutesQuery {

    public static TypedQuery<PageDirectory> getAllPageDirectoryRoutes(EntityManager em) {
        return em.createQuery(
                "select distinct d from PageDirectory d left join fetch d.AccessRules left join fetch d.PageDirectoryLocales",
                PageDirectory.class);
    }
}
```

FILE: GetAllPageDirectoryRoutes.jpql | JpqlQuery
```jpql
select distinct d from PageDirectory d left join fetch d.AccessRules left join fetch d.PageDirectoryLocales
```

FILE: GetAllPageGroupMicroSummariesQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class GetAllPageGroupMicroSummariesQuery {

    public static Query getAllPageGroupMicroSummaries(EntityManager em) {
        return em.createQuery(
                "select g.GroupName, g.PageGroupId, g.ParentGroupId from PageGroup g order by g.GroupName");
    }
}
```

FILE: GetAllPageGroupMicroSummaries.jpql | JpqlQuery
```jpql
select g.GroupName, g.PageGroupId, g.ParentGroupId from PageGroup g order by g.GroupName
```

FILE: GetAllPageGroupSummariesQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class GetAllPageGroupSummariesQuery {

    public static Query getAllPageGroupSummaries(EntityManager em) {
        return em.createQuery(
                "select g, g.Creator, size(g.PageGroupItems) from PageGroup g order by g.GroupName");
    }
}
```

FILE: GetAllPageGroupSummaries.jpql | JpqlQuery
```jpql
select g, g.Creator, size(g.PageGroupItems) from PageGroup g order by g.GroupName
```

FILE: GetAllPageTemplateMicroSummariesQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetAllPageTemplateMicroSummariesQuery {

    public static TypedQuery<PageTemplate> getAllPageTemplateMicroSummaries(EntityManager em) {
        return em.createQuery(
                "select t from PageTemplate t where t.IsArchived = false order by t.FileName",
                PageTemplate.class);
    }
}
```

FILE: GetAllPageTemplateMicroSummaries.jpql | JpqlQuery
```jpql
select t from PageTemplate t where t.IsArchived = false order by t.FileName
```

FILE: GetPageAccessRuleSetDetailsByPageIdQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetPageAccessRuleSetDetailsByPageIdQuery {

    public static TypedQuery<Page> getPageAccessRuleSetDetailsByPageId(EntityManager em, int pageId) {
        return em.createQuery(
                "select distinct p from Page p left join fetch p.AccessRules where p.PageId = :pageId",
                Page.class)
            .setParameter("pageId", pageId);
    }
}
```

FILE: GetPageAccessRuleSetDetailsByPageId.jpql | JpqlQuery
```jpql
select distinct p from Page p left join fetch p.AccessRules where p.PageId = :pageId
```

FILE: GetPageAccessRuleSetInheritedRulesQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetPageAccessRuleSetInheritedRulesQuery {

    public static TypedQuery<PageDirectoryClosure> getPageAccessRuleSetInheritedRules(EntityManager em, int pageDirectoryId) {
        return em.createQuery(
                "select distinct c from PageDirectoryClosure c join fetch c.AncestorPageDirectory a left join fetch a.AccessRules left join fetch a.PageDirectoryPath where c.DescendantPageDirectoryId = :pageDirectoryId and exists (select r from PageDirectoryAccessRule r where r.PageDirectoryId = c.AncestorPageDirectoryId) order by c.Distance desc",
                PageDirectoryClosure.class)
            .setParameter("pageDirectoryId", pageDirectoryId);
    }
}
```

FILE: GetPageAccessRuleSetInheritedRules.jpql | JpqlQuery
```jpql
select distinct c from PageDirectoryClosure c join fetch c.AncestorPageDirectory a left join fetch a.AccessRules left join fetch a.PageDirectoryPath where c.DescendantPageDirectoryId = :pageDirectoryId and exists (select r from PageDirectoryAccessRule r where r.PageDirectoryId = c.AncestorPageDirectoryId) order by c.Distance desc
```

FILE: GetPageVersionByIdQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetPageVersionByIdQuery {

    public static TypedQuery<PageVersion> getPageVersionById(EntityManager em, int id) {
        return em.createQuery(
                "select v from PageVersion v left join fetch v.Creator left join fetch v.PageTemplate left join fetch v.Page p left join fetch p.Creator left join fetch p.PageTags pt left join fetch pt.Tag left join fetch v.OpenGraphImageAsset oi left join fetch oi.Creator where v.PageTemplate.IsArchived = false and v.PageId = :id order by case when v.WorkFlowStatusId = 1 then 1 else 0 end desc, case when v.WorkFlowStatusId = 2 then 1 else 0 end desc, v.CreateDate desc",
                PageVersion.class)
            .setParameter("id", id);
    }
}
```

FILE: GetPageVersionById.jpql | JpqlQuery
```jpql
select v from PageVersion v left join fetch v.Creator left join fetch v.PageTemplate left join fetch v.Page p left join fetch p.Creator left join fetch p.PageTags pt left join fetch pt.Tag left join fetch v.OpenGraphImageAsset oi left join fetch oi.Creator where v.PageTemplate.IsArchived = false and v.PageId = :id order by case when v.WorkFlowStatusId = 1 then 1 else 0 end desc, case when v.WorkFlowStatusId = 2 then 1 else 0 end desc, v.CreateDate desc
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetPageDirectoryAccessDetailsByPageDirectoryIdQuery {

    public static TypedQuery<PageDirectory> getPageDirectoryAccessDetailsByPageDirectoryId(EntityManager em, int pageDirectoryId) {
        return em.createQuery(
                "select distinct d from PageDirectory d left join fetch d.AccessRules where d.PageDirectoryId = :pageDirectoryId",
                PageDirectory.class)
            .setParameter("pageDirectoryId", pageDirectoryId);
    }
}
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryId.jpql | JpqlQuery
```jpql
select distinct d from PageDirectory d left join fetch d.AccessRules where d.PageDirectoryId = :pageDirectoryId
```

FILE: GetPageDirectoryAccessInheritedRulesQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetPageDirectoryAccessInheritedRulesQuery {

    public static TypedQuery<PageDirectoryClosure> getPageDirectoryAccessInheritedRules(EntityManager em, int pageDirectoryId) {
        return em.createQuery(
                "select distinct c from PageDirectoryClosure c join fetch c.AncestorPageDirectory a left join fetch a.AccessRules left join fetch a.PageDirectoryPath where c.DescendantPageDirectoryId = :pageDirectoryId and c.AncestorPageDirectoryId <> c.DescendantPageDirectoryId and exists (select r from PageDirectoryAccessRule r where r.PageDirectoryId = c.AncestorPageDirectoryId) order by c.Distance desc",
                PageDirectoryClosure.class)
            .setParameter("pageDirectoryId", pageDirectoryId);
    }
}
```

FILE: GetPageDirectoryAccessInheritedRules.jpql | JpqlQuery
```jpql
select distinct c from PageDirectoryClosure c join fetch c.AncestorPageDirectory a left join fetch a.AccessRules left join fetch a.PageDirectoryPath where c.DescendantPageDirectoryId = :pageDirectoryId and c.AncestorPageDirectoryId <> c.DescendantPageDirectoryId and exists (select r from PageDirectoryAccessRule r where r.PageDirectoryId = c.AncestorPageDirectoryId) order by c.Distance desc
```

FILE: GetPageDirectoryEntityMicroSummariesByIdRangeQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;
import java.util.Collection;

public final class GetPageDirectoryEntityMicroSummariesByIdRangeQuery {

    public static Query getPageDirectoryEntityMicroSummariesByIdRange(EntityManager em, Collection<Integer> pageDirectoryIds) {
        return em.createQuery(
                "select d.PageDirectoryId, coalesce(d.Name, d.UrlPath) from PageDirectory d where d.PageDirectoryId in :pageDirectoryIds")
            .setParameter("pageDirectoryIds", pageDirectoryIds);
    }
}
```

FILE: GetPageDirectoryEntityMicroSummariesByIdRange.jpql | JpqlQuery
```jpql
select d.PageDirectoryId, coalesce(d.Name, d.UrlPath) from PageDirectory d where d.PageDirectoryId in :pageDirectoryIds
```

FILE: GetPageDirectoryTreeQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class GetPageDirectoryTreeQuery {

    public static Query getPageDirectoryTree(EntityManager em) {
        return em.createQuery(
                "select d, d.Creator, size(d.Pages) from PageDirectory d");
    }
}
```

FILE: GetPageDirectoryTree.jpql | JpqlQuery
```jpql
select d, d.Creator, size(d.Pages) from PageDirectory d
```

FILE: GetPageVersionBlocksByPageVersionIdQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetPageVersionBlocksByPageVersionIdQuery {

    public static TypedQuery<PageVersionBlock> getPageVersionBlocksByPageVersionId(EntityManager em, int pageVersionId) {
        return em.createQuery(
                "select b from PageVersionBlock b where b.PageBlockType.IsArchived = false and b.PageVersionId = :pageVersionId",
                PageVersionBlock.class)
            .setParameter("pageVersionId", pageVersionId);
    }
}
```

FILE: GetPageVersionBlocksByPageVersionId.jpql | JpqlQuery
```jpql
select b from PageVersionBlock b where b.PageBlockType.IsArchived = false and b.PageVersionId = :pageVersionId
```

FILE: GetPageRenderDetailsByIdSpecificVersionQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetPageRenderDetailsByIdSpecificVersionQuery {

    public static TypedQuery<PageVersion> getPageRenderDetailsByIdSpecificVersion(EntityManager em, int pageId, int pageVersionId) {
        return em.createQuery(
                "select v from PageVersion v left join fetch v.Page left join fetch v.OpenGraphImageAsset left join fetch v.PageTemplate t left join fetch t.PageTemplateRegions where v.PageTemplate.IsArchived = false and v.PageId = :pageId and v.PageVersionId = :pageVersionId",
                PageVersion.class)
            .setParameter("pageId", pageId)
            .setParameter("pageVersionId", pageVersionId);
    }
}
```

FILE: GetPageRenderDetailsByIdSpecificVersion.jpql | JpqlQuery
```jpql
select v from PageVersion v left join fetch v.Page left join fetch v.OpenGraphImageAsset left join fetch v.PageTemplate t left join fetch t.PageTemplateRegions where v.PageTemplate.IsArchived = false and v.PageId = :pageId and v.PageVersionId = :pageVersionId
```

FILE: GetPageRenderDetailsPageBlocksQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetPageRenderDetailsPageBlocksQuery {

    public static TypedQuery<PageVersionBlock> getPageRenderDetailsPageBlocks(EntityManager em, int pageVersionId) {
        return em.createQuery(
                "select b from PageVersionBlock b where b.PageBlockType.IsArchived = false and b.PageVersionId = :pageVersionId",
                PageVersionBlock.class)
            .setParameter("pageVersionId", pageVersionId);
    }
}
```

FILE: GetPageRenderDetailsPageBlocks.jpql | JpqlQuery
```jpql
select b from PageVersionBlock b where b.PageBlockType.IsArchived = false and b.PageVersionId = :pageVersionId
```

FILE: GetPageRenderDetailsRangePageBlocksQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
import java.util.Collection;

public final class GetPageRenderDetailsRangePageBlocksQuery {

    public static TypedQuery<PageVersionBlock> getPageRenderDetailsRangePageBlocks(EntityManager em, Collection<Integer> versionIds) {
        return em.createQuery(
                "select b from PageVersionBlock b where b.PageBlockType.IsArchived = false and b.PageVersionId in :versionIds",
                PageVersionBlock.class)
            .setParameter("versionIds", versionIds);
    }
}
```

FILE: GetPageRenderDetailsRangePageBlocks.jpql | JpqlQuery
```jpql
select b from PageVersionBlock b where b.PageBlockType.IsArchived = false and b.PageVersionId in :versionIds
```

FILE: GetPageRenderSummarySpecificVersionQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetPageRenderSummarySpecificVersionQuery {

    public static TypedQuery<PageVersion> getPageRenderSummarySpecificVersion(EntityManager em, int pageId, int pageVersionId) {
        return em.createQuery(
                "select v from PageVersion v left join fetch v.OpenGraphImageAsset where v.PageTemplate.IsArchived = false and v.PageId = :pageId and v.PageVersionId = :pageVersionId",
                PageVersion.class)
            .setParameter("pageId", pageId)
            .setParameter("pageVersionId", pageVersionId);
    }
}
```

FILE: GetPageRenderSummarySpecificVersion.jpql | JpqlQuery
```jpql
select v from PageVersion v left join fetch v.OpenGraphImageAsset where v.PageTemplate.IsArchived = false and v.PageId = :pageId and v.PageVersionId = :pageVersionId
```

FILE: GetAllPagesWithAccessRulesQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetAllPagesWithAccessRulesQuery {

    public static TypedQuery<Page> getAllPagesWithAccessRules(EntityManager em) {
        return em.createQuery(
                "select distinct p from Page p left join fetch p.AccessRules",
                Page.class);
    }
}
```

FILE: GetAllPagesWithAccessRules.jpql | JpqlQuery
```jpql
select distinct p from Page p left join fetch p.AccessRules
```

FILE: GetPageVersionsForRouteLookupQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class GetPageVersionsForRouteLookupQuery {

    public static Query getPageVersionsForRouteLookup(EntityManager em) {
        return em.createQuery(
                "select v.PageId, v.PageVersionId, v.Title, v.WorkFlowStatusId, v.CreateDate, v.ExcludeFromSitemap, v.PageTemplateId from PageVersion v where v.PageTemplate.IsArchived = false");
    }
}
```

FILE: GetPageVersionsForRouteLookup.jpql | JpqlQuery
```jpql
select v.PageId, v.PageVersionId, v.Title, v.WorkFlowStatusId, v.CreateDate, v.ExcludeFromSitemap, v.PageTemplateId from PageVersion v where v.PageTemplate.IsArchived = false
```

FILE: GetPageTemplatesWithRegionsQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetPageTemplatesWithRegionsQuery {

    public static TypedQuery<PageTemplate> getPageTemplatesWithRegions(EntityManager em) {
        return em.createQuery(
                "select distinct t from PageTemplate t left join fetch t.PageTemplateRegions where t.IsArchived = false",
                PageTemplate.class);
    }
}
```

FILE: GetPageTemplatesWithRegions.jpql | JpqlQuery
```jpql
select distinct t from PageTemplate t left join fetch t.PageTemplateRegions where t.IsArchived = false
```

FILE: GetAllPageAccessRulesOrderedQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetAllPageAccessRulesOrderedQuery {

    public static TypedQuery<PageAccessRule> getAllPageAccessRulesOrdered(EntityManager em) {
        return em.createQuery(
                "select r from PageAccessRule r order by r.UserAreaCode, r.RoleId",
                PageAccessRule.class);
    }
}
```

FILE: GetAllPageAccessRulesOrdered.jpql | JpqlQuery
```jpql
select r from PageAccessRule r order by r.UserAreaCode, r.RoleId
```

FILE: GetPageSummariesByIdRangeQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
import java.util.Collection;

public final class GetPageSummariesByIdRangeQuery {

    public static TypedQuery<Page> getPageSummariesByIdRange(EntityManager em, Collection<Integer> pageIds) {
        return em.createQuery(
                "select p from PagePublishStatusQuery q join q.Page p left join fetch p.Creator where q.PublishStatusQueryId = 1 and q.PageVersion.PageTemplate.IsArchived = false and q.PageId in :pageIds",
                Page.class)
            .setParameter("pageIds", pageIds);
    }
}
```

FILE: GetPageSummariesByIdRange.jpql | JpqlQuery
```jpql
select p from PagePublishStatusQuery q join q.Page p left join fetch p.Creator where q.PublishStatusQueryId = 1 and q.PageVersion.PageTemplate.IsArchived = false and q.PageId in :pageIds
```

FILE: GetPageTemplateDetailsByIdQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetPageTemplateDetailsByIdQuery {

    public static TypedQuery<PageTemplate> getPageTemplateDetailsById(EntityManager em, int pageTemplateId) {
        return em.createQuery(
                "select distinct t from PageTemplate t left join fetch t.PageTemplateRegions where t.PageTemplateId = :pageTemplateId",
                PageTemplate.class)
            .setParameter("pageTemplateId", pageTemplateId);
    }
}
```

FILE: GetPageTemplateDetailsById.jpql | JpqlQuery
```jpql
select distinct t from PageTemplate t left join fetch t.PageTemplateRegions where t.PageTemplateId = :pageTemplateId
```

FILE: GetPageVersionBlockEntityMicroSummariesByIdRangeQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;
import java.util.Collection;

public final class GetPageVersionBlockEntityMicroSummariesByIdRangeQuery {

    public static Query getPageVersionBlockEntityMicroSummariesByIdRange(EntityManager em, Collection<Integer> pageVersionBlockIds) {
        return em.createQuery(
                "select b.PageVersionBlockId, b.PageVersion.PageId, b.PageVersion.Title, case when size(b.PageVersion.PagePublishStatusQueries) = 0 then true else false end from PageVersionBlock b where b.PageBlockType.IsArchived = false and b.PageVersionBlockId in :pageVersionBlockIds")
            .setParameter("pageVersionBlockIds", pageVersionBlockIds);
    }
}
```

FILE: GetPageVersionBlockEntityMicroSummariesByIdRange.jpql | JpqlQuery
```jpql
select b.PageVersionBlockId, b.PageVersion.PageId, b.PageVersion.Title, case when size(b.PageVersion.PagePublishStatusQueries) = 0 then true else false end from PageVersionBlock b where b.PageBlockType.IsArchived = false and b.PageVersionBlockId in :pageVersionBlockIds
```

FILE: GetPageVersionBlockByIdQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class GetPageVersionBlockByIdQuery {

    public static Query getPageVersionBlockById(EntityManager em, int pageVersionBlockId) {
        return em.createQuery(
                "select b, b.PageBlockType.FileName from PageVersionBlock b where b.PageBlockType.IsArchived = false and b.PageVersionBlockId = :pageVersionBlockId")
            .setParameter("pageVersionBlockId", pageVersionBlockId);
    }
}
```

FILE: GetPageVersionBlockById.jpql | JpqlQuery
```jpql
select b, b.PageBlockType.FileName from PageVersionBlock b where b.PageBlockType.IsArchived = false and b.PageVersionBlockId = :pageVersionBlockId
```

FILE: GetPageVersionBlockOrderedIdsQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class GetPageVersionBlockOrderedIdsQuery {

    public static Query getPageVersionBlockOrderedIds(EntityManager em, int pageVersionId, int pageTemplateRegionId) {
        return em.createQuery(
                "select b.PageVersionBlockId from PageVersionBlock b where b.PageBlockType.IsArchived = false and b.PageVersionId = :pageVersionId and b.PageTemplateRegionId = :pageTemplateRegionId order by b.Ordering")
            .setParameter("pageVersionId", pageVersionId)
            .setParameter("pageTemplateRegionId", pageTemplateRegionId);
    }
}
```

FILE: GetPageVersionBlockOrderedIds.jpql | JpqlQuery
```jpql
select b.PageVersionBlockId from PageVersionBlock b where b.PageBlockType.IsArchived = false and b.PageVersionId = :pageVersionId and b.PageTemplateRegionId = :pageTemplateRegionId order by b.Ordering
```

FILE: GetPageVersionEntityMicroSummariesByIdRangeQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;
import java.util.Collection;

public final class GetPageVersionEntityMicroSummariesByIdRangeQuery {

    public static Query getPageVersionEntityMicroSummariesByIdRange(EntityManager em, Collection<Integer> pageVersionIds) {
        return em.createQuery(
                "select v.PageVersionId, v.PageId, v.Title, case when size(v.PagePublishStatusQueries) = 0 then true else false end from PageVersion v where v.PageVersionId in :pageVersionIds")
            .setParameter("pageVersionIds", pageVersionIds);
    }
}
```

FILE: GetPageVersionEntityMicroSummariesByIdRange.jpql | JpqlQuery
```jpql
select v.PageVersionId, v.PageId, v.Title, case when size(v.PagePublishStatusQueries) = 0 then true else false end from PageVersion v where v.PageVersionId in :pageVersionIds
```

FILE: GetPageVersionSummariesByPageIdQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetPageVersionSummariesByPageIdQuery {

    public static TypedQuery<PageVersion> getPageVersionSummariesByPageId(EntityManager em, int pageId) {
        return em.createQuery(
                "select v from PageVersion v left join fetch v.Creator left join fetch v.PageTemplate t left join fetch v.OpenGraphImageAsset where v.PageTemplate.IsArchived = false and v.PageId = :pageId order by case when v.WorkFlowStatusId = 1 then 1 else 0 end desc, v.CreateDate desc",
                PageVersion.class)
            .setParameter("pageId", pageId);
    }
}
```

FILE: GetPageVersionSummariesByPageId.jpql | JpqlQuery
```jpql
select v from PageVersion v left join fetch v.Creator left join fetch v.PageTemplate t left join fetch v.OpenGraphImageAsset where v.PageTemplate.IsArchived = false and v.PageId = :pageId order by case when v.WorkFlowStatusId = 1 then 1 else 0 end desc, v.CreateDate desc
```

FILE: GetRoleCodesQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class GetRoleCodesQuery {

    public static Query getRoleCodes(EntityManager em) {
        return em.createQuery(
                "select r.RoleCode, r.RoleId from Role r where r.RoleCode is not null");
    }
}
```

FILE: GetRoleCodes.jpql | JpqlQuery
```jpql
select r.RoleCode, r.RoleId from Role r where r.RoleCode is not null
```

FILE: GetUpdateCurrentUserCommandByIdQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class GetUpdateCurrentUserCommandByIdQuery {

    public static Query getUpdateCurrentUserCommandById(EntityManager em, int userId) {
        return em.createQuery(
                "select u.Email, u.FirstName, u.LastName from User u where u.IsSystemAccount = false and u.DeletedDate is null and u.DeactivatedDate is null and u.UserId = :userId")
            .setParameter("userId", userId);
    }
}
```

FILE: GetUpdateCurrentUserCommandById.jpql | JpqlQuery
```jpql
select u.Email, u.FirstName, u.LastName from User u where u.IsSystemAccount = false and u.DeletedDate is null and u.DeactivatedDate is null and u.UserId = :userId
```

FILE: GetUpdatePageAccessRuleSetCommandByIdQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetUpdatePageAccessRuleSetCommandByIdQuery {

    public static TypedQuery<Page> getUpdatePageAccessRuleSetCommandById(EntityManager em, int id) {
        return em.createQuery(
                "select distinct p from Page p left join fetch p.AccessRules where p.PageId = :id",
                Page.class)
            .setParameter("id", id);
    }
}
```

FILE: GetUpdatePageAccessRuleSetCommandById.jpql | JpqlQuery
```jpql
select distinct p from Page p left join fetch p.AccessRules where p.PageId = :id
```

FILE: GetUpdatePageCommandByIdQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetUpdatePageCommandByIdQuery {

    public static TypedQuery<Page> getUpdatePageCommandById(EntityManager em, int id) {
        return em.createQuery(
                "select distinct p from Page p left join fetch p.PageTags pt left join fetch pt.Tag where p.PageId = :id",
                Page.class)
            .setParameter("id", id);
    }
}
```

FILE: GetUpdatePageCommandById.jpql | JpqlQuery
```jpql
select distinct p from Page p left join fetch p.PageTags pt left join fetch pt.Tag where p.PageId = :id
```

FILE: GetUpdatePageDirectoryAccessRuleSetCommandByIdQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetUpdatePageDirectoryAccessRuleSetCommandByIdQuery {

    public static TypedQuery<PageDirectory> getUpdatePageDirectoryAccessRuleSetCommandById(EntityManager em, int id) {
        return em.createQuery(
                "select distinct d from PageDirectory d left join fetch d.AccessRules where d.PageDirectoryId = :id",
                PageDirectory.class)
            .setParameter("id", id);
    }
}
```

FILE: GetUpdatePageDirectoryAccessRuleSetCommandById.jpql | JpqlQuery
```jpql
select distinct d from PageDirectory d left join fetch d.AccessRules where d.PageDirectoryId = :id
```

FILE: GetUpdatePageDirectoryCommandByIdQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetUpdatePageDirectoryCommandByIdQuery {

    public static TypedQuery<PageDirectory> getUpdatePageDirectoryCommandById(EntityManager em, int id) {
        return em.createQuery(
                "select d from PageDirectory d where d.PageDirectoryId = :id",
                PageDirectory.class)
            .setParameter("id", id);
    }
}
```

FILE: GetUpdatePageDirectoryCommandById.jpql | JpqlQuery
```jpql
select d from PageDirectory d where d.PageDirectoryId = :id
```

FILE: GetUpdatePageDraftVersionCommandByIdQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class GetUpdatePageDraftVersionCommandByIdQuery {

    public static Query getUpdatePageDraftVersionCommandById(EntityManager em, int id) {
        return em.createQuery(
                "select v.MetaDescription, v.OpenGraphDescription, v.OpenGraphImageId, v.OpenGraphTitle, v.PageId, v.ExcludeFromSitemap, v.Title from PageVersion v where v.PageTemplate.IsArchived = false and v.PageId = :id and v.WorkFlowStatusId = 1")
            .setParameter("id", id);
    }
}
```

FILE: GetUpdatePageDraftVersionCommandById.jpql | JpqlQuery
```jpql
select v.MetaDescription, v.OpenGraphDescription, v.OpenGraphImageId, v.OpenGraphTitle, v.PageId, v.ExcludeFromSitemap, v.Title from PageVersion v where v.PageTemplate.IsArchived = false and v.PageId = :id and v.WorkFlowStatusId = 1
```

FILE: GetUpdatePageVersionBlockCommandByIdQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class GetUpdatePageVersionBlockCommandByIdQuery {

    public static Query getUpdatePageVersionBlockCommandById(EntityManager em, int id) {
        return em.createQuery(
                "select b, b.PageBlockType.FileName from PageVersionBlock b where b.PageVersionBlockId = :id")
            .setParameter("id", id);
    }
}
```

FILE: GetUpdatePageVersionBlockCommandById.jpql | JpqlQuery
```jpql
select b, b.PageBlockType.FileName from PageVersionBlock b where b.PageVersionBlockId = :id
```

FILE: GetUpdateUserCommandByIdQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetUpdateUserCommandByIdQuery {

    public static TypedQuery<User> getUpdateUserCommandById(EntityManager em, int id) {
        return em.createQuery(
                "select u from User u where u.DeletedDate is null and u.IsSystemAccount = false and u.UserId = :id",
                User.class)
            .setParameter("id", id);
    }
}
```

FILE: GetUpdateUserCommandById.jpql | JpqlQuery
```jpql
select u from User u where u.DeletedDate is null and u.IsSystemAccount = false and u.UserId = :id
```

FILE: GetUserDetailsByIdQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetUserDetailsByIdQuery {

    public static TypedQuery<User> getUserDetailsById(EntityManager em, int userId) {
        return em.createQuery(
                "select u from User u left join fetch u.Creator left join fetch u.Role where u.UserId = :userId",
                User.class)
            .setParameter("userId", userId);
    }
}
```

FILE: GetUserDetailsById.jpql | JpqlQuery
```jpql
select u from User u left join fetch u.Creator left join fetch u.Role where u.UserId = :userId
```

FILE: GetUserMicroSummaryByEmailQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetUserMicroSummaryByEmailQuery {

    public static TypedQuery<User> getUserMicroSummaryByEmail(EntityManager em, String userAreaCode, String email) {
        return em.createQuery(
                "select u from User u where u.UserAreaCode = :userAreaCode and u.Email = :email",
                User.class)
            .setParameter("userAreaCode", userAreaCode)
            .setParameter("email", email);
    }
}
```

FILE: GetUserMicroSummaryByEmail.jpql | JpqlQuery
```jpql
select u from User u where u.UserAreaCode = :userAreaCode and u.Email = :email
```

FILE: GetUserMicroSummaryByIdQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetUserMicroSummaryByIdQuery {

    public static TypedQuery<User> getUserMicroSummaryById(EntityManager em, int userId) {
        return em.createQuery(
                "select u from User u where u.UserId = :userId",
                User.class)
            .setParameter("userId", userId);
    }
}
```

FILE: GetUserMicroSummaryById.jpql | JpqlQuery
```jpql
select u from User u where u.UserId = :userId
```

FILE: GetUserMicroSummaryByUsernameQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetUserMicroSummaryByUsernameQuery {

    public static TypedQuery<User> getUserMicroSummaryByUsername(EntityManager em, String userAreaCode, String uniqueUsername) {
        return em.createQuery(
                "select u from User u where u.UserAreaCode = :userAreaCode and u.UniqueUsername = :uniqueUsername",
                User.class)
            .setParameter("userAreaCode", userAreaCode)
            .setParameter("uniqueUsername", uniqueUsername);
    }
}
```

FILE: GetUserMicroSummaryByUsername.jpql | JpqlQuery
```jpql
select u from User u where u.UserAreaCode = :userAreaCode and u.UniqueUsername = :uniqueUsername
```

FILE: GetUserSummaryByIdQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetUserSummaryByIdQuery {

    public static TypedQuery<User> getUserSummaryById(EntityManager em, int userId) {
        return em.createQuery(
                "select u from User u left join fetch u.Role left join fetch u.Creator where u.UserId = :userId",
                User.class)
            .setParameter("userId", userId);
    }
}
```

FILE: GetUserSummaryById.jpql | JpqlQuery
```jpql
select u from User u left join fetch u.Role left join fetch u.Creator where u.UserId = :userId
```

FILE: GetUserEmailByIdQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class GetUserEmailByIdQuery {

    public static Query getUserEmailById(EntityManager em, int userId) {
        return em.createQuery(
                "select u.Email from User u where u.UserId = :userId")
            .setParameter("userId", userId);
    }
}
```

FILE: GetUserEmailById.jpql | JpqlQuery
```jpql
select u.Email from User u where u.UserId = :userId
```

REPORT:

```json
{
  "model": "Claude (Anthropic); the exact version is not stated in this conversation",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Every @Table carries schema {{schema}}; the table is named as in the EF map (e.g. PageDirectoryLocale, Cofoundry's table names are taken from the CREATE TABLE statements).",
    "The table User is written as name \"\\\"User\\\"\" (a quoted identifier), because USER is a reserved word in T-SQL; this relies on the session default QUOTED_IDENTIFIER ON. Entity name and JPQL use the plain class name User.",
    "All 29 tables are mapped with every column of their CREATE TABLE. Column names equal the input property names, except ImageCropAnchorLocationId (ImageAsset.DefaultAnchorLocation) and ParentPageGroupId (PageGroup.ParentGroupId), as in the EF maps. Java field names keep the C# property names.",
    "Foreign-key columns are mapped twice: once as a writable scalar and once as a read-only relation (insertable = false, updatable = false). Relations exist only where a translated query fetches or navigates them, or where a mappedBy inverse side needs them; other navigations of the input are not mapped.",
    "Composite keys use @IdClass with a nested public static key class. PageDirectoryPath uses @Id with @OneToOne @MapsId to PageDirectory, which is the EF one-to-one on the shared primary key.",
    "Enum values not given in the input are assumed: WorkFlowStatus.Draft = 1 and WorkFlowStatus.Published = 2 (used in GetPageVersionById, GetPageVersionSummariesByPageId, GetUpdatePageDraftVersionCommandById); PublishStatusQuery.Latest = 1 (used in GetPageSummariesByIdRange). If the real values differ, those literals must change.",
    "Query methods are translated from the database part of each handler: GetUserAsync, GetAllActiveLocales, GetAllPageBlockTypeSummaries, GetAllPageDirectoryRoutes, the two page-group queries, GetAllPageTemplateMicroSummaries, the page and directory access-rule queries (direct and inherited), GetPageVersionById, the directory and page-version queries, the page-render queries (specific-version and block queries), the route-lookup queries, GetPageSummariesByIdRange, GetPageTemplateDetailsById, the page-version-block queries, GetRoleCodes, the user queries and the update-command queries. The method name and parameter names are taken from the source handler and from the values the source query uses.",
    "Parameters derived from source entities are the values the query reads: pageDirectoryId for the inherited-rule queries (source parameter dbPage / dbPageDirectory), pageVersionId and pageTemplateRegionId for GetPageVersionBlockOrderedIds (source parameter pageVersionBlock), versionIds for GetPageRenderDetailsRangePageBlocks (source parameter pages).",
    "Not translated, because the input has them only as comments or as code that does not compile: GetPageRegionDetailsByPageVersionId.GetRegionsAsync (commented LINQ, returns an undefined dbRegions); GetPageRenderDetailsById.QueryPageAsync non-specific branch (commented, refers to undefined queryResult); GetPageRenderDetailsByIdRange.GetPagesAsync (commented, undefined dbResults); GetPageRenderSummaryById non-specific branch (commented, result unassigned); GetPageTemplateDetailsById count query (commented); GetPageVersionBlockRenderDetails.GetCustomTemplate (commented, always null). Their commented LINQ was not translated because it is not executed.",
    "Queries of other handlers that are not in the input (HasExceededMaxAuthenticationAttemptsQuery, GetPageRouteByIdQuery, GetPageBlockTypeSummaryByIdQuery, and similar) are not translated.",
    "Single-result semantics (FirstOrDefault, SingleOrDefault), paging (ToPagedResultAsync), ToDictionary conversions, grouping, Count-to-dictionary mapping and all mapper code are left to the caller. The query methods return all matching rows in the source order; the caller applies setMaxResults or takes the first element.",
    "GetPageVersionById has no DISTINCT: SQL Server rejects SELECT DISTINCT with an ORDER BY expression that is not in the select list. Its collection fetch join can return the same root more than once; the caller takes the first element.",
    "The entity-based projections (GetAllPageGroupSummaries, GetPageDirectoryTree, GetPageVersionBlockById, GetUpdatePageDraftVersionCommandById and others) return Object[] rows; the caller builds the models. The source's computed fields that do not come from the database (EntityDefinitionName and EntityDefinitionCode from the definition repository, IsPreviousVersion computed by the caller where noted) are not in the query.",
    "GetPageRouteLookup region flags (HasPageRegions, HasCustomEntityRegions) are computed by the caller from the fetched PageTemplateRegions instead of Any() subqueries in a projection; the set of templates returned is identical.",
    "Boolean projections use CASE WHEN ... THEN true ELSE false END and size(...) in the select clause; the translation relies on EclipseLink 5.0.0 JPQL accepting them. The IN parameters take java.util.Collection values.",
