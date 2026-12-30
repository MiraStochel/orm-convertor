FILE: User.java | JavaEntity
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
@Table(name = "User", schema = "{{schema}}")
public class User {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "UserId", nullable = false)
    private Integer UserId;

    @Column(name = "FirstName")
    private String FirstName;

    @Column(name = "LastName")
    private String LastName;

    @Column(name = "Email")
    private String Email;

    @Column(name = "Username", nullable = false)
    private String Username;

    @Column(name = "Password")
    private String Password;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "LastPasswordChangeDate", nullable = false)
    private LocalDateTime LastPasswordChangeDate;

    @Column(name = "PreviousSignInDate")
    private LocalDateTime PreviousSignInDate;

    @Column(name = "LastSignInDate")
    private LocalDateTime LastSignInDate;

    @Column(name = "RequirePasswordChange", nullable = false)
    private boolean RequirePasswordChange;

    @Column(name = "CreatorId")
    private Integer CreatorId;

    @Column(name = "RoleId", nullable = false)
    private Integer RoleId;

    @Column(name = "UserAreaCode", nullable = false, length = 3)
    private String UserAreaCode;

    @Column(name = "PasswordHashVersion")
    private Integer PasswordHashVersion;

    @Column(name = "IsSystemAccount")
    private Boolean IsSystemAccount;

    @Column(name = "EmailDomainId")
    private Integer EmailDomainId;

    @Column(name = "UniqueEmail")
    private String UniqueEmail;

    @Column(name = "UniqueUsername", nullable = false)
    private String UniqueUsername;

    @Column(name = "SecurityStamp", nullable = false)
    private String SecurityStamp;

    @Column(name = "AccountVerifiedDate")
    private LocalDateTime AccountVerifiedDate;

    @Column(name = "DeletedDate")
    private LocalDateTime DeletedDate;

    @Column(name = "DeactivatedDate")
    private LocalDateTime DeactivatedDate;

    @Column(name = "DisplayName")
    private String DisplayName;

    public Integer getUserId() {
        return UserId;
    }

    public void setUserId(Integer value) {
        UserId = value;
    }

    public String getFirstName() {
        return FirstName;
    }

    public void setFirstName(String value) {
        FirstName = value;
    }

    public String getLastName() {
        return LastName;
    }

    public void setLastName(String value) {
        LastName = value;
    }

    public String getEmail() {
        return Email;
    }

    public void setEmail(String value) {
        Email = value;
    }

    public String getUsername() {
        return Username;
    }

    public void setUsername(String value) {
        Username = value;
    }

    public String getPassword() {
        return Password;
    }

    public void setPassword(String value) {
        Password = value;
    }

    public LocalDateTime getCreateDate() {
        return CreateDate;
    }

    public void setCreateDate(LocalDateTime value) {
        CreateDate = value;
    }

    public LocalDateTime getLastPasswordChangeDate() {
        return LastPasswordChangeDate;
    }

    public void setLastPasswordChangeDate(LocalDateTime value) {
        LastPasswordChangeDate = value;
    }

    public LocalDateTime getPreviousSignInDate() {
        return PreviousSignInDate;
    }

    public void setPreviousSignInDate(LocalDateTime value) {
        PreviousSignInDate = value;
    }

    public LocalDateTime getLastSignInDate() {
        return LastSignInDate;
    }

    public void setLastSignInDate(LocalDateTime value) {
        LastSignInDate = value;
    }

    public boolean isRequirePasswordChange() {
        return RequirePasswordChange;
    }

    public void setRequirePasswordChange(boolean value) {
        RequirePasswordChange = value;
    }

    public Integer getCreatorId() {
        return CreatorId;
    }

    public void setCreatorId(Integer value) {
        CreatorId = value;
    }

    public Integer getRoleId() {
        return RoleId;
    }

    public void setRoleId(Integer value) {
        RoleId = value;
    }

    public String getUserAreaCode() {
        return UserAreaCode;
    }

    public void setUserAreaCode(String value) {
        UserAreaCode = value;
    }

    public Integer getPasswordHashVersion() {
        return PasswordHashVersion;
    }

    public void setPasswordHashVersion(Integer value) {
        PasswordHashVersion = value;
    }

    public Boolean getIsSystemAccount() {
        return IsSystemAccount;
    }

    public void setIsSystemAccount(Boolean value) {
        IsSystemAccount = value;
    }

    public Integer getEmailDomainId() {
        return EmailDomainId;
    }

    public void setEmailDomainId(Integer value) {
        EmailDomainId = value;
    }

    public String getUniqueEmail() {
        return UniqueEmail;
    }

    public void setUniqueEmail(String value) {
        UniqueEmail = value;
    }

    public String getUniqueUsername() {
        return UniqueUsername;
    }

    public void setUniqueUsername(String value) {
        UniqueUsername = value;
    }

    public String getSecurityStamp() {
        return SecurityStamp;
    }

    public void setSecurityStamp(String value) {
        SecurityStamp = value;
    }

    public LocalDateTime getAccountVerifiedDate() {
        return AccountVerifiedDate;
    }

    public void setAccountVerifiedDate(LocalDateTime value) {
        AccountVerifiedDate = value;
    }

    public LocalDateTime getDeletedDate() {
        return DeletedDate;
    }

    public void setDeletedDate(LocalDateTime value) {
        DeletedDate = value;
    }

    public LocalDateTime getDeactivatedDate() {
        return DeactivatedDate;
    }

    public void setDeactivatedDate(LocalDateTime value) {
        DeactivatedDate = value;
    }

    public String getDisplayName() {
        return DisplayName;
    }

    public void setDisplayName(String value) {
        DisplayName = value;
    }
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

    @Id
    @Column(name = "UserAreaCode", nullable = false, length = 3)
    private String UserAreaCode;

    @Column(name = "Name", length = 20)
    private String Name;

    public String getUserAreaCode() {
        return UserAreaCode;
    }

    public void setUserAreaCode(String value) {
        UserAreaCode = value;
    }

    public String getName() {
        return Name;
    }

    public void setName(String value) {
        Name = value;
    }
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
    @Column(name = "RoleId", nullable = false)
    private Integer RoleId;

    @Column(name = "Title", nullable = false, length = 50)
    private String Title;

    @Column(name = "RoleCode", length = 3)
    private String RoleCode;

    @Column(name = "UserAreaCode", nullable = false, length = 3)
    private String UserAreaCode;

    public Integer getRoleId() {
        return RoleId;
    }

    public void setRoleId(Integer value) {
        RoleId = value;
    }

    public String getTitle() {
        return Title;
    }

    public void setTitle(String value) {
        Title = value;
    }

    public String getRoleCode() {
        return RoleCode;
    }

    public void setRoleCode(String value) {
        RoleCode = value;
    }

    public String getUserAreaCode() {
        return UserAreaCode;
    }

    public void setUserAreaCode(String value) {
        UserAreaCode = value;
    }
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
    @Column(name = "PermissionId", nullable = false)
    private Integer PermissionId;

    @Column(name = "EntityDefinitionCode", length = 6)
    private String EntityDefinitionCode;

    @Column(name = "PermissionCode", nullable = false, length = 6)
    private String PermissionCode;

    public Integer getPermissionId() {
        return PermissionId;
    }

    public void setPermissionId(Integer value) {
        PermissionId = value;
    }

    public String getEntityDefinitionCode() {
        return EntityDefinitionCode;
    }

    public void setEntityDefinitionCode(String value) {
        EntityDefinitionCode = value;
    }

    public String getPermissionCode() {
        return PermissionCode;
    }

    public void setPermissionCode(String value) {
        PermissionCode = value;
    }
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
    @Column(name = "RoleId", nullable = false)
    private Integer RoleId;

    @Id
    @Column(name = "PermissionId", nullable = false)
    private Integer PermissionId;

    public Integer getRoleId() {
        return RoleId;
    }

    public void setRoleId(Integer value) {
        RoleId = value;
    }

    public Integer getPermissionId() {
        return PermissionId;
    }

    public void setPermissionId(Integer value) {
        PermissionId = value;
    }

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
    @Column(name = "EmailDomainId", nullable = false)
    private Integer EmailDomainId;

    @Column(name = "Name", nullable = false, length = 255)
    private String Name;

    @Column(name = "NameHash", nullable = false, length = 32)
    private byte[] NameHash;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    public Integer getEmailDomainId() {
        return EmailDomainId;
    }

    public void setEmailDomainId(Integer value) {
        EmailDomainId = value;
    }

    public String getName() {
        return Name;
    }

    public void setName(String value) {
        Name = value;
    }

    public byte[] getNameHash() {
        return NameHash;
    }

    public void setNameHash(byte[] value) {
        NameHash = value;
    }

    public LocalDateTime getCreateDate() {
        return CreateDate;
    }

    public void setCreateDate(LocalDateTime value) {
        CreateDate = value;
    }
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
    @Column(name = "LocaleId", nullable = false)
    private Integer LocaleId;

    @Column(name = "ParentLocaleId")
    private Integer ParentLocaleId;

    @Column(name = "IETFLanguageTag", nullable = false, length = 16)
    private String IETFLanguageTag;

    @Column(name = "LocaleName", nullable = false, length = 64)
    private String LocaleName;

    @Column(name = "IsActive", nullable = false)
    private boolean IsActive;

    public Integer getLocaleId() {
        return LocaleId;
    }

    public void setLocaleId(Integer value) {
        LocaleId = value;
    }

    public Integer getParentLocaleId() {
        return ParentLocaleId;
    }

    public void setParentLocaleId(Integer value) {
        ParentLocaleId = value;
    }

    public String getIETFLanguageTag() {
        return IETFLanguageTag;
    }

    public void setIETFLanguageTag(String value) {
        IETFLanguageTag = value;
    }

    public String getLocaleName() {
        return LocaleName;
    }

    public void setLocaleName(String value) {
        LocaleName = value;
    }

    public boolean isIsActive() {
        return IsActive;
    }

    public void setIsActive(boolean value) {
        IsActive = value;
    }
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
    @Column(name = "TagId", nullable = false)
    private Integer TagId;

    @Column(name = "TagText", nullable = false, length = 32)
    private String TagText;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    public Integer getTagId() {
        return TagId;
    }

    public void setTagId(Integer value) {
        TagId = value;
    }

    public String getTagText() {
        return TagText;
    }

    public void setTagText(String value) {
        TagText = value;
    }

    public LocalDateTime getCreateDate() {
        return CreateDate;
    }

    public void setCreateDate(LocalDateTime value) {
        CreateDate = value;
    }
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
import jakarta.persistence.Table;
import java.time.LocalDateTime;

@Entity
@Table(name = "ImageAsset", schema = "{{schema}}")
public class ImageAsset {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "ImageAssetId", nullable = false)
    private Integer ImageAssetId;

    @Column(name = "FileName", nullable = false, length = 130)
    private String FileName;

    @Column(name = "WidthInPixels", nullable = false)
    private int WidthInPixels;

    @Column(name = "HeightInPixels", nullable = false)
    private int HeightInPixels;

    @Column(name = "FileExtension", nullable = false, length = 30)
    private String FileExtension;

    @Column(name = "FileSizeInBytes", nullable = false)
    private long FileSizeInBytes;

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

    public Integer getImageAssetId() {
        return ImageAssetId;
    }

    public void setImageAssetId(Integer value) {
        ImageAssetId = value;
    }

    public String getFileName() {
        return FileName;
    }

    public void setFileName(String value) {
        FileName = value;
    }

    public int getWidthInPixels() {
        return WidthInPixels;
    }

    public void setWidthInPixels(int value) {
        WidthInPixels = value;
    }

    public int getHeightInPixels() {
        return HeightInPixels;
    }

    public void setHeightInPixels(int value) {
        HeightInPixels = value;
    }

    public String getFileExtension() {
        return FileExtension;
    }

    public void setFileExtension(String value) {
        FileExtension = value;
    }

    public long getFileSizeInBytes() {
        return FileSizeInBytes;
    }

    public void setFileSizeInBytes(long value) {
        FileSizeInBytes = value;
    }

    public LocalDateTime getCreateDate() {
        return CreateDate;
    }

    public void setCreateDate(LocalDateTime value) {
        CreateDate = value;
    }

    public Integer getCreatorId() {
        return CreatorId;
    }

    public void setCreatorId(Integer value) {
        CreatorId = value;
    }

    public LocalDateTime getUpdateDate() {
        return UpdateDate;
    }

    public void setUpdateDate(LocalDateTime value) {
        UpdateDate = value;
    }

    public Integer getDefaultAnchorLocation() {
        return DefaultAnchorLocation;
    }

    public void setDefaultAnchorLocation(Integer value) {
        DefaultAnchorLocation = value;
    }

    public Integer getUpdaterId() {
        return UpdaterId;
    }

    public void setUpdaterId(Integer value) {
        UpdaterId = value;
    }

    public String getTitle() {
        return Title;
    }

    public void setTitle(String value) {
        Title = value;
    }

    public LocalDateTime getFileUpdateDate() {
        return FileUpdateDate;
    }

    public void setFileUpdateDate(LocalDateTime value) {
        FileUpdateDate = value;
    }

    public String getFileNameOnDisk() {
        return FileNameOnDisk;
    }

    public void setFileNameOnDisk(String value) {
        FileNameOnDisk = value;
    }

    public String getVerificationToken() {
        return VerificationToken;
    }

    public void setVerificationToken(String value) {
        VerificationToken = value;
    }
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
    @Column(name = "ImageAssetId", nullable = false)
    private Integer ImageAssetId;

    @Id
    @Column(name = "TagId", nullable = false)
    private Integer TagId;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId", nullable = false)
    private Integer CreatorId;

    public Integer getImageAssetId() {
        return ImageAssetId;
    }

    public void setImageAssetId(Integer value) {
        ImageAssetId = value;
    }

    public Integer getTagId() {
        return TagId;
    }

    public void setTagId(Integer value) {
        TagId = value;
    }

    public LocalDateTime getCreateDate() {
        return CreateDate;
    }

    public void setCreateDate(LocalDateTime value) {
        CreateDate = value;
    }

    public Integer getCreatorId() {
        return CreatorId;
    }

    public void setCreatorId(Integer value) {
        CreatorId = value;
    }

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
    @Column(name = "ImageAssetGroupId", nullable = false)
    private Integer ImageAssetGroupId;

    @Column(name = "GroupName", nullable = false, length = 64)
    private String GroupName;

    @Column(name = "ParentImageAssetGroupId")
    private Integer ParentImageAssetGroupId;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId", nullable = false)
    private Integer CreatorId;

    public Integer getImageAssetGroupId() {
        return ImageAssetGroupId;
    }

    public void setImageAssetGroupId(Integer value) {
        ImageAssetGroupId = value;
    }

    public String getGroupName() {
        return GroupName;
    }

    public void setGroupName(String value) {
        GroupName = value;
    }

    public Integer getParentImageAssetGroupId() {
        return ParentImageAssetGroupId;
    }

    public void setParentImageAssetGroupId(Integer value) {
        ParentImageAssetGroupId = value;
    }

    public LocalDateTime getCreateDate() {
        return CreateDate;
    }

    public void setCreateDate(LocalDateTime value) {
        CreateDate = value;
    }

    public Integer getCreatorId() {
        return CreatorId;
    }

    public void setCreatorId(Integer value) {
        CreatorId = value;
    }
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
    @Column(name = "ImageAssetId", nullable = false)
    private Integer ImageAssetId;

    @Id
    @Column(name = "ImageAssetGroupId", nullable = false)
    private Integer ImageAssetGroupId;

    @Column(name = "CreatorId", nullable = false)
    private Integer CreatorId;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "Ordering", nullable = false)
    private int Ordering;

    public Integer getImageAssetId() {
        return ImageAssetId;
    }

    public void setImageAssetId(Integer value) {
        ImageAssetId = value;
    }

    public Integer getImageAssetGroupId() {
        return ImageAssetGroupId;
    }

    public void setImageAssetGroupId(Integer value) {
        ImageAssetGroupId = value;
    }

    public Integer getCreatorId() {
        return CreatorId;
    }

    public void setCreatorId(Integer value) {
        CreatorId = value;
    }

    public LocalDateTime getCreateDate() {
        return CreateDate;
    }

    public void setCreateDate(LocalDateTime value) {
        CreateDate = value;
    }

    public int getOrdering() {
        return Ordering;
    }

    public void setOrdering(int value) {
        Ordering = value;
    }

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
import jakarta.persistence.Table;
import java.time.LocalDateTime;

@Entity
@Table(name = "PageDirectory", schema = "{{schema}}")
public class PageDirectory {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageDirectoryId", nullable = false)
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

    public Integer getPageDirectoryId() {
        return PageDirectoryId;
    }

    public void setPageDirectoryId(Integer value) {
        PageDirectoryId = value;
    }

    public Integer getParentPageDirectoryId() {
        return ParentPageDirectoryId;
    }

    public void setParentPageDirectoryId(Integer value) {
        ParentPageDirectoryId = value;
    }

    public String getName() {
        return Name;
    }

    public void setName(String value) {
        Name = value;
    }

    public String getUrlPath() {
        return UrlPath;
    }

    public void setUrlPath(String value) {
        UrlPath = value;
    }

    public LocalDateTime getCreateDate() {
        return CreateDate;
    }

    public void setCreateDate(LocalDateTime value) {
        CreateDate = value;
    }

    public Integer getCreatorId() {
        return CreatorId;
    }

    public void setCreatorId(Integer value) {
        CreatorId = value;
    }

    public Integer getAccessRuleViolationActionId() {
        return AccessRuleViolationActionId;
    }

    public void setAccessRuleViolationActionId(Integer value) {
        AccessRuleViolationActionId = value;
    }

    public String getUserAreaCodeForSignInRedirect() {
        return UserAreaCodeForSignInRedirect;
    }

    public void setUserAreaCodeForSignInRedirect(String value) {
        UserAreaCodeForSignInRedirect = value;
    }
}
```

FILE: PageDirectoryClosure.java | JavaEntity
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
@Table(name = "PageDirectoryClosure", schema = "{{schema}}")
@IdClass(PageDirectoryClosure.PageDirectoryClosureKey.class)
public class PageDirectoryClosure {

    @Id
    @Column(name = "AncestorPageDirectoryId", nullable = false)
    private Integer AncestorPageDirectoryId;

    @Id
    @Column(name = "DescendantPageDirectoryId", nullable = false)
    private Integer DescendantPageDirectoryId;

    @Column(name = "Distance", nullable = false)
    private int Distance;

    public Integer getAncestorPageDirectoryId() {
        return AncestorPageDirectoryId;
    }

    public void setAncestorPageDirectoryId(Integer value) {
        AncestorPageDirectoryId = value;
    }

    public Integer getDescendantPageDirectoryId() {
        return DescendantPageDirectoryId;
    }

    public void setDescendantPageDirectoryId(Integer value) {
        DescendantPageDirectoryId = value;
    }

    public int getDistance() {
        return Distance;
    }

    public void setDistance(int value) {
        Distance = value;
    }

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
import jakarta.persistence.Table;

@Entity
@Table(name = "PageDirectoryPath", schema = "{{schema}}")
public class PageDirectoryPath {

    @Id
    @Column(name = "PageDirectoryId", nullable = false)
    private Integer PageDirectoryId;

    @Column(name = "FullUrlPath", nullable = false)
    private String FullUrlPath;

    @Column(name = "Depth", nullable = false)
    private int Depth;

    public Integer getPageDirectoryId() {
        return PageDirectoryId;
    }

    public void setPageDirectoryId(Integer value) {
        PageDirectoryId = value;
    }

    public String getFullUrlPath() {
        return FullUrlPath;
    }

    public void setFullUrlPath(String value) {
        FullUrlPath = value;
    }

    public int getDepth() {
        return Depth;
    }

    public void setDepth(int value) {
        Depth = value;
    }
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
import jakarta.persistence.Table;
import java.time.LocalDateTime;

@Entity
@Table(name = "PageDirectoryLocale", schema = "{{schema}}")
public class PageDirectoryLocale {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageDirectoryLocaleId", nullable = false)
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

    public Integer getPageDirectoryLocaleId() {
        return PageDirectoryLocaleId;
    }

    public void setPageDirectoryLocaleId(Integer value) {
        PageDirectoryLocaleId = value;
    }

    public Integer getPageDirectoryId() {
        return PageDirectoryId;
    }

    public void setPageDirectoryId(Integer value) {
        PageDirectoryId = value;
    }

    public Integer getLocaleId() {
        return LocaleId;
    }

    public void setLocaleId(Integer value) {
        LocaleId = value;
    }

    public String getUrlPath() {
        return UrlPath;
    }

    public void setUrlPath(String value) {
        UrlPath = value;
    }

    public LocalDateTime getCreateDate() {
        return CreateDate;
    }

    public void setCreateDate(LocalDateTime value) {
        CreateDate = value;
    }

    public Integer getCreatorId() {
        return CreatorId;
    }

    public void setCreatorId(Integer value) {
        CreatorId = value;
    }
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
import jakarta.persistence.Table;
import java.time.LocalDateTime;

@Entity
@Table(name = "PageDirectoryAccessRule", schema = "{{schema}}")
public class PageDirectoryAccessRule {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageDirectoryAccessRuleId", nullable = false)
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

    public Integer getPageDirectoryAccessRuleId() {
        return PageDirectoryAccessRuleId;
    }

    public void setPageDirectoryAccessRuleId(Integer value) {
        PageDirectoryAccessRuleId = value;
    }

    public Integer getPageDirectoryId() {
        return PageDirectoryId;
    }

    public void setPageDirectoryId(Integer value) {
        PageDirectoryId = value;
    }

    public String getUserAreaCode() {
        return UserAreaCode;
    }

    public void setUserAreaCode(String value) {
        UserAreaCode = value;
    }

    public Integer getRoleId() {
        return RoleId;
    }

    public void setRoleId(Integer value) {
        RoleId = value;
    }

    public Integer getCreatorId() {
        return CreatorId;
    }

    public void setCreatorId(Integer value) {
        CreatorId = value;
    }

    public LocalDateTime getCreateDate() {
        return CreateDate;
    }

    public void setCreateDate(LocalDateTime value) {
        CreateDate = value;
    }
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
import jakarta.persistence.Table;
import java.time.LocalDateTime;

@Entity
@Table(name = "PageTemplate", schema = "{{schema}}")
public class PageTemplate {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageTemplateId", nullable = false)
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
    private int PageTypeId;

    @Column(name = "IsArchived", nullable = false)
    private boolean IsArchived;

    @Column(name = "UpdateDate", nullable = false)
    private LocalDateTime UpdateDate;

    public Integer getPageTemplateId() {
        return PageTemplateId;
    }

    public void setPageTemplateId(Integer value) {
        PageTemplateId = value;
    }

    public String getFileName() {
        return FileName;
    }

    public void setFileName(String value) {
        FileName = value;
    }

    public String getDescription() {
        return Description;
    }

    public void setDescription(String value) {
        Description = value;
    }

    public LocalDateTime getCreateDate() {
        return CreateDate;
    }

    public void setCreateDate(LocalDateTime value) {
        CreateDate = value;
    }

    public String getFullPath() {
        return FullPath;
    }

    public void setFullPath(String value) {
        FullPath = value;
    }

    public String getName() {
        return Name;
    }

    public void setName(String value) {
        Name = value;
    }

    public String getCustomEntityDefinitionCode() {
        return CustomEntityDefinitionCode;
    }

    public void setCustomEntityDefinitionCode(String value) {
        CustomEntityDefinitionCode = value;
    }

    public String getCustomEntityModelType() {
        return CustomEntityModelType;
    }

    public void setCustomEntityModelType(String value) {
        CustomEntityModelType = value;
    }

    public int getPageTypeId() {
        return PageTypeId;
    }

    public void setPageTypeId(int value) {
        PageTypeId = value;
    }

    public boolean isIsArchived() {
        return IsArchived;
    }

    public void setIsArchived(boolean value) {
        IsArchived = value;
    }

    public LocalDateTime getUpdateDate() {
        return UpdateDate;
    }

    public void setUpdateDate(LocalDateTime value) {
        UpdateDate = value;
    }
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
import jakarta.persistence.Table;
import java.time.LocalDateTime;

@Entity
@Table(name = "PageTemplateRegion", schema = "{{schema}}")
public class PageTemplateRegion {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageTemplateRegionId", nullable = false)
    private Integer PageTemplateRegionId;

    @Column(name = "PageTemplateId", nullable = false)
    private Integer PageTemplateId;

    @Column(name = "Name", nullable = false, length = 50)
    private String Name;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "IsCustomEntityRegion", nullable = false)
    private boolean IsCustomEntityRegion;

    @Column(name = "UpdateDate", nullable = false)
    private LocalDateTime UpdateDate;

    public Integer getPageTemplateRegionId() {
        return PageTemplateRegionId;
    }

    public void setPageTemplateRegionId(Integer value) {
        PageTemplateRegionId = value;
    }

    public Integer getPageTemplateId() {
        return PageTemplateId;
    }

    public void setPageTemplateId(Integer value) {
        PageTemplateId = value;
    }

    public String getName() {
        return Name;
    }

    public void setName(String value) {
        Name = value;
    }

    public LocalDateTime getCreateDate() {
        return CreateDate;
    }

    public void setCreateDate(LocalDateTime value) {
        CreateDate = value;
    }

    public boolean isIsCustomEntityRegion() {
        return IsCustomEntityRegion;
    }

    public void setIsCustomEntityRegion(boolean value) {
        IsCustomEntityRegion = value;
    }

    public LocalDateTime getUpdateDate() {
        return UpdateDate;
    }

    public void setUpdateDate(LocalDateTime value) {
        UpdateDate = value;
    }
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
import jakarta.persistence.Table;
import java.time.LocalDateTime;

@Entity
@Table(name = "PageBlockType", schema = "{{schema}}")
public class PageBlockType {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageBlockTypeId", nullable = false)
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
    private boolean IsArchived;

    @Column(name = "UpdateDate", nullable = false)
    private LocalDateTime UpdateDate;

    public Integer getPageBlockTypeId() {
        return PageBlockTypeId;
    }

    public void setPageBlockTypeId(Integer value) {
        PageBlockTypeId = value;
    }

    public String getName() {
        return Name;
    }

    public void setName(String value) {
        Name = value;
    }

    public String getDescription() {
        return Description;
    }

    public void setDescription(String value) {
        Description = value;
    }

    public String getFileName() {
        return FileName;
    }

    public void setFileName(String value) {
        FileName = value;
    }

    public LocalDateTime getCreateDate() {
        return CreateDate;
    }

    public void setCreateDate(LocalDateTime value) {
        CreateDate = value;
    }

    public boolean isIsArchived() {
        return IsArchived;
    }

    public void setIsArchived(boolean value) {
        IsArchived = value;
    }

    public LocalDateTime getUpdateDate() {
        return UpdateDate;
    }

    public void setUpdateDate(LocalDateTime value) {
        UpdateDate = value;
    }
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
import jakarta.persistence.Table;
import java.time.LocalDateTime;

@Entity
@Table(name = "PageBlockTypeTemplate", schema = "{{schema}}")
public class PageBlockTypeTemplate {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageBlockTypeTemplateId", nullable = false)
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

    public Integer getPageBlockTypeTemplateId() {
        return PageBlockTypeTemplateId;
    }

    public void setPageBlockTypeTemplateId(Integer value) {
        PageBlockTypeTemplateId = value;
    }

    public Integer getPageBlockTypeId() {
        return PageBlockTypeId;
    }

    public void setPageBlockTypeId(Integer value) {
        PageBlockTypeId = value;
    }

    public String getName() {
        return Name;
    }

    public void setName(String value) {
        Name = value;
    }

    public String getFileName() {
        return FileName;
    }

    public void setFileName(String value) {
        FileName = value;
    }

    public LocalDateTime getCreateDate() {
        return CreateDate;
    }

    public void setCreateDate(LocalDateTime value) {
        CreateDate = value;
    }

    public String getDescription() {
        return Description;
    }

    public void setDescription(String value) {
        Description = value;
    }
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
import jakarta.persistence.Table;
import java.time.LocalDateTime;

@Entity
@Table(name = "Page", schema = "{{schema}}")
public class Page {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageId", nullable = false)
    private Integer PageId;

    @Column(name = "PageDirectoryId", nullable = false)
    private Integer PageDirectoryId;

    @Column(name = "LocaleId")
    private Integer LocaleId;

    @Column(name = "UrlPath", nullable = false, length = 200)
    private String UrlPath;

    @Column(name = "PageTypeId", nullable = false)
    private int PageTypeId;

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
    private int AccessRuleViolationActionId;

    @Column(name = "UserAreaCodeForSignInRedirect", length = 3)
    private String UserAreaCodeForSignInRedirect;

    @Column(name = "LastPublishDate")
    private LocalDateTime LastPublishDate;

    public Integer getPageId() {
        return PageId;
    }

    public void setPageId(Integer value) {
        PageId = value;
    }

    public Integer getPageDirectoryId() {
        return PageDirectoryId;
    }

    public void setPageDirectoryId(Integer value) {
        PageDirectoryId = value;
    }

    public Integer getLocaleId() {
        return LocaleId;
    }

    public void setLocaleId(Integer value) {
        LocaleId = value;
    }

    public String getUrlPath() {
        return UrlPath;
    }

    public void setUrlPath(String value) {
        UrlPath = value;
    }

    public int getPageTypeId() {
        return PageTypeId;
    }

    public void setPageTypeId(int value) {
        PageTypeId = value;
    }

    public LocalDateTime getCreateDate() {
        return CreateDate;
    }

    public void setCreateDate(LocalDateTime value) {
        CreateDate = value;
    }

    public Integer getCreatorId() {
        return CreatorId;
    }

    public void setCreatorId(Integer value) {
        CreatorId = value;
    }

    public String getCustomEntityDefinitionCode() {
        return CustomEntityDefinitionCode;
    }

    public void setCustomEntityDefinitionCode(String value) {
        CustomEntityDefinitionCode = value;
    }

    public String getPublishStatusCode() {
        return PublishStatusCode;
    }

    public void setPublishStatusCode(String value) {
        PublishStatusCode = value;
    }

    public LocalDateTime getPublishDate() {
        return PublishDate;
    }

    public void setPublishDate(LocalDateTime value) {
        PublishDate = value;
    }

    public int getAccessRuleViolationActionId() {
        return AccessRuleViolationActionId;
    }

    public void setAccessRuleViolationActionId(int value) {
        AccessRuleViolationActionId = value;
    }

    public String getUserAreaCodeForSignInRedirect() {
        return UserAreaCodeForSignInRedirect;
    }

    public void setUserAreaCodeForSignInRedirect(String value) {
        UserAreaCodeForSignInRedirect = value;
    }

    public LocalDateTime getLastPublishDate() {
        return LastPublishDate;
    }

    public void setLastPublishDate(LocalDateTime value) {
        LastPublishDate = value;
    }
}
```

FILE: PageTag.java | JavaEntity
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
@Table(name = "PageTag", schema = "{{schema}}")
@IdClass(PageTag.PageTagKey.class)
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

    public Integer getPageId() {
        return PageId;
    }

    public void setPageId(Integer value) {
        PageId = value;
    }

    public Integer getTagId() {
        return TagId;
    }

    public void setTagId(Integer value) {
        TagId = value;
    }

    public LocalDateTime getCreateDate() {
        return CreateDate;
    }

    public void setCreateDate(LocalDateTime value) {
        CreateDate = value;
    }

    public Integer getCreatorId() {
        return CreatorId;
    }

    public void setCreatorId(Integer value) {
        CreatorId = value;
    }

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
import jakarta.persistence.Table;
import java.time.LocalDateTime;

@Entity
@Table(name = "PageGroup", schema = "{{schema}}")
public class PageGroup {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageGroupId", nullable = false)
    private Integer PageGroupId;

    @Column(name = "GroupName", nullable = false, length = 64)
    private String GroupName;

    @Column(name = "ParentPageGroupId")
    private Integer ParentGroupId;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId", nullable = false)
    private Integer CreatorId;

    public Integer getPageGroupId() {
        return PageGroupId;
    }

    public void setPageGroupId(Integer value) {
        PageGroupId = value;
    }

    public String getGroupName() {
        return GroupName;
    }

    public void setGroupName(String value) {
        GroupName = value;
    }

    public Integer getParentGroupId() {
        return ParentGroupId;
    }

    public void setParentGroupId(Integer value) {
        ParentGroupId = value;
    }

    public LocalDateTime getCreateDate() {
        return CreateDate;
    }

    public void setCreateDate(LocalDateTime value) {
        CreateDate = value;
    }

    public Integer getCreatorId() {
        return CreatorId;
    }

    public void setCreatorId(Integer value) {
        CreatorId = value;
    }
}
```

FILE: PageGroupItem.java | JavaEntity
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
@Table(name = "PageGroupItem", schema = "{{schema}}")
@IdClass(PageGroupItem.PageGroupItemKey.class)
public class PageGroupItem {

    @Id
    @Column(name = "PageId", nullable = false)
    private Integer PageId;

    @Id
    @Column(name = "PageGroupId", nullable = false)
    private Integer PageGroupId;

    @Column(name = "Ordering", nullable = false)
    private int Ordering;

    @Column(name = "CreatorId", nullable = false)
    private Integer CreatorId;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    public Integer getPageId() {
        return PageId;
    }

    public void setPageId(Integer value) {
        PageId = value;
    }

    public Integer getPageGroupId() {
        return PageGroupId;
    }

    public void setPageGroupId(Integer value) {
        PageGroupId = value;
    }

    public int getOrdering() {
        return Ordering;
    }

    public void setOrdering(int value) {
        Ordering = value;
    }

    public Integer getCreatorId() {
        return CreatorId;
    }

    public void setCreatorId(Integer value) {
        CreatorId = value;
    }

    public LocalDateTime getCreateDate() {
        return CreateDate;
    }

    public void setCreateDate(LocalDateTime value) {
        CreateDate = value;
    }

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

FILE: PageAccessRule.java | JavaEntity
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
@Table(name = "PageAccessRule", schema = "{{schema}}")
public class PageAccessRule {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageAccessRuleId", nullable = false)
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

    public Integer getPageAccessRuleId() {
        return PageAccessRuleId;
    }

    public void setPageAccessRuleId(Integer value) {
        PageAccessRuleId = value;
    }

    public Integer getPageId() {
        return PageId;
    }

    public void setPageId(Integer value) {
        PageId = value;
    }

    public String getUserAreaCode() {
        return UserAreaCode;
    }

    public void setUserAreaCode(String value) {
        UserAreaCode = value;
    }

    public Integer getRoleId() {
        return RoleId;
    }

    public void setRoleId(Integer value) {
        RoleId = value;
    }

    public Integer getCreatorId() {
        return CreatorId;
    }

    public void setCreatorId(Integer value) {
        CreatorId = value;
    }

    public LocalDateTime getCreateDate() {
        return CreateDate;
    }

    public void setCreateDate(LocalDateTime value) {
        CreateDate = value;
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
import jakarta.persistence.Table;
import java.time.LocalDateTime;

@Entity
@Table(name = "PageVersion", schema = "{{schema}}")
public class PageVersion {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageVersionId", nullable = false)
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
    private int WorkFlowStatusId;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId", nullable = false)
    private Integer CreatorId;

    @Column(name = "ExcludeFromSitemap", nullable = false)
    private boolean ExcludeFromSitemap;

    @Column(name = "OpenGraphTitle", length = 300)
    private String OpenGraphTitle;

    @Column(name = "OpenGraphDescription")
    private String OpenGraphDescription;

    @Column(name = "OpenGraphImageId")
    private Integer OpenGraphImageId;

    @Column(name = "DisplayVersion", nullable = false)
    private int DisplayVersion;

    public Integer getPageVersionId() {
        return PageVersionId;
    }

    public void setPageVersionId(Integer value) {
        PageVersionId = value;
    }

    public Integer getPageId() {
        return PageId;
    }

    public void setPageId(Integer value) {
        PageId = value;
    }

    public Integer getPageTemplateId() {
        return PageTemplateId;
    }

    public void setPageTemplateId(Integer value) {
        PageTemplateId = value;
    }

    public String getTitle() {
        return Title;
    }

    public void setTitle(String value) {
        Title = value;
    }

    public String getMetaDescription() {
        return MetaDescription;
    }

    public void setMetaDescription(String value) {
        MetaDescription = value;
    }

    public int getWorkFlowStatusId() {
        return WorkFlowStatusId;
    }

    public void setWorkFlowStatusId(int value) {
        WorkFlowStatusId = value;
    }

    public LocalDateTime getCreateDate() {
        return CreateDate;
    }

    public void setCreateDate(LocalDateTime value) {
        CreateDate = value;
    }

    public Integer getCreatorId() {
        return CreatorId;
    }

    public void setCreatorId(Integer value) {
        CreatorId = value;
    }

    public boolean isExcludeFromSitemap() {
        return ExcludeFromSitemap;
    }

    public void setExcludeFromSitemap(boolean value) {
        ExcludeFromSitemap = value;
    }

    public String getOpenGraphTitle() {
        return OpenGraphTitle;
    }

    public void setOpenGraphTitle(String value) {
        OpenGraphTitle = value;
    }

    public String getOpenGraphDescription() {
        return OpenGraphDescription;
    }

    public void setOpenGraphDescription(String value) {
        OpenGraphDescription = value;
    }

    public Integer getOpenGraphImageId() {
        return OpenGraphImageId;
    }

    public void setOpenGraphImageId(Integer value) {
        OpenGraphImageId = value;
    }

    public int getDisplayVersion() {
        return DisplayVersion;
    }

    public void setDisplayVersion(int value) {
        DisplayVersion = value;
    }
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
import jakarta.persistence.Table;
import java.time.LocalDateTime;

@Entity
@Table(name = "PageVersionBlock", schema = "{{schema}}")
public class PageVersionBlock {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageVersionBlockId", nullable = false)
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
    private int Ordering;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId", nullable = false)
    private Integer CreatorId;

    @Column(name = "UpdateDate", nullable = false)
    private LocalDateTime UpdateDate;

    @Column(name = "PageBlockTypeTemplateId")
    private Integer PageBlockTypeTemplateId;

    public Integer getPageVersionBlockId() {
        return PageVersionBlockId;
    }

    public void setPageVersionBlockId(Integer value) {
        PageVersionBlockId = value;
    }

    public Integer getPageVersionId() {
        return PageVersionId;
    }

    public void setPageVersionId(Integer value) {
        PageVersionId = value;
    }

    public Integer getPageTemplateRegionId() {
        return PageTemplateRegionId;
    }

    public void setPageTemplateRegionId(Integer value) {
        PageTemplateRegionId = value;
    }

    public Integer getPageBlockTypeId() {
        return PageBlockTypeId;
    }

    public void setPageBlockTypeId(Integer value) {
        PageBlockTypeId = value;
    }

    public String getSerializedData() {
        return SerializedData;
    }

    public void setSerializedData(String value) {
        SerializedData = value;
    }

    public int getOrdering() {
        return Ordering;
    }

    public void setOrdering(int value) {
        Ordering = value;
    }

    public LocalDateTime getCreateDate() {
        return CreateDate;
    }

    public void setCreateDate(LocalDateTime value) {
        CreateDate = value;
    }

    public Integer getCreatorId() {
        return CreatorId;
    }

    public void setCreatorId(Integer value) {
        CreatorId = value;
    }

    public LocalDateTime getUpdateDate() {
        return UpdateDate;
    }

    public void setUpdateDate(LocalDateTime value) {
        UpdateDate = value;
    }

    public Integer getPageBlockTypeTemplateId() {
        return PageBlockTypeTemplateId;
    }

    public void setPageBlockTypeTemplateId(Integer value) {
        PageBlockTypeTemplateId = value;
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
import jakarta.persistence.Table;
import java.io.Serializable;
import java.util.Objects;

@Entity
@Table(name = "PagePublishStatusQuery", schema = "{{schema}}")
@IdClass(PagePublishStatusQuery.PagePublishStatusQueryKey.class)
public class PagePublishStatusQuery {

    @Id
    @Column(name = "PageId", nullable = false)
    private Integer PageId;

    @Id
    @Column(name = "PublishStatusQueryId", nullable = false)
    private Short PublishStatusQueryId;

    @Column(name = "PageVersionId", nullable = false)
    private Integer PageVersionId;

    public Integer getPageId() {
        return PageId;
    }

    public void setPageId(Integer value) {
        PageId = value;
    }

    public Short getPublishStatusQueryId() {
        return PublishStatusQueryId;
    }

    public void setPublishStatusQueryId(Short value) {
        PublishStatusQueryId = value;
    }

    public Integer getPageVersionId() {
        return PageVersionId;
    }

    public void setPageVersionId(Integer value) {
        PageVersionId = value;
    }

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

FILE: AuthenticateUserCredentialsQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class AuthenticateUserCredentialsQuery {

    public static TypedQuery<User> authenticateUserCredentials(EntityManager em, String userAreaCode, String uniqueUsername) {
        return em.createNativeQuery(
                "SELECT TOP (1) u.* FROM [{{schema}}].[User] u WHERE u.UserAreaCode = ? AND u.IsSystemAccount = 0 AND u.DeletedDate IS NULL AND u.DeactivatedDate IS NULL AND u.UniqueUsername = ?",
                User.class)
            .setParameter(1, userAreaCode)
            .setParameter(2, uniqueUsername);
    }
}
```

FILE: AuthenticateUserCredentialsQuery.sql | SqlQuery
```sql
SELECT TOP (1) u.* FROM [{{schema}}].[User] u WHERE u.UserAreaCode = ? AND u.IsSystemAccount = 0 AND u.DeletedDate IS NULL AND u.DeactivatedDate IS NULL AND u.UniqueUsername = ?
```

FILE: GetAllActiveLocalesQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetAllActiveLocalesQuery {

    public static TypedQuery<Locale> getAllActiveLocales(EntityManager em) {
        return em.createNativeQuery(
                "SELECT l.* FROM [{{schema}}].[Locale] l WHERE l.IsActive = 1 ORDER BY l.LocaleName",
                Locale.class);
    }
}
```

FILE: GetAllActiveLocalesQuery.sql | SqlQuery
```sql
SELECT l.* FROM [{{schema}}].[Locale] l WHERE l.IsActive = 1 ORDER BY l.LocaleName
```

FILE: GetAllPageBlockTypeSummariesQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetAllPageBlockTypeSummariesQuery {

    public static TypedQuery<PageBlockType> getAllPageBlockTypeSummaries(EntityManager em) {
        return em.createNativeQuery(
                "SELECT p.* FROM [{{schema}}].[PageBlockType] p WHERE p.IsArchived = 0 ORDER BY p.Name",
                PageBlockType.class);
    }
}
```

FILE: GetAllPageBlockTypeSummariesQuery.sql | SqlQuery
```sql
SELECT p.* FROM [{{schema}}].[PageBlockType] p WHERE p.IsArchived = 0 ORDER BY p.Name
```

FILE: GetAllPageDirectoryRoutesQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetAllPageDirectoryRoutesQuery {

    public static TypedQuery<PageDirectory> getAllPageDirectoryRoutes(EntityManager em) {
        return em.createNativeQuery(
                "SELECT d.* FROM [{{schema}}].[PageDirectory] d",
                PageDirectory.class);
    }
}
```

FILE: GetAllPageDirectoryRoutesQuery.sql | SqlQuery
```sql
SELECT d.* FROM [{{schema}}].[PageDirectory] d
```

FILE: GetAllPageGroupMicroSummariesQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class GetAllPageGroupMicroSummariesQuery {

    public static Query getAllPageGroupMicroSummaries(EntityManager em) {
        return em.createNativeQuery(
                "SELECT g.GroupName AS Name, g.PageGroupId AS PageGroupId, g.ParentPageGroupId AS ParentGroupId FROM [{{schema}}].[PageGroup] g ORDER BY g.GroupName");
    }
}
```

FILE: GetAllPageGroupMicroSummariesQuery.sql | SqlQuery
```sql
SELECT g.GroupName AS Name, g.PageGroupId AS PageGroupId, g.ParentPageGroupId AS ParentGroupId FROM [{{schema}}].[PageGroup] g ORDER BY g.GroupName
```

FILE: GetAllPageGroupSummariesQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class GetAllPageGroupSummariesQuery {

    public static Query getAllPageGroupSummaries(EntityManager em) {
        return em.createNativeQuery(
                "SELECT g.*, c.*, (SELECT COUNT(*) FROM [{{schema}}].[PageGroupItem] gi WHERE gi.PageGroupId = g.PageGroupId) AS NumPages FROM [{{schema}}].[PageGroup] g INNER JOIN [{{schema}}].[User] c ON c.UserId = g.CreatorId ORDER BY g.GroupName");
    }
}
```

FILE: GetAllPageGroupSummariesQuery.sql | SqlQuery
```sql
SELECT g.*, c.*, (SELECT COUNT(*) FROM [{{schema}}].[PageGroupItem] gi WHERE gi.PageGroupId = g.PageGroupId) AS NumPages FROM [{{schema}}].[PageGroup] g INNER JOIN [{{schema}}].[User] c ON c.UserId = g.CreatorId ORDER BY g.GroupName
```

FILE: GetAllPageTemplateMicroSummariesQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetAllPageTemplateMicroSummariesQuery {

    public static TypedQuery<PageTemplate> getAllPageTemplateMicroSummaries(EntityManager em) {
        return em.createNativeQuery(
                "SELECT p.* FROM [{{schema}}].[PageTemplate] p WHERE p.IsArchived = 0 ORDER BY p.FileName",
                PageTemplate.class);
    }
}
```

FILE: GetAllPageTemplateMicroSummariesQuery.sql | SqlQuery
```sql
SELECT p.* FROM [{{schema}}].[PageTemplate] p WHERE p.IsArchived = 0 ORDER BY p.FileName
```

FILE: GetPageAccessRuleSetDetailsByPageIdQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetPageAccessRuleSetDetailsByPageIdQuery {

    public static TypedQuery<Page> getPageAccessRuleSetDetailsByPageId(EntityManager em, Integer pageId) {
        return em.createNativeQuery(
                "SELECT TOP (1) p.* FROM [{{schema}}].[Page] p WHERE p.PageId = ?",
                Page.class)
            .setParameter(1, pageId);
    }
}
```

FILE: GetPageAccessRuleSetDetailsByPageIdQuery.sql | SqlQuery
```sql
SELECT TOP (1) p.* FROM [{{schema}}].[Page] p WHERE p.PageId = ?
```

FILE: GetPageAccessRuleSetDetailsByPageIdInheritedQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetPageAccessRuleSetDetailsByPageIdInheritedQuery {

    public static TypedQuery<PageDirectoryClosure> getPageAccessRuleSetDetailsByPageIdInherited(EntityManager em, Integer pageDirectoryId) {
        return em.createNativeQuery(
                "SELECT c.* FROM [{{schema}}].[PageDirectoryClosure] c WHERE c.DescendantPageDirectoryId = ? AND EXISTS (SELECT 1 FROM [{{schema}}].[PageDirectoryAccessRule] r WHERE r.PageDirectoryId = c.AncestorPageDirectoryId) ORDER BY c.Distance DESC",
                PageDirectoryClosure.class)
            .setParameter(1, pageDirectoryId);
    }
}
```

FILE: GetPageAccessRuleSetDetailsByPageIdInheritedQuery.sql | SqlQuery
```sql
SELECT c.* FROM [{{schema}}].[PageDirectoryClosure] c WHERE c.DescendantPageDirectoryId = ? AND EXISTS (SELECT 1 FROM [{{schema}}].[PageDirectoryAccessRule] r WHERE r.PageDirectoryId = c.AncestorPageDirectoryId) ORDER BY c.Distance DESC
```

FILE: GetPageDetailsByIdQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetPageDetailsByIdQuery {

    public static TypedQuery<PageVersion> getPageDetailsById(EntityManager em, Integer id) {
        return em.createNativeQuery(
                "SELECT TOP (1) v.* FROM [{{schema}}].[PageVersion] v INNER JOIN [{{schema}}].[PageTemplate] t ON t.PageTemplateId = v.PageTemplateId WHERE t.IsArchived = 0 AND v.PageId = ? ORDER BY CASE WHEN v.WorkFlowStatusId = 0 THEN 1 ELSE 0 END DESC, CASE WHEN v.WorkFlowStatusId = 1 THEN 1 ELSE 0 END DESC, v.CreateDate DESC",
                PageVersion.class)
            .setParameter(1, id);
    }
}
```

FILE: GetPageDetailsByIdQuery.sql | SqlQuery
```sql
SELECT TOP (1) v.* FROM [{{schema}}].[PageVersion] v INNER JOIN [{{schema}}].[PageTemplate] t ON t.PageTemplateId = v.PageTemplateId WHERE t.IsArchived = 0 AND v.PageId = ? ORDER BY CASE WHEN v.WorkFlowStatusId = 0 THEN 1 ELSE 0 END DESC, CASE WHEN v.WorkFlowStatusId = 1 THEN 1 ELSE 0 END DESC, v.CreateDate DESC
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetPageDirectoryAccessDetailsByPageDirectoryIdQuery {

    public static TypedQuery<PageDirectory> getPageDirectoryAccessDetailsByPageDirectoryId(EntityManager em, Integer pageDirectoryId) {
        return em.createNativeQuery(
                "SELECT TOP (1) d.* FROM [{{schema}}].[PageDirectory] d WHERE d.PageDirectoryId = ?",
                PageDirectory.class)
            .setParameter(1, pageDirectoryId);
    }
}
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdQuery.sql | SqlQuery
```sql
SELECT TOP (1) d.* FROM [{{schema}}].[PageDirectory] d WHERE d.PageDirectoryId = ?
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdInheritedQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetPageDirectoryAccessDetailsByPageDirectoryIdInheritedQuery {

    public static TypedQuery<PageDirectoryClosure> getPageDirectoryAccessDetailsByPageDirectoryIdInherited(EntityManager em, Integer pageDirectoryId) {
        return em.createNativeQuery(
                "SELECT c.* FROM [{{schema}}].[PageDirectoryClosure] c WHERE c.DescendantPageDirectoryId = ? AND c.AncestorPageDirectoryId <> c.DescendantPageDirectoryId AND EXISTS (SELECT 1 FROM [{{schema}}].[PageDirectoryAccessRule] r WHERE r.PageDirectoryId = c.AncestorPageDirectoryId) ORDER BY c.Distance DESC",
                PageDirectoryClosure.class)
            .setParameter(1, pageDirectoryId);
    }
}
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdInheritedQuery.sql | SqlQuery
```sql
SELECT c.* FROM [{{schema}}].[PageDirectoryClosure] c WHERE c.DescendantPageDirectoryId = ? AND c.AncestorPageDirectoryId <> c.DescendantPageDirectoryId AND EXISTS (SELECT 1 FROM [{{schema}}].[PageDirectoryAccessRule] r WHERE r.PageDirectoryId = c.AncestorPageDirectoryId) ORDER BY c.Distance DESC
```

FILE: GetPageDirectoryEntityMicroSummariesByIdRangeQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;
import java.util.Collection;
import java.util.stream.Collectors;

public final class GetPageDirectoryEntityMicroSummariesByIdRangeQuery {

    public static Query getPageDirectoryEntityMicroSummariesByIdRange(EntityManager em, Collection<Integer> pageDirectoryIds) {
        String json = pageDirectoryIds.stream().map(String::valueOf).collect(Collectors.joining(",", "[", "]"));
        return em.createNativeQuery(
                "SELECT d.PageDirectoryId AS RootEntityId, COALESCE(d.Name, d.UrlPath) AS RootEntityTitle FROM [{{schema}}].[PageDirectory] d WHERE d.PageDirectoryId IN (SELECT CAST([value] AS int) FROM OPENJSON(?))")
            .setParameter(1, json);
    }
}
```

FILE: GetPageDirectoryEntityMicroSummariesByIdRangeQuery.sql | SqlQuery
```sql
SELECT d.PageDirectoryId AS RootEntityId, COALESCE(d.Name, d.UrlPath) AS RootEntityTitle FROM [{{schema}}].[PageDirectory] d WHERE d.PageDirectoryId IN (SELECT CAST([value] AS int) FROM OPENJSON(?))
```

FILE: GetPageDirectoryTreeQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class GetPageDirectoryTreeQuery {

    public static Query getPageDirectoryTree(EntityManager em) {
        return em.createNativeQuery(
                "SELECT d.*, c.*, (SELECT COUNT(*) FROM [{{schema}}].[Page] p WHERE p.PageDirectoryId = d.PageDirectoryId) AS NumPages FROM [{{schema}}].[PageDirectory] d INNER JOIN [{{schema}}].[User] c ON c.UserId = d.CreatorId");
    }
}
```

FILE: GetPageDirectoryTreeQuery.sql | SqlQuery
```sql
SELECT d.*, c.*, (SELECT COUNT(*) FROM [{{schema}}].[Page] p WHERE p.PageDirectoryId = d.PageDirectoryId) AS NumPages FROM [{{schema}}].[PageDirectory] d INNER JOIN [{{schema}}].[User] c ON c.UserId = d.CreatorId
```

FILE: GetPageRegionDetailsByPageVersionIdQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetPageRegionDetailsByPageVersionIdQuery {

    public static TypedQuery<PageVersionBlock> getPageRegionDetailsByPageVersionId(EntityManager em, Integer pageVersionId) {
        return em.createNativeQuery(
                "SELECT b.* FROM [{{schema}}].[PageVersionBlock] b INNER JOIN [{{schema}}].[PageBlockType] bt ON bt.PageBlockTypeId = b.PageBlockTypeId WHERE bt.IsArchived = 0 AND b.PageVersionId = ?",
                PageVersionBlock.class)
            .setParameter(1, pageVersionId);
    }
}
```

FILE: GetPageRegionDetailsByPageVersionIdQuery.sql | SqlQuery
```sql
SELECT b.* FROM [{{schema}}].[PageVersionBlock] b INNER JOIN [{{schema}}].[PageBlockType] bt ON bt.PageBlockTypeId = b.PageBlockTypeId WHERE bt.IsArchived = 0 AND b.PageVersionId = ?
```

FILE: GetPageRenderDetailsByIdQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetPageRenderDetailsByIdQuery {

    public static TypedQuery<PageVersion> getPageRenderDetailsById(EntityManager em, Integer pageId, Integer pageVersionId) {
        return em.createNativeQuery(
                "SELECT TOP (1) v.* FROM [{{schema}}].[PageVersion] v INNER JOIN [{{schema}}].[PageTemplate] t ON t.PageTemplateId = v.PageTemplateId WHERE t.IsArchived = 0 AND v.PageId = ? AND v.PageVersionId = ?",
                PageVersion.class)
            .setParameter(1, pageId)
            .setParameter(2, pageVersionId);
    }
}
```

FILE: GetPageRenderDetailsByIdQuery.sql | SqlQuery
```sql
SELECT TOP (1) v.* FROM [{{schema}}].[PageVersion] v INNER JOIN [{{schema}}].[PageTemplate] t ON t.PageTemplateId = v.PageTemplateId WHERE t.IsArchived = 0 AND v.PageId = ? AND v.PageVersionId = ?
```

FILE: GetPageRenderDetailsByIdPageBlocksQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetPageRenderDetailsByIdPageBlocksQuery {

    public static TypedQuery<PageVersionBlock> getPageRenderDetailsByIdPageBlocks(EntityManager em, Integer pageVersionId) {
        return em.createNativeQuery(
                "SELECT b.* FROM [{{schema}}].[PageVersionBlock] b INNER JOIN [{{schema}}].[PageBlockType] bt ON bt.PageBlockTypeId = b.PageBlockTypeId WHERE bt.IsArchived = 0 AND b.PageVersionId = ?",
                PageVersionBlock.class)
            .setParameter(1, pageVersionId);
    }
}
```

FILE: GetPageRenderDetailsByIdPageBlocksQuery.sql | SqlQuery
```sql
SELECT b.* FROM [{{schema}}].[PageVersionBlock] b INNER JOIN [{{schema}}].[PageBlockType] bt ON bt.PageBlockTypeId = b.PageBlockTypeId WHERE bt.IsArchived = 0 AND b.PageVersionId = ?
```

FILE: GetPageRenderDetailsByIdRangePageBlocksQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
import java.util.Collection;
import java.util.stream.Collectors;

public final class GetPageRenderDetailsByIdRangePageBlocksQuery {

    public static TypedQuery<PageVersionBlock> getPageRenderDetailsByIdRangePageBlocks(EntityManager em, Collection<Integer> versionIds) {
        String json = versionIds.stream().map(String::valueOf).collect(Collectors.joining(",", "[", "]"));
        return em.createNativeQuery(
                "SELECT b.* FROM [{{schema}}].[PageVersionBlock] b INNER JOIN [{{schema}}].[PageBlockType] bt ON bt.PageBlockTypeId = b.PageBlockTypeId WHERE bt.IsArchived = 0 AND b.PageVersionId IN (SELECT CAST([value] AS int) FROM OPENJSON(?))",
                PageVersionBlock.class)
            .setParameter(1, json);
    }
}
```

FILE: GetPageRenderDetailsByIdRangePageBlocksQuery.sql | SqlQuery
```sql
SELECT b.* FROM [{{schema}}].[PageVersionBlock] b INNER JOIN [{{schema}}].[PageBlockType] bt ON bt.PageBlockTypeId = b.PageBlockTypeId WHERE bt.IsArchived = 0 AND b.PageVersionId IN (SELECT CAST([value] AS int) FROM OPENJSON(?))
```

FILE: GetPageRenderSummaryByIdQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetPageRenderSummaryByIdQuery {

    public static TypedQuery<PageVersion> getPageRenderSummaryById(EntityManager em, Integer pageId, Integer pageVersionId) {
        return em.createNativeQuery(
                "SELECT TOP (1) v.* FROM [{{schema}}].[PageVersion] v INNER JOIN [{{schema}}].[PageTemplate] t ON t.PageTemplateId = v.PageTemplateId WHERE t.IsArchived = 0 AND v.PageId = ? AND v.PageVersionId = ?",
                PageVersion.class)
            .setParameter(1, pageId)
            .setParameter(2, pageVersionId);
    }
}
```

FILE: GetPageRenderSummaryByIdQuery.sql | SqlQuery
```sql
SELECT TOP (1) v.* FROM [{{schema}}].[PageVersion] v INNER JOIN [{{schema}}].[PageTemplate] t ON t.PageTemplateId = v.PageTemplateId WHERE t.IsArchived = 0 AND v.PageId = ? AND v.PageVersionId = ?
```

FILE: GetPageRouteLookupQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetPageRouteLookupQuery {

    public static TypedQuery<Page> getPageRouteLookup(EntityManager em) {
        return em.createNativeQuery(
                "SELECT p.* FROM [{{schema}}].[Page] p",
                Page.class);
    }
}
```

FILE: GetPageRouteLookupQuery.sql | SqlQuery
```sql
SELECT p.* FROM [{{schema}}].[Page] p
```

FILE: GetPageRouteLookupPageVersionsQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class GetPageRouteLookupPageVersionsQuery {

    public static Query getPageRouteLookupPageVersions(EntityManager em) {
        return em.createNativeQuery(
                "SELECT v.PageId, v.PageVersionId, v.Title, v.WorkFlowStatusId, v.CreateDate, v.ExcludeFromSitemap, v.PageTemplateId FROM [{{schema}}].[PageVersion] v INNER JOIN [{{schema}}].[PageTemplate] t ON t.PageTemplateId = v.PageTemplateId WHERE t.IsArchived = 0");
    }
}
```

FILE: GetPageRouteLookupPageVersionsQuery.sql | SqlQuery
```sql
SELECT v.PageId, v.PageVersionId, v.Title, v.WorkFlowStatusId, v.CreateDate, v.ExcludeFromSitemap, v.PageTemplateId FROM [{{schema}}].[PageVersion] v INNER JOIN [{{schema}}].[PageTemplate] t ON t.PageTemplateId = v.PageTemplateId WHERE t.IsArchived = 0
```

FILE: GetPageRouteLookupPageTemplatesQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class GetPageRouteLookupPageTemplatesQuery {

    public static Query getPageRouteLookupPageTemplates(EntityManager em) {
        return em.createNativeQuery(
                "SELECT t.PageTemplateId, CASE WHEN EXISTS (SELECT 1 FROM [{{schema}}].[PageTemplateRegion] r WHERE r.PageTemplateId = t.PageTemplateId AND r.IsCustomEntityRegion = 0) THEN CAST(1 AS bit) ELSE CAST(0 AS bit) END AS HasPageRegions, CASE WHEN EXISTS (SELECT 1 FROM [{{schema}}].[PageTemplateRegion] r WHERE r.PageTemplateId = t.PageTemplateId AND r.IsCustomEntityRegion = 1) THEN CAST(1 AS bit) ELSE CAST(0 AS bit) END AS HasCustomEntityRegions FROM [{{schema}}].[PageTemplate] t WHERE t.IsArchived = 0");
    }
}
```

FILE: GetPageRouteLookupPageTemplatesQuery.sql | SqlQuery
```sql
SELECT t.PageTemplateId, CASE WHEN EXISTS (SELECT 1 FROM [{{schema}}].[PageTemplateRegion] r WHERE r.PageTemplateId = t.PageTemplateId AND r.IsCustomEntityRegion = 0) THEN CAST(1 AS bit) ELSE CAST(0 AS bit) END AS HasPageRegions, CASE WHEN EXISTS (SELECT 1 FROM [{{schema}}].[PageTemplateRegion] r WHERE r.PageTemplateId = t.PageTemplateId AND r.IsCustomEntityRegion = 1) THEN CAST(1 AS bit) ELSE CAST(0 AS bit) END AS HasCustomEntityRegions FROM [{{schema}}].[PageTemplate] t WHERE t.IsArchived = 0
```

FILE: GetPageRouteLookupAccessRulesQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetPageRouteLookupAccessRulesQuery {

    public static TypedQuery<PageAccessRule> getPageRouteLookupAccessRules(EntityManager em) {
        return em.createNativeQuery(
                "SELECT r.* FROM [{{schema}}].[PageAccessRule] r ORDER BY r.UserAreaCode ASC, r.RoleId ASC",
                PageAccessRule.class);
    }
}
```

FILE: GetPageRouteLookupAccessRulesQuery.sql | SqlQuery
```sql
SELECT r.* FROM [{{schema}}].[PageAccessRule] r ORDER BY r.UserAreaCode ASC, r.RoleId ASC
```

FILE: GetPageSummariesByIdRangeQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
import java.util.Collection;
import java.util.stream.Collectors;

public final class GetPageSummariesByIdRangeQuery {

    public static TypedQuery<Page> getPageSummariesByIdRange(EntityManager em, Collection<Integer> pageIds) {
        String json = pageIds.stream().map(String::valueOf).collect(Collectors.joining(",", "[", "]"));
        return em.createNativeQuery(
                "SELECT p.* FROM [{{schema}}].[PagePublishStatusQuery] ps INNER JOIN [{{schema}}].[Page] p ON p.PageId = ps.PageId INNER JOIN [{{schema}}].[PageVersion] v ON v.PageVersionId = ps.PageVersionId INNER JOIN [{{schema}}].[PageTemplate] t ON t.PageTemplateId = v.PageTemplateId WHERE ps.PublishStatusQueryId = 0 AND t.IsArchived = 0 AND ps.PageId IN (SELECT CAST([value] AS int) FROM OPENJSON(?))",
                Page.class)
            .setParameter(1, json);
    }
}
```

FILE: GetPageSummariesByIdRangeQuery.sql | SqlQuery
```sql
SELECT p.* FROM [{{schema}}].[PagePublishStatusQuery] ps INNER JOIN [{{schema}}].[Page] p ON p.PageId = ps.PageId INNER JOIN [{{schema}}].[PageVersion] v ON v.PageVersionId = ps.PageVersionId INNER JOIN [{{schema}}].[PageTemplate] t ON t.PageTemplateId = v.PageTemplateId WHERE ps.PublishStatusQueryId = 0 AND t.IsArchived = 0 AND ps.PageId IN (SELECT CAST([value] AS int) FROM OPENJSON(?))
```

FILE: GetPageTemplateDetailsByIdQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetPageTemplateDetailsByIdQuery {

    public static TypedQuery<PageTemplate> getPageTemplateDetailsById(EntityManager em, Integer pageTemplateId) {
        return em.createNativeQuery(
                "SELECT TOP (1) t.* FROM [{{schema}}].[PageTemplate] t WHERE t.PageTemplateId = ?",
                PageTemplate.class)
            .setParameter(1, pageTemplateId);
    }
}
```

FILE: GetPageTemplateDetailsByIdQuery.sql | SqlQuery
```sql
SELECT TOP (1) t.* FROM [{{schema}}].[PageTemplate] t WHERE t.PageTemplateId = ?
```

FILE: GetPageVersionBlockEntityMicroSummariesByIdRangeQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;
import java.util.Collection;
import java.util.stream.Collectors;

public final class GetPageVersionBlockEntityMicroSummariesByIdRangeQuery {

    public static Query getPageVersionBlockEntityMicroSummariesByIdRange(EntityManager em, Collection<Integer> pageVersionBlockIds) {
        String json = pageVersionBlockIds.stream().map(String::valueOf).collect(Collectors.joining(",", "[", "]"));
        return em.createNativeQuery(
                "SELECT b.PageVersionBlockId AS ChildEntityId, v.PageId AS RootEntityId, v.Title AS RootEntityTitle, CASE WHEN (SELECT COUNT(*) FROM [{{schema}}].[PagePublishStatusQuery] ps WHERE ps.PageVersionId = v.PageVersionId) = 0 THEN CAST(1 AS bit) ELSE CAST(0 AS bit) END AS IsPreviousVersion FROM [{{schema}}].[PageVersionBlock] b INNER JOIN [{{schema}}].[PageBlockType] bt ON bt.PageBlockTypeId = b.PageBlockTypeId INNER JOIN [{{schema}}].[PageVersion] v ON v.PageVersionId = b.PageVersionId WHERE bt.IsArchived = 0 AND b.PageVersionBlockId IN (SELECT CAST([value] AS int) FROM OPENJSON(?))")
            .setParameter(1, json);
    }
}
```

FILE: GetPageVersionBlockEntityMicroSummariesByIdRangeQuery.sql | SqlQuery
```sql
SELECT b.PageVersionBlockId AS ChildEntityId, v.PageId AS RootEntityId, v.Title AS RootEntityTitle, CASE WHEN (SELECT COUNT(*) FROM [{{schema}}].[PagePublishStatusQuery] ps WHERE ps.PageVersionId = v.PageVersionId) = 0 THEN CAST(1 AS bit) ELSE CAST(0 AS bit) END AS IsPreviousVersion FROM [{{schema}}].[PageVersionBlock] b INNER JOIN [{{schema}}].[PageBlockType] bt ON bt.PageBlockTypeId = b.PageBlockTypeId INNER JOIN [{{schema}}].[PageVersion] v ON v.PageVersionId = b.PageVersionId WHERE bt.IsArchived = 0 AND b.PageVersionBlockId IN (SELECT CAST([value] AS int) FROM OPENJSON(?))
```

FILE: GetPageVersionBlockRenderDetailsByIdQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class GetPageVersionBlockRenderDetailsByIdQuery {

    public static Query getPageVersionBlockRenderDetailsById(EntityManager em, Integer pageVersionBlockId) {
        return em.createNativeQuery(
                "SELECT TOP (1) b.*, bt.FileName AS BlockTypeFileName FROM [{{schema}}].[PageVersionBlock] b INNER JOIN [{{schema}}].[PageBlockType] bt ON bt.PageBlockTypeId = b.PageBlockTypeId WHERE bt.IsArchived = 0 AND b.PageVersionBlockId = ?")
            .setParameter(1, pageVersionBlockId);
    }
}
```

FILE: GetPageVersionBlockRenderDetailsByIdQuery.sql | SqlQuery
```sql
SELECT TOP (1) b.*, bt.FileName AS BlockTypeFileName FROM [{{schema}}].[PageVersionBlock] b INNER JOIN [{{schema}}].[PageBlockType] bt ON bt.PageBlockTypeId = b.PageBlockTypeId WHERE bt.IsArchived = 0 AND b.PageVersionBlockId = ?
```

FILE: GetPageVersionBlockRenderDetailsByIdOrderedBlockIdsQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class GetPageVersionBlockRenderDetailsByIdOrderedBlockIdsQuery {

    public static Query getPageVersionBlockRenderDetailsByIdOrderedBlockIds(EntityManager em, Integer pageVersionId, Integer pageTemplateRegionId) {
        return em.createNativeQuery(
                "SELECT b.PageVersionBlockId FROM [{{schema}}].[PageVersionBlock] b INNER JOIN [{{schema}}].[PageBlockType] bt ON bt.PageBlockTypeId = b.PageBlockTypeId WHERE bt.IsArchived = 0 AND b.PageVersionId = ? AND b.PageTemplateRegionId = ? ORDER BY b.Ordering")
            .setParameter(1, pageVersionId)
            .setParameter(2, pageTemplateRegionId);
    }
}
```

FILE: GetPageVersionBlockRenderDetailsByIdOrderedBlockIdsQuery.sql | SqlQuery
```sql
SELECT b.PageVersionBlockId FROM [{{schema}}].[PageVersionBlock] b INNER JOIN [{{schema}}].[PageBlockType] bt ON bt.PageBlockTypeId = b.PageBlockTypeId WHERE bt.IsArchived = 0 AND b.PageVersionId = ? AND b.PageTemplateRegionId = ? ORDER BY b.Ordering
```

FILE: GetPageVersionEntityMicroSummariesByIdRangeQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;
import java.util.Collection;
import java.util.stream.Collectors;

public final class GetPageVersionEntityMicroSummariesByIdRangeQuery {

    public static Query getPageVersionEntityMicroSummariesByIdRange(EntityManager em, Collection<Integer> pageVersionIds) {
        String json = pageVersionIds.stream().map(String::valueOf).collect(Collectors.joining(",", "[", "]"));
        return em.createNativeQuery(
                "SELECT v.PageVersionId AS ChildEntityId, v.PageId AS RootEntityId, v.Title AS RootEntityTitle, CASE WHEN (SELECT COUNT(*) FROM [{{schema}}].[PagePublishStatusQuery] ps WHERE ps.PageVersionId = v.PageVersionId) = 0 THEN CAST(1 AS bit) ELSE CAST(0 AS bit) END AS IsPreviousVersion FROM [{{schema}}].[PageVersion] v WHERE v.PageVersionId IN (SELECT CAST([value] AS int) FROM OPENJSON(?))")
            .setParameter(1, json);
    }
}
```

FILE: GetPageVersionEntityMicroSummariesByIdRangeQuery.sql | SqlQuery
```sql
SELECT v.PageVersionId AS ChildEntityId, v.PageId AS RootEntityId, v.Title AS RootEntityTitle, CASE WHEN (SELECT COUNT(*) FROM [{{schema}}].[PagePublishStatusQuery] ps WHERE ps.PageVersionId = v.PageVersionId) = 0 THEN CAST(1 AS bit) ELSE CAST(0 AS bit) END AS IsPreviousVersion FROM [{{schema}}].[PageVersion] v WHERE v.PageVersionId IN (SELECT CAST([value] AS int) FROM OPENJSON(?))
```

FILE: GetPageVersionSummariesByPageIdQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetPageVersionSummariesByPageIdQuery {

    public static TypedQuery<PageVersion> getPageVersionSummariesByPageId(EntityManager em, Integer id) {
        return em.createNativeQuery(
                "SELECT v.* FROM [{{schema}}].[PageVersion] v INNER JOIN [{{schema}}].[PageTemplate] t ON t.PageTemplateId = v.PageTemplateId WHERE t.IsArchived = 0 AND v.PageId = ? ORDER BY CASE WHEN v.WorkFlowStatusId = 0 THEN 1 ELSE 0 END DESC, v.CreateDate DESC",
                PageVersion.class)
            .setParameter(1, id);
    }
}
```

FILE: GetPageVersionSummariesByPageIdQuery.sql | SqlQuery
```sql
SELECT v.* FROM [{{schema}}].[PageVersion] v INNER JOIN [{{schema}}].[PageTemplate] t ON t.PageTemplateId = v.PageTemplateId WHERE t.IsArchived = 0 AND v.PageId = ? ORDER BY CASE WHEN v.WorkFlowStatusId = 0 THEN 1 ELSE 0 END DESC, v.CreateDate DESC
```

FILE: GetRoleDetailsByRoleCodeQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class GetRoleDetailsByRoleCodeQuery {

    public static Query getRoleDetailsByRoleCode(EntityManager em) {
        return em.createNativeQuery(
                "SELECT r.RoleCode, r.RoleId FROM [{{schema}}].[Role] r WHERE r.RoleCode IS NOT NULL");
    }
}
```

FILE: GetRoleDetailsByRoleCodeQuery.sql | SqlQuery
```sql
SELECT r.RoleCode, r.RoleId FROM [{{schema}}].[Role] r WHERE r.RoleCode IS NOT NULL
```

FILE: GetUpdateCurrentUserCommandByIdQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class GetUpdateCurrentUserCommandByIdQuery {

    public static Query getUpdateCurrentUserCommandById(EntityManager em, Integer userId) {
        return em.createNativeQuery(
                "SELECT TOP (1) u.Email, u.FirstName, u.LastName FROM [{{schema}}].[User] u WHERE u.IsSystemAccount = 0 AND u.DeletedDate IS NULL AND u.DeactivatedDate IS NULL AND u.UserId = ?")
            .setParameter(1, userId);
    }
}
```

FILE: GetUpdateCurrentUserCommandByIdQuery.sql | SqlQuery
```sql
SELECT TOP (1) u.Email, u.FirstName, u.LastName FROM [{{schema}}].[User] u WHERE u.IsSystemAccount = 0 AND u.DeletedDate IS NULL AND u.DeactivatedDate IS NULL AND u.UserId = ?
```

FILE: GetUpdatePageAccessRuleSetCommandByIdQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetUpdatePageAccessRuleSetCommandByIdQuery {

    public static TypedQuery<Page> getUpdatePageAccessRuleSetCommandById(EntityManager em, Integer id) {
        return em.createNativeQuery(
                "SELECT TOP (1) p.* FROM [{{schema}}].[Page] p WHERE p.PageId = ?",
                Page.class)
            .setParameter(1, id);
    }
}
```

FILE: GetUpdatePageAccessRuleSetCommandByIdQuery.sql | SqlQuery
```sql
SELECT TOP (1) p.* FROM [{{schema}}].[Page] p WHERE p.PageId = ?
```

FILE: GetUpdatePageCommandByIdQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetUpdatePageCommandByIdQuery {

    public static TypedQuery<Page> getUpdatePageCommandById(EntityManager em, Integer id) {
        return em.createNativeQuery(
                "SELECT TOP (1) p.* FROM [{{schema}}].[Page] p WHERE p.PageId = ?",
                Page.class)
            .setParameter(1, id);
    }
}
```

FILE: GetUpdatePageCommandByIdQuery.sql | SqlQuery
```sql
SELECT TOP (1) p.* FROM [{{schema}}].[Page] p WHERE p.PageId = ?
```

FILE: GetUpdatePageDirectoryAccessRuleSetCommandByIdQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetUpdatePageDirectoryAccessRuleSetCommandByIdQuery {

    public static TypedQuery<PageDirectory> getUpdatePageDirectoryAccessRuleSetCommandById(EntityManager em, Integer id) {
        return em.createNativeQuery(
                "SELECT TOP (1) d.* FROM [{{schema}}].[PageDirectory] d WHERE d.PageDirectoryId = ?",
                PageDirectory.class)
            .setParameter(1, id);
    }
}
```

FILE: GetUpdatePageDirectoryAccessRuleSetCommandByIdQuery.sql | SqlQuery
```sql
SELECT TOP (1) d.* FROM [{{schema}}].[PageDirectory] d WHERE d.PageDirectoryId = ?
```

FILE: GetUpdatePageDirectoryCommandByIdQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetUpdatePageDirectoryCommandByIdQuery {

    public static TypedQuery<PageDirectory> getUpdatePageDirectoryCommandById(EntityManager em, Integer id) {
        return em.createNativeQuery(
                "SELECT TOP (1) d.* FROM [{{schema}}].[PageDirectory] d WHERE d.PageDirectoryId = ?",
                PageDirectory.class)
            .setParameter(1, id);
    }
}
```

FILE: GetUpdatePageDirectoryCommandByIdQuery.sql | SqlQuery
```sql
SELECT TOP (1) d.* FROM [{{schema}}].[PageDirectory] d WHERE d.PageDirectoryId = ?
```

FILE: GetUpdatePageDraftVersionCommandByIdQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class GetUpdatePageDraftVersionCommandByIdQuery {

    public static Query getUpdatePageDraftVersionCommandById(EntityManager em, Integer id) {
        return em.createNativeQuery(
                "SELECT TOP (1) v.MetaDescription, v.OpenGraphDescription, v.OpenGraphImageId, v.OpenGraphTitle, v.PageId, CASE WHEN v.ExcludeFromSitemap = 0 THEN CAST(1 AS bit) ELSE CAST(0 AS bit) END AS ShowInSiteMap, v.Title FROM [{{schema}}].[PageVersion] v INNER JOIN [{{schema}}].[PageTemplate] t ON t.PageTemplateId = v.PageTemplateId WHERE t.IsArchived = 0 AND v.PageId = ? AND v.WorkFlowStatusId = 0")
            .setParameter(1, id);
    }
}
```

FILE: GetUpdatePageDraftVersionCommandByIdQuery.sql | SqlQuery
```sql
SELECT TOP (1) v.MetaDescription, v.OpenGraphDescription, v.OpenGraphImageId, v.OpenGraphTitle, v.PageId, CASE WHEN v.ExcludeFromSitemap = 0 THEN CAST(1 AS bit) ELSE CAST(0 AS bit) END AS ShowInSiteMap, v.Title FROM [{{schema}}].[PageVersion] v INNER JOIN [{{schema}}].[PageTemplate] t ON t.PageTemplateId = v.PageTemplateId WHERE t.IsArchived = 0 AND v.PageId = ? AND v.WorkFlowStatusId = 0
```

FILE: GetUpdatePageVersionBlockCommandByIdQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class GetUpdatePageVersionBlockCommandByIdQuery {

    public static Query getUpdatePageVersionBlockCommandById(EntityManager em, Integer id) {
        return em.createNativeQuery(
                "SELECT TOP (1) b.*, bt.FileName AS BlockTypeFileName FROM [{{schema}}].[PageVersionBlock] b INNER JOIN [{{schema}}].[PageBlockType] bt ON bt.PageBlockTypeId = b.PageBlockTypeId WHERE b.PageVersionBlockId = ?")
            .setParameter(1, id);
    }
}
```

FILE: GetUpdatePageVersionBlockCommandByIdQuery.sql | SqlQuery
```sql
SELECT TOP (1) b.*, bt.FileName AS BlockTypeFileName FROM [{{schema}}].[PageVersionBlock] b INNER JOIN [{{schema}}].[PageBlockType] bt ON bt.PageBlockTypeId = b.PageBlockTypeId WHERE b.PageVersionBlockId = ?
```

FILE: GetUpdateUserCommandByIdQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetUpdateUserCommandByIdQuery {

    public static TypedQuery<User> getUpdateUserCommandById(EntityManager em, Integer id) {
        return em.createNativeQuery(
                "SELECT TOP (1) u.* FROM [{{schema}}].[User] u WHERE u.DeletedDate IS NULL AND u.IsSystemAccount = 0 AND u.UserId = ?",
                User.class)
            .setParameter(1, id);
    }
}
```

FILE: GetUpdateUserCommandByIdQuery.sql | SqlQuery
```sql
SELECT TOP (1) u.* FROM [{{schema}}].[User] u WHERE u.DeletedDate IS NULL AND u.IsSystemAccount = 0 AND u.UserId = ?
```

FILE: GetUserDetailsByIdQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetUserDetailsByIdQuery {

    public static TypedQuery<User> getUserDetailsById(EntityManager em, Integer userId) {
        return em.createNativeQuery(
                "SELECT TOP (1) u.* FROM [{{schema}}].[User] u WHERE u.UserId = ?",
                User.class)
            .setParameter(1, userId);
    }
}
```

FILE: GetUserDetailsByIdQuery.sql | SqlQuery
```sql
SELECT TOP (1) u.* FROM [{{schema}}].[User] u WHERE u.UserId = ?
```

FILE: GetUserMicroSummaryByEmailQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetUserMicroSummaryByEmailQuery {

    public static TypedQuery<User> getUserMicroSummaryByEmail(EntityManager em, String userAreaCode, String email) {
        return em.createNativeQuery(
                "SELECT TOP (1) u.* FROM [{{schema}}].[User] u WHERE u.UserAreaCode = ? AND u.Email = ?",
                User.class)
            .setParameter(1, userAreaCode)
            .setParameter(2, email);
    }
}
```

FILE: GetUserMicroSummaryByEmailQuery.sql | SqlQuery
```sql
SELECT TOP (1) u.* FROM [{{schema}}].[User] u WHERE u.UserAreaCode = ? AND u.Email = ?
```

FILE: GetUserMicroSummaryByIdQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetUserMicroSummaryByIdQuery {

    public static TypedQuery<User> getUserMicroSummaryById(EntityManager em, Integer userId) {
        return em.createNativeQuery(
                "SELECT TOP (1) u.* FROM [{{schema}}].[User] u WHERE u.UserId = ?",
                User.class)
            .setParameter(1, userId);
    }
}
```

FILE: GetUserMicroSummaryByIdQuery.sql | SqlQuery
```sql
SELECT TOP (1) u.* FROM [{{schema}}].[User] u WHERE u.UserId = ?
```

FILE: GetUserMicroSummaryByUsernameQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetUserMicroSummaryByUsernameQuery {

    public static TypedQuery<User> getUserMicroSummaryByUsername(EntityManager em, String userAreaCode, String uniqueUsername) {
        return em.createNativeQuery(
                "SELECT TOP (1) u.* FROM [{{schema}}].[User] u WHERE u.UserAreaCode = ? AND u.UniqueUsername = ?",
                User.class)
            .setParameter(1, userAreaCode)
            .setParameter(2, uniqueUsername);
    }
}
```

FILE: GetUserMicroSummaryByUsernameQuery.sql | SqlQuery
```sql
SELECT TOP (1) u.* FROM [{{schema}}].[User] u WHERE u.UserAreaCode = ? AND u.UniqueUsername = ?
```

FILE: GetUserSummaryByIdQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetUserSummaryByIdQuery {

    public static TypedQuery<User> getUserSummaryById(EntityManager em, Integer userId) {
        return em.createNativeQuery(
                "SELECT TOP (1) u.* FROM [{{schema}}].[User] u WHERE u.UserId = ?",
                User.class)
            .setParameter(1, userId);
    }
}
```

FILE: GetUserSummaryByIdQuery.sql | SqlQuery
```sql
SELECT TOP (1) u.* FROM [{{schema}}].[User] u WHERE u.UserId = ?
```

FILE: ValidateUserAccountVerificationByEmailQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class ValidateUserAccountVerificationByEmailQuery {

    public static Query validateUserAccountVerificationByEmail(EntityManager em, Integer userId) {
        return em.createNativeQuery(
                "SELECT TOP (1) u.Email FROM [{{schema}}].[User] u WHERE u.UserId = ?")
            .setParameter(1, userId);
    }
}
```

FILE: ValidateUserAccountVerificationByEmailQuery.sql | SqlQuery
```sql
SELECT TOP (1) u.Email FROM [{{schema}}].[User] u WHERE u.UserId = ?
```

REPORT:

```json
{
  "model": "OpenAI GPT-5.1",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The input namespace Cofoundry.Domain.Data was retained as the Java package for entities and queries.",
    "Navigation properties and non-persistent helper methods were not mapped because all database columns are mapped directly and queries were expressed as native SQL.",
    "The query class and method names are based on the query names in the input; auxiliary database queries extracted from a handler received descriptive suffixes.",
    "Commented-out or missing query bodies in the input were not translated.",
    "WorkFlowStatus.Draft was assumed to be 0, WorkFlowStatus.Published was assumed to be 1, and PublishStatusQuery.Latest was assumed to be 0.",
    "For collection-valued Contains filters, a JSON array parameter and SQL Server OPENJSON were used so the query remains a single static native query.",
    "Projection members supplied by non-database repositories (entity-definition code and name) could not be included because their values are not present in the input; only database-derived projection columns were selected.",
    "The single-row semantics of FirstOrDefaultAsync and SingleOrDefaultAsync were represented with TOP (1).",
    "The input SQL Server schema placeholder was written as {{schema}} in every entity table annotation and every native SQL table reference."
  ]
}
```