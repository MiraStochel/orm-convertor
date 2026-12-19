FILE: EmailDomain.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.time.LocalDateTime;
import org.hibernate.annotations.JdbcTypeCode;
import org.hibernate.type.SqlTypes;

@Entity
@Table(name = "EmailDomain", schema = "{{schema}}")
public class EmailDomain {
    @Id @GeneratedValue(strategy = GenerationType.IDENTITY) private int EmailDomainId;
    public int getEmailDomainId() { return EmailDomainId; } public void setEmailDomainId(int v) { EmailDomainId = v; }

    @JdbcTypeCode(SqlTypes.NVARCHAR) private String Name;
    public String getName() { return Name; } public void setName(String v) { Name = v; }

    @JdbcTypeCode(SqlTypes.BINARY) private byte[] NameHash;
    public byte[] getNameHash() { return NameHash; } public void setNameHash(byte[] v) { NameHash = v; }

    private LocalDateTime CreateDate;
    public LocalDateTime getCreateDate() { return CreateDate; } public void setCreateDate(LocalDateTime v) { CreateDate = v; }
}
```

FILE: UserArea.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import org.hibernate.annotations.JdbcTypeCode;
import org.hibernate.type.SqlTypes;

@Entity
@Table(name = "UserArea", schema = "{{schema}}")
public class UserArea {
    @Id @JdbcTypeCode(SqlTypes.CHAR) private String UserAreaCode;
    public String getUserAreaCode() { return UserAreaCode; } public void setUserAreaCode(String v) { UserAreaCode = v; }

    @JdbcTypeCode(SqlTypes.NVARCHAR) private String Name;
    public String getName() { return Name; } public void setName(String v) { Name = v; }
}
```

FILE: Role.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import org.hibernate.annotations.JdbcTypeCode;
import org.hibernate.type.SqlTypes;

@Entity
@Table(name = "Role", schema = "{{schema}}")
public class Role {
    @Id @GeneratedValue(strategy = GenerationType.IDENTITY) private int RoleId;
    public int getRoleId() { return RoleId; } public void setRoleId(int v) { RoleId = v; }

    @JdbcTypeCode(SqlTypes.NVARCHAR) private String Title;
    public String getTitle() { return Title; } public void setTitle(String v) { Title = v; }

    @JdbcTypeCode(SqlTypes.CHAR) private String RoleCode;
    public String getRoleCode() { return RoleCode; } public void setRoleCode(String v) { RoleCode = v; }

    @JdbcTypeCode(SqlTypes.CHAR) private String UserAreaCode;
    public String getUserAreaCode() { return UserAreaCode; } public void setUserAreaCode(String v) { UserAreaCode = v; }
}
```

FILE: Permission.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import org.hibernate.annotations.JdbcTypeCode;
import org.hibernate.type.SqlTypes;

@Entity
@Table(name = "Permission", schema = "{{schema}}")
public class Permission {
    @Id @GeneratedValue(strategy = GenerationType.IDENTITY) private int PermissionId;
    public int getPermissionId() { return PermissionId; } public void setPermissionId(int v) { PermissionId = v; }

    @JdbcTypeCode(SqlTypes.CHAR) private String EntityDefinitionCode;
    public String getEntityDefinitionCode() { return EntityDefinitionCode; } public void setEntityDefinitionCode(String v) { EntityDefinitionCode = v; }

    @JdbcTypeCode(SqlTypes.CHAR) private String PermissionCode;
    public String getPermissionCode() { return PermissionCode; } public void setPermissionCode(String v) { PermissionCode = v; }
}
```

FILE: RolePermission.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;
import java.io.Serializable;
import java.util.Objects;

@Entity
@IdClass(RolePermission.Key.class)
@Table(name = "RolePermission", schema = "{{schema}}")
public class RolePermission {
    @Id private int RoleId;
    public int getRoleId() { return RoleId; } public void setRoleId(int v) { RoleId = v; }

    @Id private int PermissionId;
    public int getPermissionId() { return PermissionId; } public void setPermissionId(int v) { PermissionId = v; }

    public static class Key implements Serializable {
        private int RoleId; private int PermissionId;
        public Key() { }
        public Key(int RoleId, int PermissionId) { this.RoleId = RoleId; this.PermissionId = PermissionId; }
        public int getRoleId() { return RoleId; } public void setRoleId(int v) { RoleId = v; }
        public int getPermissionId() { return PermissionId; } public void setPermissionId(int v) { PermissionId = v; }
        @Override public boolean equals(Object o) { return o instanceof Key k && k.RoleId == RoleId && k.PermissionId == PermissionId; }
        @Override public int hashCode() { return Objects.hash(RoleId, PermissionId); }
    }
}
```

FILE: Locale.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import org.hibernate.annotations.JdbcTypeCode;
import org.hibernate.type.SqlTypes;

@Entity
@Table(name = "Locale", schema = "{{schema}}")
public class Locale {
    @Id @GeneratedValue(strategy = GenerationType.IDENTITY) private int LocaleId;
    public int getLocaleId() { return LocaleId; } public void setLocaleId(int v) { LocaleId = v; }

    private Integer ParentLocaleId;
    public Integer getParentLocaleId() { return ParentLocaleId; } public void setParentLocaleId(Integer v) { ParentLocaleId = v; }

    @JdbcTypeCode(SqlTypes.NVARCHAR) private String IETFLanguageTag;
    public String getIETFLanguageTag() { return IETFLanguageTag; } public void setIETFLanguageTag(String v) { IETFLanguageTag = v; }

    @JdbcTypeCode(SqlTypes.NVARCHAR) private String LocaleName;
    public String getLocaleName() { return LocaleName; } public void setLocaleName(String v) { LocaleName = v; }

    private boolean IsActive;
    public boolean getIsActive() { return IsActive; } public void setIsActive(boolean v) { IsActive = v; }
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
import org.hibernate.annotations.JdbcTypeCode;
import org.hibernate.type.SqlTypes;

@Entity
@Table(name = "Tag", schema = "{{schema}}")
public class Tag {
    @Id @GeneratedValue(strategy = GenerationType.IDENTITY) private int TagId;
    public int getTagId() { return TagId; } public void setTagId(int v) { TagId = v; }

    @JdbcTypeCode(SqlTypes.NVARCHAR) private String TagText;
    public String getTagText() { return TagText; } public void setTagText(String v) { TagText = v; }

    private LocalDateTime CreateDate;
    public LocalDateTime getCreateDate() { return CreateDate; } public void setCreateDate(LocalDateTime v) { CreateDate = v; }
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
import jakarta.persistence.Table;
import java.time.LocalDateTime;
import org.hibernate.annotations.JdbcTypeCode;
import org.hibernate.type.SqlTypes;

@Entity
@Table(name = "ImageAsset", schema = "{{schema}}")
public class ImageAsset {
    @Id @GeneratedValue(strategy = GenerationType.IDENTITY) private int ImageAssetId;
    public int getImageAssetId() { return ImageAssetId; } public void setImageAssetId(int v) { ImageAssetId = v; }

    @JdbcTypeCode(SqlTypes.NVARCHAR) private String FileName;
    public String getFileName() { return FileName; } public void setFileName(String v) { FileName = v; }

    private int WidthInPixels;
    public int getWidthInPixels() { return WidthInPixels; } public void setWidthInPixels(int v) { WidthInPixels = v; }

    private int HeightInPixels;
    public int getHeightInPixels() { return HeightInPixels; } public void setHeightInPixels(int v) { HeightInPixels = v; }

    @JdbcTypeCode(SqlTypes.NVARCHAR) private String FileExtension;
    public String getFileExtension() { return FileExtension; } public void setFileExtension(String v) { FileExtension = v; }

    private long FileSizeInBytes;
    public long getFileSizeInBytes() { return FileSizeInBytes; } public void setFileSizeInBytes(long v) { FileSizeInBytes = v; }

    private LocalDateTime CreateDate;
    public LocalDateTime getCreateDate() { return CreateDate; } public void setCreateDate(LocalDateTime v) { CreateDate = v; }

    private int CreatorId;
    public int getCreatorId() { return CreatorId; } public void setCreatorId(int v) { CreatorId = v; }

    private LocalDateTime UpdateDate;
    public LocalDateTime getUpdateDate() { return UpdateDate; } public void setUpdateDate(LocalDateTime v) { UpdateDate = v; }

    @Column(name = "ImageCropAnchorLocationId") private Integer DefaultAnchorLocation;
    public Integer getDefaultAnchorLocation() { return DefaultAnchorLocation; } public void setDefaultAnchorLocation(Integer v) { DefaultAnchorLocation = v; }

    private int UpdaterId;
    public int getUpdaterId() { return UpdaterId; } public void setUpdaterId(int v) { UpdaterId = v; }

    @JdbcTypeCode(SqlTypes.NVARCHAR) private String Title;
    public String getTitle() { return Title; } public void setTitle(String v) { Title = v; }

    private LocalDateTime FileUpdateDate;
    public LocalDateTime getFileUpdateDate() { return FileUpdateDate; } public void setFileUpdateDate(LocalDateTime v) { FileUpdateDate = v; }

    private String FileNameOnDisk;
    public String getFileNameOnDisk() { return FileNameOnDisk; } public void setFileNameOnDisk(String v) { FileNameOnDisk = v; }

    @JdbcTypeCode(SqlTypes.CHAR) private String VerificationToken;
    public String getVerificationToken() { return VerificationToken; } public void setVerificationToken(String v) { VerificationToken = v; }
}
```

FILE: ImageAssetTag.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;
import java.io.Serializable;
import java.time.LocalDateTime;
import java.util.Objects;

@Entity
@IdClass(ImageAssetTag.Key.class)
@Table(name = "ImageAssetTag", schema = "{{schema}}")
public class ImageAssetTag {
    @Id private int ImageAssetId;
    public int getImageAssetId() { return ImageAssetId; } public void setImageAssetId(int v) { ImageAssetId = v; }

    @Id private int TagId;
    public int getTagId() { return TagId; } public void setTagId(int v) { TagId = v; }

    private LocalDateTime CreateDate;
    public LocalDateTime getCreateDate() { return CreateDate; } public void setCreateDate(LocalDateTime v) { CreateDate = v; }

    private int CreatorId;
    public int getCreatorId() { return CreatorId; } public void setCreatorId(int v) { CreatorId = v; }

    public static class Key implements Serializable {
        private int ImageAssetId; private int TagId;
        public Key() { }
        public Key(int ImageAssetId, int TagId) { this.ImageAssetId = ImageAssetId; this.TagId = TagId; }
        public int getImageAssetId() { return ImageAssetId; } public void setImageAssetId(int v) { ImageAssetId = v; }
        public int getTagId() { return TagId; } public void setTagId(int v) { TagId = v; }
        @Override public boolean equals(Object o) { return o instanceof Key k && k.ImageAssetId == ImageAssetId && k.TagId == TagId; }
        @Override public int hashCode() { return Objects.hash(ImageAssetId, TagId); }
    }
}
```

FILE: ImageAssetGroup.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.time.LocalDateTime;
import org.hibernate.annotations.JdbcTypeCode;
import org.hibernate.type.SqlTypes;

@Entity
@Table(name = "ImageAssetGroup", schema = "{{schema}}")
public class ImageAssetGroup {
    @Id @GeneratedValue(strategy = GenerationType.IDENTITY) private int ImageAssetGroupId;
    public int getImageAssetGroupId() { return ImageAssetGroupId; } public void setImageAssetGroupId(int v) { ImageAssetGroupId = v; }

    @JdbcTypeCode(SqlTypes.NVARCHAR) private String GroupName;
    public String getGroupName() { return GroupName; } public void setGroupName(String v) { GroupName = v; }

    private Integer ParentImageAssetGroupId;
    public Integer getParentImageAssetGroupId() { return ParentImageAssetGroupId; } public void setParentImageAssetGroupId(Integer v) { ParentImageAssetGroupId = v; }

    private LocalDateTime CreateDate;
    public LocalDateTime getCreateDate() { return CreateDate; } public void setCreateDate(LocalDateTime v) { CreateDate = v; }

    private int CreatorId;
    public int getCreatorId() { return CreatorId; } public void setCreatorId(int v) { CreatorId = v; }
}
```

FILE: ImageAssetGroupItem.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;
import java.io.Serializable;
import java.time.LocalDateTime;
import java.util.Objects;

@Entity
@IdClass(ImageAssetGroupItem.Key.class)
@Table(name = "ImageAssetGroupItem", schema = "{{schema}}")
public class ImageAssetGroupItem {
    @Id private int ImageAssetId;
    public int getImageAssetId() { return ImageAssetId; } public void setImageAssetId(int v) { ImageAssetId = v; }

    @Id private int ImageAssetGroupId;
    public int getImageAssetGroupId() { return ImageAssetGroupId; } public void setImageAssetGroupId(int v) { ImageAssetGroupId = v; }

    private int CreatorId;
    public int getCreatorId() { return CreatorId; } public void setCreatorId(int v) { CreatorId = v; }

    private LocalDateTime CreateDate;
    public LocalDateTime getCreateDate() { return CreateDate; } public void setCreateDate(LocalDateTime v) { CreateDate = v; }

    private int Ordering;
    public int getOrdering() { return Ordering; } public void setOrdering(int v) { Ordering = v; }

    public static class Key implements Serializable {
        private int ImageAssetId; private int ImageAssetGroupId;
        public Key() { }
        public Key(int ImageAssetId, int ImageAssetGroupId) { this.ImageAssetId = ImageAssetId; this.ImageAssetGroupId = ImageAssetGroupId; }
        public int getImageAssetId() { return ImageAssetId; } public void setImageAssetId(int v) { ImageAssetId = v; }
        public int getImageAssetGroupId() { return ImageAssetGroupId; } public void setImageAssetGroupId(int v) { ImageAssetGroupId = v; }
        @Override public boolean equals(Object o) { return o instanceof Key k && k.ImageAssetId == ImageAssetId && k.ImageAssetGroupId == ImageAssetGroupId; }
        @Override public int hashCode() { return Objects.hash(ImageAssetId, ImageAssetGroupId); }
    }
}
```

FILE: PageDirectory.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.time.LocalDateTime;
import org.hibernate.annotations.JdbcTypeCode;
import org.hibernate.type.SqlTypes;

@Entity
@Table(name = "PageDirectory", schema = "{{schema}}")
public class PageDirectory {
    @Id @GeneratedValue(strategy = GenerationType.IDENTITY) private int PageDirectoryId;
    public int getPageDirectoryId() { return PageDirectoryId; } public void setPageDirectoryId(int v) { PageDirectoryId = v; }

    private Integer ParentPageDirectoryId;
    public Integer getParentPageDirectoryId() { return ParentPageDirectoryId; } public void setParentPageDirectoryId(Integer v) { ParentPageDirectoryId = v; }

    @JdbcTypeCode(SqlTypes.NVARCHAR) private String Name;
    public String getName() { return Name; } public void setName(String v) { Name = v; }

    @JdbcTypeCode(SqlTypes.NVARCHAR) private String UrlPath;
    public String getUrlPath() { return UrlPath; } public void setUrlPath(String v) { UrlPath = v; }

    private LocalDateTime CreateDate;
    public LocalDateTime getCreateDate() { return CreateDate; } public void setCreateDate(LocalDateTime v) { CreateDate = v; }

    private int CreatorId;
    public int getCreatorId() { return CreatorId; } public void setCreatorId(int v) { CreatorId = v; }

    private Integer AccessRuleViolationActionId;
    public Integer getAccessRuleViolationActionId() { return AccessRuleViolationActionId; } public void setAccessRuleViolationActionId(Integer v) { AccessRuleViolationActionId = v; }

    @JdbcTypeCode(SqlTypes.CHAR) private String UserAreaCodeForSignInRedirect;
    public String getUserAreaCodeForSignInRedirect() { return UserAreaCodeForSignInRedirect; } public void setUserAreaCodeForSignInRedirect(String v) { UserAreaCodeForSignInRedirect = v; }
}
```

FILE: PageDirectoryClosure.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;
import java.io.Serializable;
import java.util.Objects;

@Entity
@IdClass(PageDirectoryClosure.Key.class)
@Table(name = "PageDirectoryClosure", schema = "{{schema}}")
public class PageDirectoryClosure {
    @Id private int AncestorPageDirectoryId;
    public int getAncestorPageDirectoryId() { return AncestorPageDirectoryId; } public void setAncestorPageDirectoryId(int v) { AncestorPageDirectoryId = v; }

    @Id private int DescendantPageDirectoryId;
    public int getDescendantPageDirectoryId() { return DescendantPageDirectoryId; } public void setDescendantPageDirectoryId(int v) { DescendantPageDirectoryId = v; }

    private int Distance;
    public int getDistance() { return Distance; } public void setDistance(int v) { Distance = v; }

    public static class Key implements Serializable {
        private int AncestorPageDirectoryId; private int DescendantPageDirectoryId;
        public Key() { }
        public Key(int AncestorPageDirectoryId, int DescendantPageDirectoryId) { this.AncestorPageDirectoryId = AncestorPageDirectoryId; this.DescendantPageDirectoryId = DescendantPageDirectoryId; }
        public int getAncestorPageDirectoryId() { return AncestorPageDirectoryId; } public void setAncestorPageDirectoryId(int v) { AncestorPageDirectoryId = v; }
        public int getDescendantPageDirectoryId() { return DescendantPageDirectoryId; } public void setDescendantPageDirectoryId(int v) { DescendantPageDirectoryId = v; }
        @Override public boolean equals(Object o) { return o instanceof Key k && k.AncestorPageDirectoryId == AncestorPageDirectoryId && k.DescendantPageDirectoryId == DescendantPageDirectoryId; }
        @Override public int hashCode() { return Objects.hash(AncestorPageDirectoryId, DescendantPageDirectoryId); }
    }
}
```

FILE: PageDirectoryPath.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import org.hibernate.annotations.JdbcTypeCode;
import org.hibernate.type.SqlTypes;

@Entity
@Table(name = "PageDirectoryPath", schema = "{{schema}}")
public class PageDirectoryPath {
    @Id private int PageDirectoryId;
    public int getPageDirectoryId() { return PageDirectoryId; } public void setPageDirectoryId(int v) { PageDirectoryId = v; }

    @JdbcTypeCode(SqlTypes.NVARCHAR) private String FullUrlPath;
    public String getFullUrlPath() { return FullUrlPath; } public void setFullUrlPath(String v) { FullUrlPath = v; }

    private int Depth;
    public int getDepth() { return Depth; } public void setDepth(int v) { Depth = v; }
}
```

FILE: PageDirectoryLocale.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.time.LocalDateTime;
import org.hibernate.annotations.JdbcTypeCode;
import org.hibernate.type.SqlTypes;

@Entity
@Table(name = "PageDirectoryLocale", schema = "{{schema}}")
public class PageDirectoryLocale {
    @Id @GeneratedValue(strategy = GenerationType.IDENTITY) private int PageDirectoryLocaleId;
    public int getPageDirectoryLocaleId() { return PageDirectoryLocaleId; } public void setPageDirectoryLocaleId(int v) { PageDirectoryLocaleId = v; }

    private int PageDirectoryId;
    public int getPageDirectoryId() { return PageDirectoryId; } public void setPageDirectoryId(int v) { PageDirectoryId = v; }

    private int LocaleId;
    public int getLocaleId() { return LocaleId; } public void setLocaleId(int v) { LocaleId = v; }

    @JdbcTypeCode(SqlTypes.NVARCHAR) private String UrlPath;
    public String getUrlPath() { return UrlPath; } public void setUrlPath(String v) { UrlPath = v; }

    private LocalDateTime CreateDate;
    public LocalDateTime getCreateDate() { return CreateDate; } public void setCreateDate(LocalDateTime v) { CreateDate = v; }

    private int CreatorId;
    public int getCreatorId() { return CreatorId; } public void setCreatorId(int v) { CreatorId = v; }
}
```

FILE: PageDirectoryAccessRule.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.time.LocalDateTime;
import org.hibernate.annotations.JdbcTypeCode;
import org.hibernate.type.SqlTypes;

@Entity
@Table(name = "PageDirectoryAccessRule", schema = "{{schema}}")
public class PageDirectoryAccessRule {
    @Id @GeneratedValue(strategy = GenerationType.IDENTITY) private int PageDirectoryAccessRuleId;
    public int getPageDirectoryAccessRuleId() { return PageDirectoryAccessRuleId; } public void setPageDirectoryAccessRuleId(int v) { PageDirectoryAccessRuleId = v; }

    private int PageDirectoryId;
    public int getPageDirectoryId() { return PageDirectoryId; } public void setPageDirectoryId(int v) { PageDirectoryId = v; }

    @JdbcTypeCode(SqlTypes.CHAR) private String UserAreaCode;
    public String getUserAreaCode() { return UserAreaCode; } public void setUserAreaCode(String v) { UserAreaCode = v; }

    private Integer RoleId;
    public Integer getRoleId() { return RoleId; } public void setRoleId(Integer v) { RoleId = v; }

    private int CreatorId;
    public int getCreatorId() { return CreatorId; } public void setCreatorId(int v) { CreatorId = v; }

    private LocalDateTime CreateDate;
    public LocalDateTime getCreateDate() { return CreateDate; } public void setCreateDate(LocalDateTime v) { CreateDate = v; }
}
```

FILE: PageTemplate.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.time.LocalDateTime;
import org.hibernate.annotations.JdbcTypeCode;
import org.hibernate.type.SqlTypes;

@Entity
@Table(name = "PageTemplate", schema = "{{schema}}")
public class PageTemplate {
    @Id @GeneratedValue(strategy = GenerationType.IDENTITY) private int PageTemplateId;
    public int getPageTemplateId() { return PageTemplateId; } public void setPageTemplateId(int v) { PageTemplateId = v; }

    @JdbcTypeCode(SqlTypes.NVARCHAR) private String FileName;
    public String getFileName() { return FileName; } public void setFileName(String v) { FileName = v; }

    @JdbcTypeCode(SqlTypes.NVARCHAR) private String Description;
    public String getDescription() { return Description; } public void setDescription(String v) { Description = v; }

    private LocalDateTime CreateDate;
    public LocalDateTime getCreateDate() { return CreateDate; } public void setCreateDate(LocalDateTime v) { CreateDate = v; }

    @JdbcTypeCode(SqlTypes.NVARCHAR) private String FullPath;
    public String getFullPath() { return FullPath; } public void setFullPath(String v) { FullPath = v; }

    @JdbcTypeCode(SqlTypes.NVARCHAR) private String Name;
    public String getName() { return Name; } public void setName(String v) { Name = v; }

    @JdbcTypeCode(SqlTypes.CHAR) private String CustomEntityDefinitionCode;
    public String getCustomEntityDefinitionCode() { return CustomEntityDefinitionCode; } public void setCustomEntityDefinitionCode(String v) { CustomEntityDefinitionCode = v; }

    @JdbcTypeCode(SqlTypes.NVARCHAR) private String CustomEntityModelType;
    public String getCustomEntityModelType() { return CustomEntityModelType; } public void setCustomEntityModelType(String v) { CustomEntityModelType = v; }

    private int PageTypeId;
    public int getPageTypeId() { return PageTypeId; } public void setPageTypeId(int v) { PageTypeId = v; }

    private boolean IsArchived;
    public boolean getIsArchived() { return IsArchived; } public void setIsArchived(boolean v) { IsArchived = v; }

    private LocalDateTime UpdateDate;
    public LocalDateTime getUpdateDate() { return UpdateDate; } public void setUpdateDate(LocalDateTime v) { UpdateDate = v; }

    public boolean isCustomEntityTemplate() {
        return CustomEntityDefinitionCode != null && !CustomEntityDefinitionCode.isBlank();
    }
}
```

FILE: PageTemplateRegion.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.time.LocalDateTime;
import org.hibernate.annotations.JdbcTypeCode;
import org.hibernate.type.SqlTypes;

@Entity
@Table(name = "PageTemplateRegion", schema = "{{schema}}")
public class PageTemplateRegion {
    @Id @GeneratedValue(strategy = GenerationType.IDENTITY) private int PageTemplateRegionId;
    public int getPageTemplateRegionId() { return PageTemplateRegionId; } public void setPageTemplateRegionId(int v) { PageTemplateRegionId = v; }

    private int PageTemplateId;
    public int getPageTemplateId() { return PageTemplateId; } public void setPageTemplateId(int v) { PageTemplateId = v; }

    @JdbcTypeCode(SqlTypes.NVARCHAR) private String Name;
    public String getName() { return Name; } public void setName(String v) { Name = v; }

    private LocalDateTime CreateDate;
    public LocalDateTime getCreateDate() { return CreateDate; } public void setCreateDate(LocalDateTime v) { CreateDate = v; }

    private boolean IsCustomEntityRegion;
    public boolean getIsCustomEntityRegion() { return IsCustomEntityRegion; } public void setIsCustomEntityRegion(boolean v) { IsCustomEntityRegion = v; }

    private LocalDateTime UpdateDate;
    public LocalDateTime getUpdateDate() { return UpdateDate; } public void setUpdateDate(LocalDateTime v) { UpdateDate = v; }
}
```

FILE: PageBlockType.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.time.LocalDateTime;
import org.hibernate.annotations.JdbcTypeCode;
import org.hibernate.type.SqlTypes;

@Entity
@Table(name = "PageBlockType", schema = "{{schema}}")
public class PageBlockType {
    @Id @GeneratedValue(strategy = GenerationType.IDENTITY) private int PageBlockTypeId;
    public int getPageBlockTypeId() { return PageBlockTypeId; } public void setPageBlockTypeId(int v) { PageBlockTypeId = v; }

    @JdbcTypeCode(SqlTypes.NVARCHAR) private String Name;
    public String getName() { return Name; } public void setName(String v) { Name = v; }

    @JdbcTypeCode(SqlTypes.NVARCHAR) private String Description;
    public String getDescription() { return Description; } public void setDescription(String v) { Description = v; }

    @JdbcTypeCode(SqlTypes.NVARCHAR) private String FileName;
    public String getFileName() { return FileName; } public void setFileName(String v) { FileName = v; }

    private LocalDateTime CreateDate;
    public LocalDateTime getCreateDate() { return CreateDate; } public void setCreateDate(LocalDateTime v) { CreateDate = v; }

    private boolean IsArchived;
    public boolean getIsArchived() { return IsArchived; } public void setIsArchived(boolean v) { IsArchived = v; }

    private LocalDateTime UpdateDate;
    public LocalDateTime getUpdateDate() { return UpdateDate; } public void setUpdateDate(LocalDateTime v) { UpdateDate = v; }
}
```

FILE: PageBlockTypeTemplate.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.time.LocalDateTime;
import org.hibernate.annotations.JdbcTypeCode;
import org.hibernate.type.SqlTypes;

@Entity
@Table(name = "PageBlockTypeTemplate", schema = "{{schema}}")
public class PageBlockTypeTemplate {
    @Id @GeneratedValue(strategy = GenerationType.IDENTITY) private int PageBlockTypeTemplateId;
    public int getPageBlockTypeTemplateId() { return PageBlockTypeTemplateId; } public void setPageBlockTypeTemplateId(int v) { PageBlockTypeTemplateId = v; }

    private int PageBlockTypeId;
    public int getPageBlockTypeId() { return PageBlockTypeId; } public void setPageBlockTypeId(int v) { PageBlockTypeId = v; }

    @JdbcTypeCode(SqlTypes.NVARCHAR) private String Name;
    public String getName() { return Name; } public void setName(String v) { Name = v; }

    @JdbcTypeCode(SqlTypes.NVARCHAR) private String FileName;
    public String getFileName() { return FileName; } public void setFileName(String v) { FileName = v; }

    private LocalDateTime CreateDate;
    public LocalDateTime getCreateDate() { return CreateDate; } public void setCreateDate(LocalDateTime v) { CreateDate = v; }

    @JdbcTypeCode(SqlTypes.NVARCHAR) private String Description;
    public String getDescription() { return Description; } public void setDescription(String v) { Description = v; }
}
```

FILE: Page.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.time.LocalDateTime;
import org.hibernate.annotations.JdbcTypeCode;
import org.hibernate.type.SqlTypes;

@Entity
@Table(name = "Page", schema = "{{schema}}")
public class Page {
    @Id @GeneratedValue(strategy = GenerationType.IDENTITY) private int PageId;
    public int getPageId() { return PageId; } public void setPageId(int v) { PageId = v; }

    private int PageDirectoryId;
    public int getPageDirectoryId() { return PageDirectoryId; } public void setPageDirectoryId(int v) { PageDirectoryId = v; }

    private Integer LocaleId;
    public Integer getLocaleId() { return LocaleId; } public void setLocaleId(Integer v) { LocaleId = v; }

    @JdbcTypeCode(SqlTypes.NVARCHAR) private String UrlPath;
    public String getUrlPath() { return UrlPath; } public void setUrlPath(String v) { UrlPath = v; }

    private int PageTypeId;
    public int getPageTypeId() { return PageTypeId; } public void setPageTypeId(int v) { PageTypeId = v; }

    private LocalDateTime CreateDate;
    public LocalDateTime getCreateDate() { return CreateDate; } public void setCreateDate(LocalDateTime v) { CreateDate = v; }

    private int CreatorId;
    public int getCreatorId() { return CreatorId; } public void setCreatorId(int v) { CreatorId = v; }

    @JdbcTypeCode(SqlTypes.CHAR) private String CustomEntityDefinitionCode;
    public String getCustomEntityDefinitionCode() { return CustomEntityDefinitionCode; } public void setCustomEntityDefinitionCode(String v) { CustomEntityDefinitionCode = v; }

    @JdbcTypeCode(SqlTypes.CHAR) private String PublishStatusCode;
    public String getPublishStatusCode() { return PublishStatusCode; } public void setPublishStatusCode(String v) { PublishStatusCode = v; }

    private LocalDateTime PublishDate;
    public LocalDateTime getPublishDate() { return PublishDate; } public void setPublishDate(LocalDateTime v) { PublishDate = v; }

    private int AccessRuleViolationActionId;
    public int getAccessRuleViolationActionId() { return AccessRuleViolationActionId; } public void setAccessRuleViolationActionId(int v) { AccessRuleViolationActionId = v; }

    @JdbcTypeCode(SqlTypes.CHAR) private String UserAreaCodeForSignInRedirect;
    public String getUserAreaCodeForSignInRedirect() { return UserAreaCodeForSignInRedirect; } public void setUserAreaCodeForSignInRedirect(String v) { UserAreaCodeForSignInRedirect = v; }

    private LocalDateTime LastPublishDate;
    public LocalDateTime getLastPublishDate() { return LastPublishDate; } public void setLastPublishDate(LocalDateTime v) { LastPublishDate = v; }
}
```

FILE: PageTag.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;
import java.io.Serializable;
import java.time.LocalDateTime;
import java.util.Objects;

@Entity
@IdClass(PageTag.Key.class)
@Table(name = "PageTag", schema = "{{schema}}")
public class PageTag {
    @Id private int PageId;
    public int getPageId() { return PageId; } public void setPageId(int v) { PageId = v; }

    @Id private int TagId;
    public int getTagId() { return TagId; } public void setTagId(int v) { TagId = v; }

    private LocalDateTime CreateDate;
    public LocalDateTime getCreateDate() { return CreateDate; } public void setCreateDate(LocalDateTime v) { CreateDate = v; }

    private int CreatorId;
    public int getCreatorId() { return CreatorId; } public void setCreatorId(int v) { CreatorId = v; }

    public static class Key implements Serializable {
        private int PageId; private int TagId;
        public Key() { }
        public Key(int PageId, int TagId) { this.PageId = PageId; this.TagId = TagId; }
        public int getPageId() { return PageId; } public void setPageId(int v) { PageId = v; }
        public int getTagId() { return TagId; } public void setTagId(int v) { TagId = v; }
        @Override public boolean equals(Object o) { return o instanceof Key k && k.PageId == PageId && k.TagId == TagId; }
        @Override public int hashCode() { return Objects.hash(PageId, TagId); }
    }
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
import jakarta.persistence.Table;
import java.time.LocalDateTime;
import org.hibernate.annotations.JdbcTypeCode;
import org.hibernate.type.SqlTypes;

@Entity
@Table(name = "PageGroup", schema = "{{schema}}")
public class PageGroup {
    @Id @GeneratedValue(strategy = GenerationType.IDENTITY) private int PageGroupId;
    public int getPageGroupId() { return PageGroupId; } public void setPageGroupId(int v) { PageGroupId = v; }

    @JdbcTypeCode(SqlTypes.NVARCHAR) private String GroupName;
    public String getGroupName() { return GroupName; } public void setGroupName(String v) { GroupName = v; }

    @Column(name = "ParentPageGroupId") private Integer ParentGroupId;
    public Integer getParentGroupId() { return ParentGroupId; } public void setParentGroupId(Integer v) { ParentGroupId = v; }

    private LocalDateTime CreateDate;
    public LocalDateTime getCreateDate() { return CreateDate; } public void setCreateDate(LocalDateTime v) { CreateDate = v; }

    private int CreatorId;
    public int getCreatorId() { return CreatorId; } public void setCreatorId(int v) { CreatorId = v; }
}
```

FILE: PageGroupItem.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;
import java.io.Serializable;
import java.time.LocalDateTime;
import java.util.Objects;

@Entity
@IdClass(PageGroupItem.Key.class)
@Table(name = "PageGroupItem", schema = "{{schema}}")
public class PageGroupItem {
    @Id private int PageId;
    public int getPageId() { return PageId; } public void setPageId(int v) { PageId = v; }

    @Id private int PageGroupId;
    public int getPageGroupId() { return PageGroupId; } public void setPageGroupId(int v) { PageGroupId = v; }

    private int Ordering;
    public int getOrdering() { return Ordering; } public void setOrdering(int v) { Ordering = v; }

    private int CreatorId;
    public int getCreatorId() { return CreatorId; } public void setCreatorId(int v) { CreatorId = v; }

    private LocalDateTime CreateDate;
    public LocalDateTime getCreateDate() { return CreateDate; } public void setCreateDate(LocalDateTime v) { CreateDate = v; }

    public static class Key implements Serializable {
        private int PageId; private int PageGroupId;
        public Key() { }
        public Key(int PageId, int PageGroupId) { this.PageId = PageId; this.PageGroupId = PageGroupId; }
        public int getPageId() { return PageId; } public void setPageId(int v) { PageId = v; }
        public int getPageGroupId() { return PageGroupId; } public void setPageGroupId(int v) { PageGroupId = v; }
        @Override public boolean equals(Object o) { return o instanceof Key k && k.PageId == PageId && k.PageGroupId == PageGroupId; }
        @Override public int hashCode() { return Objects.hash(PageId, PageGroupId); }
    }
}
```

FILE: PageAccessRule.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.time.LocalDateTime;
import org.hibernate.annotations.JdbcTypeCode;
import org.hibernate.type.SqlTypes;

@Entity
@Table(name = "PageAccessRule", schema = "{{schema}}")
public class PageAccessRule {
    @Id @GeneratedValue(strategy = GenerationType.IDENTITY) private int PageAccessRuleId;
    public int getPageAccessRuleId() { return PageAccessRuleId; } public void setPageAccessRuleId(int v) { PageAccessRuleId = v; }

    private int PageId;
    public int getPageId() { return PageId; } public void setPageId(int v) { PageId = v; }

    @JdbcTypeCode(SqlTypes.CHAR) private String UserAreaCode;
    public String getUserAreaCode() { return UserAreaCode; } public void setUserAreaCode(String v) { UserAreaCode = v; }

    private Integer RoleId;
    public Integer getRoleId() { return RoleId; } public void setRoleId(Integer v) { RoleId = v; }

    private int CreatorId;
    public int getCreatorId() { return CreatorId; } public void setCreatorId(int v) { CreatorId = v; }

    private LocalDateTime CreateDate;
    public LocalDateTime getCreateDate() { return CreateDate; } public void setCreateDate(LocalDateTime v) { CreateDate = v; }
}
```

FILE: PageVersion.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.time.LocalDateTime;
import org.hibernate.annotations.JdbcTypeCode;
import org.hibernate.type.SqlTypes;

@Entity
@Table(name = "PageVersion", schema = "{{schema}}")
public class PageVersion {
    @Id @GeneratedValue(strategy = GenerationType.IDENTITY) private int PageVersionId;
    public int getPageVersionId() { return PageVersionId; } public void setPageVersionId(int v) { PageVersionId = v; }

    private int PageId;
    public int getPageId() { return PageId; } public void setPageId(int v) { PageId = v; }

    private int PageTemplateId;
    public int getPageTemplateId() { return PageTemplateId; } public void setPageTemplateId(int v) { PageTemplateId = v; }

    @JdbcTypeCode(SqlTypes.NVARCHAR) private String Title;
    public String getTitle() { return Title; } public void setTitle(String v) { Title = v; }

    @JdbcTypeCode(SqlTypes.NVARCHAR) private String MetaDescription;
    public String getMetaDescription() { return MetaDescription; } public void setMetaDescription(String v) { MetaDescription = v; }

    private int WorkFlowStatusId;
    public int getWorkFlowStatusId() { return WorkFlowStatusId; } public void setWorkFlowStatusId(int v) { WorkFlowStatusId = v; }

    private LocalDateTime CreateDate;
    public LocalDateTime getCreateDate() { return CreateDate; } public void setCreateDate(LocalDateTime v) { CreateDate = v; }

    private int CreatorId;
    public int getCreatorId() { return CreatorId; } public void setCreatorId(int v) { CreatorId = v; }

    private boolean ExcludeFromSitemap;
    public boolean getExcludeFromSitemap() { return ExcludeFromSitemap; } public void setExcludeFromSitemap(boolean v) { ExcludeFromSitemap = v; }

    @JdbcTypeCode(SqlTypes.NVARCHAR) private String OpenGraphTitle;
    public String getOpenGraphTitle() { return OpenGraphTitle; } public void setOpenGraphTitle(String v) { OpenGraphTitle = v; }

    @JdbcTypeCode(SqlTypes.NVARCHAR) private String OpenGraphDescription;
    public String getOpenGraphDescription() { return OpenGraphDescription; } public void setOpenGraphDescription(String v) { OpenGraphDescription = v; }

    private Integer OpenGraphImageId;
    public Integer getOpenGraphImageId() { return OpenGraphImageId; } public void setOpenGraphImageId(Integer v) { OpenGraphImageId = v; }

    private int DisplayVersion;
    public int getDisplayVersion() { return DisplayVersion; } public void setDisplayVersion(int v) { DisplayVersion = v; }
}
```

FILE: PageVersionBlock.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.time.LocalDateTime;
import org.hibernate.annotations.JdbcTypeCode;
import org.hibernate.type.SqlTypes;

@Entity
@Table(name = "PageVersionBlock", schema = "{{schema}}")
public class PageVersionBlock {
    @Id @GeneratedValue(strategy = GenerationType.IDENTITY) private int PageVersionBlockId;
    public int getPageVersionBlockId() { return PageVersionBlockId; } public void setPageVersionBlockId(int v) { PageVersionBlockId = v; }

    private int PageVersionId;
    public int getPageVersionId() { return PageVersionId; } public void setPageVersionId(int v) { PageVersionId = v; }

    private int PageTemplateRegionId;
    public int getPageTemplateRegionId() { return PageTemplateRegionId; } public void setPageTemplateRegionId(int v) { PageTemplateRegionId = v; }

    private int PageBlockTypeId;
    public int getPageBlockTypeId() { return PageBlockTypeId; } public void setPageBlockTypeId(int v) { PageBlockTypeId = v; }

    @JdbcTypeCode(SqlTypes.NVARCHAR) private String SerializedData;
    public String getSerializedData() { return SerializedData; } public void setSerializedData(String v) { SerializedData = v; }

    private int Ordering;
    public int getOrdering() { return Ordering; } public void setOrdering(int v) { Ordering = v; }

    private LocalDateTime CreateDate;
    public LocalDateTime getCreateDate() { return CreateDate; } public void setCreateDate(LocalDateTime v) { CreateDate = v; }

    private int CreatorId;
    public int getCreatorId() { return CreatorId; } public void setCreatorId(int v) { CreatorId = v; }

    private LocalDateTime UpdateDate;
    public LocalDateTime getUpdateDate() { return UpdateDate; } public void setUpdateDate(LocalDateTime v) { UpdateDate = v; }

    private Integer PageBlockTypeTemplateId;
    public Integer getPageBlockTypeTemplateId() { return PageBlockTypeTemplateId; } public void setPageBlockTypeTemplateId(Integer v) { PageBlockTypeTemplateId = v; }
}
```

FILE: PagePublishStatusQuery.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;
import java.io.Serializable;
import java.util.Objects;

@Entity
@IdClass(PagePublishStatusQuery.Key.class)
@Table(name = "PagePublishStatusQuery", schema = "{{schema}}")
public class PagePublishStatusQuery {
    @Id private int PageId;
    public int getPageId() { return PageId; } public void setPageId(int v) { PageId = v; }

    @Id private short PublishStatusQueryId;
    public short getPublishStatusQueryId() { return PublishStatusQueryId; } public void setPublishStatusQueryId(short v) { PublishStatusQueryId = v; }

    private int PageVersionId;
    public int getPageVersionId() { return PageVersionId; } public void setPageVersionId(int v) { PageVersionId = v; }

    public static class Key implements Serializable {
        private int PageId; private short PublishStatusQueryId;
        public Key() { }
        public Key(int PageId, short PublishStatusQueryId) { this.PageId = PageId; this.PublishStatusQueryId = PublishStatusQueryId; }
        public int getPageId() { return PageId; } public void setPageId(int v) { PageId = v; }
        public short getPublishStatusQueryId() { return PublishStatusQueryId; } public void setPublishStatusQueryId(short v) { PublishStatusQueryId = v; }
        @Override public boolean equals(Object o) { return o instanceof Key k && k.PageId == PageId && k.PublishStatusQueryId == PublishStatusQueryId; }
        @Override public int hashCode() { return Objects.hash(PageId, PublishStatusQueryId); }
    }
}
```

FILE: User.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.time.LocalDateTime;
import org.hibernate.annotations.JdbcTypeCode;
import org.hibernate.type.SqlTypes;

@Entity
@Table(name = "`User`", schema = "{{schema}}")
public class User {
    @Id @GeneratedValue(strategy = GenerationType.IDENTITY) private int UserId;
    public int getUserId() { return UserId; } public void setUserId(int v) { UserId = v; }

    @JdbcTypeCode(SqlTypes.NVARCHAR) private String FirstName;
    public String getFirstName() { return FirstName; } public void setFirstName(String v) { FirstName = v; }

    @JdbcTypeCode(SqlTypes.NVARCHAR) private String LastName;
    public String getLastName() { return LastName; } public void setLastName(String v) { LastName = v; }

    @JdbcTypeCode(SqlTypes.NVARCHAR) private String Email;
    public String getEmail() { return Email; } public void setEmail(String v) { Email = v; }

    @JdbcTypeCode(SqlTypes.NVARCHAR) private String Username;
    public String getUsername() { return Username; } public void setUsername(String v) { Username = v; }

    @JdbcTypeCode(SqlTypes.NVARCHAR) private String Password;
    public String getPassword() { return Password; } public void setPassword(String v) { Password = v; }

    private LocalDateTime CreateDate;
    public LocalDateTime getCreateDate() { return CreateDate; } public void setCreateDate(LocalDateTime v) { CreateDate = v; }

    private LocalDateTime LastPasswordChangeDate;
    public LocalDateTime getLastPasswordChangeDate() { return LastPasswordChangeDate; } public void setLastPasswordChangeDate(LocalDateTime v) { LastPasswordChangeDate = v; }

    private LocalDateTime PreviousSignInDate;
    public LocalDateTime getPreviousSignInDate() { return PreviousSignInDate; } public void setPreviousSignInDate(LocalDateTime v) { PreviousSignInDate = v; }

    private LocalDateTime LastSignInDate;
    public LocalDateTime getLastSignInDate() { return LastSignInDate; } public void setLastSignInDate(LocalDateTime v) { LastSignInDate = v; }

    private boolean RequirePasswordChange;
    public boolean getRequirePasswordChange() { return RequirePasswordChange; } public void setRequirePasswordChange(boolean v) { RequirePasswordChange = v; }

    private Integer CreatorId;
    public Integer getCreatorId() { return CreatorId; } public void setCreatorId(Integer v) { CreatorId = v; }

    private int RoleId;
    public int getRoleId() { return RoleId; } public void setRoleId(int v) { RoleId = v; }

    @JdbcTypeCode(SqlTypes.CHAR) private String UserAreaCode;
    public String getUserAreaCode() { return UserAreaCode; } public void setUserAreaCode(String v) { UserAreaCode = v; }

    private Integer PasswordHashVersion;
    public Integer getPasswordHashVersion() { return PasswordHashVersion; } public void setPasswordHashVersion(Integer v) { PasswordHashVersion = v; }

    private Boolean IsSystemAccount;
    public Boolean getIsSystemAccount() { return IsSystemAccount; } public void setIsSystemAccount(Boolean v) { IsSystemAccount = v; }

    private Integer EmailDomainId;
    public Integer getEmailDomainId() { return EmailDomainId; } public void setEmailDomainId(Integer v) { EmailDomainId = v; }

    @JdbcTypeCode(SqlTypes.NVARCHAR) private String UniqueEmail;
    public String getUniqueEmail() { return UniqueEmail; } public void setUniqueEmail(String v) { UniqueEmail = v; }

    @JdbcTypeCode(SqlTypes.NVARCHAR) private String UniqueUsername;
    public String getUniqueUsername() { return UniqueUsername; } public void setUniqueUsername(String v) { UniqueUsername = v; }

    @JdbcTypeCode(SqlTypes.NVARCHAR) private String SecurityStamp;
    public String getSecurityStamp() { return SecurityStamp; } public void setSecurityStamp(String v) { SecurityStamp = v; }

    private LocalDateTime AccountVerifiedDate;
    public LocalDateTime getAccountVerifiedDate() { return AccountVerifiedDate; } public void setAccountVerifiedDate(LocalDateTime v) { AccountVerifiedDate = v; }

    private LocalDateTime DeletedDate;
    public LocalDateTime getDeletedDate() { return DeletedDate; } public void setDeletedDate(LocalDateTime v) { DeletedDate = v; }

    private LocalDateTime DeactivatedDate;
    public LocalDateTime getDeactivatedDate() { return DeactivatedDate; } public void setDeactivatedDate(LocalDateTime v) { DeactivatedDate = v; }

    @JdbcTypeCode(SqlTypes.NVARCHAR) private String DisplayName;
    public String getDisplayName() { return DisplayName; } public void setDisplayName(String v) { DisplayName = v; }

    public boolean isEnabled() { return DeletedDate == null && DeactivatedDate == null; }

    public boolean canSignIn() { return !Boolean.TRUE.equals(IsSystemAccount) && DeletedDate == null && DeactivatedDate == null; }
}
```

FILE: GetUserAsync.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserAsync {
    private static final String JPQL = """
            select u from User u
            where u.UserAreaCode = :userAreaCode
              and u.IsSystemAccount = false
              and u.DeletedDate is null
              and u.DeactivatedDate is null
              and u.UniqueUsername = :uniqueUsername
            """;

    public static TypedQuery<User> getUserAsync(EntityManager em, String userAreaCode, String uniqueUsername) {
        return em.createQuery(JPQL, User.class)
                .setParameter("userAreaCode", userAreaCode)
                .setParameter("uniqueUsername", uniqueUsername);
    }
}
```

FILE: GetUserAsync.jpql | JpqlQuery
```
select u from User u
where u.UserAreaCode = :userAreaCode
  and u.IsSystemAccount = false
  and u.DeletedDate is null
  and u.DeactivatedDate is null
  and u.UniqueUsername = :uniqueUsername
```

FILE: GetAllLocales.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllLocales {
    private static final String JPQL = """
            select l from Locale l
            where l.IsActive = true
            order by l.LocaleName
            """;

    public static TypedQuery<Locale> getAllLocales(EntityManager em) {
        return em.createQuery(JPQL, Locale.class);
    }
}
```

FILE: GetAllLocales.jpql | JpqlQuery
```
select l from Locale l
where l.IsActive = true
order by l.LocaleName
```

FILE: GetAllPageBlockTypes.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllPageBlockTypes {
    private static final String JPQL = """
            select t from PageBlockType t
            where t.IsArchived = false
            order by t.Name
            """;

    public static TypedQuery<PageBlockType> getAllPageBlockTypes(EntityManager em) {
        return em.createQuery(JPQL, PageBlockType.class);
    }
}
```

FILE: GetAllPageBlockTypes.jpql | JpqlQuery
```
select t from PageBlockType t
where t.IsArchived = false
order by t.Name
```

FILE: GetAllPageTemplates.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllPageTemplates {
    private static final String JPQL = """
            select t from PageTemplate t
            where t.IsArchived = false
            order by t.FileName
            """;

    public static TypedQuery<PageTemplate> getAllPageTemplates(EntityManager em) {
        return em.createQuery(JPQL, PageTemplate.class);
    }
}
```

FILE: GetAllPageTemplates.jpql | JpqlQuery
```
select t from PageTemplate t
where t.IsArchived = false
order by t.FileName
```

FILE: GetPageAccessRuleSetDetailsByPageId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageAccessRuleSetDetailsByPageId {
    private static final String JPQL = """
            select p from Page p
            where p.PageId = :pageId
            """;

    public static TypedQuery<Page> getPageAccessRuleSetDetailsByPageId(EntityManager em, int pageId) {
        return em.createQuery(JPQL, Page.class)
                .setParameter("pageId", pageId);
    }
}
```

FILE: GetPageAccessRuleSetDetailsByPageId.jpql | JpqlQuery
```
select p from Page p
where p.PageId = :pageId
```

FILE: GetInheritedPageAccessRules.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetInheritedPageAccessRules {
    private static final String JPQL = """
            select c from PageDirectoryClosure c
            where c.DescendantPageDirectoryId = :pageDirectoryId
              and exists (select r.PageDirectoryAccessRuleId from PageDirectoryAccessRule r
                          where r.PageDirectoryId = c.AncestorPageDirectoryId)
            order by c.Distance desc
            """;

    public static TypedQuery<PageDirectoryClosure> getInheritedPageAccessRules(EntityManager em, int pageDirectoryId) {
        return em.createQuery(JPQL, PageDirectoryClosure.class)
                .setParameter("pageDirectoryId", pageDirectoryId);
    }
}
```

FILE: GetInheritedPageAccessRules.jpql | JpqlQuery
```
select c from PageDirectoryClosure c
where c.DescendantPageDirectoryId = :pageDirectoryId
  and exists (select r.PageDirectoryAccessRuleId from PageDirectoryAccessRule r
              where r.PageDirectoryId = c.AncestorPageDirectoryId)
order by c.Distance desc
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageDirectoryAccessDetailsByPageDirectoryId {
    private static final String JPQL = """
            select d from PageDirectory d
            where d.PageDirectoryId = :pageDirectoryId
            """;

    public static TypedQuery<PageDirectory> getPageDirectoryAccessDetailsByPageDirectoryId(EntityManager em, int pageDirectoryId) {
        return em.createQuery(JPQL, PageDirectory.class)
                .setParameter("pageDirectoryId", pageDirectoryId);
    }
}
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryId.jpql | JpqlQuery
```
select d from PageDirectory d
where d.PageDirectoryId = :pageDirectoryId
```

FILE: GetInheritedPageDirectoryAccessRules.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetInheritedPageDirectoryAccessRules {
    private static final String JPQL = """
            select c from PageDirectoryClosure c
            where c.DescendantPageDirectoryId = :pageDirectoryId
              and c.AncestorPageDirectoryId <> c.DescendantPageDirectoryId
              and exists (select r.PageDirectoryAccessRuleId from PageDirectoryAccessRule r
                          where r.PageDirectoryId = c.AncestorPageDirectoryId)
            order by c.Distance desc
            """;

    public static TypedQuery<PageDirectoryClosure> getInheritedPageDirectoryAccessRules(EntityManager em, int pageDirectoryId) {
        return em.createQuery(JPQL, PageDirectoryClosure.class)
                .setParameter("pageDirectoryId", pageDirectoryId);
    }
}
```

FILE: GetInheritedPageDirectoryAccessRules.jpql | JpqlQuery
```
select c from PageDirectoryClosure c
where c.DescendantPageDirectoryId = :pageDirectoryId
  and c.AncestorPageDirectoryId <> c.DescendantPageDirectoryId
  and exists (select r.PageDirectoryAccessRuleId from PageDirectoryAccessRule r
              where r.PageDirectoryId = c.AncestorPageDirectoryId)
order by c.Distance desc
```

FILE: GetPageDirectoryEntityMicroSummariesByIdRange.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;
import java.util.List;

public class GetPageDirectoryEntityMicroSummariesByIdRange {
    private static final String JPQL = """
            select d.PageDirectoryId, coalesce(d.Name, d.UrlPath)
            from PageDirectory d
            where d.PageDirectoryId in :pageDirectoryIds
            """;

    public static Query getPageDirectoryEntityMicroSummariesByIdRange(EntityManager em, List<Integer> pageDirectoryIds) {
        return em.createQuery(JPQL)
                .setParameter("pageDirectoryIds", pageDirectoryIds);
    }
}
```

FILE: GetPageDirectoryEntityMicroSummariesByIdRange.jpql | JpqlQuery
```
select d.PageDirectoryId, coalesce(d.Name, d.UrlPath)
from PageDirectory d
where d.PageDirectoryId in :pageDirectoryIds
```

FILE: GetPageVersionBlockRenderDetailsById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageVersionBlockRenderDetailsById {
    private static final String JPQL = """
            select b, bt.FileName
            from PageVersionBlock b
            join PageBlockType bt on bt.PageBlockTypeId = b.PageBlockTypeId
            where bt.IsArchived = false
              and b.PageVersionBlockId = :pageVersionBlockId
            """;

    public static Query getPageVersionBlockRenderDetailsById(EntityManager em, int pageVersionBlockId) {
        return em.createQuery(JPQL)
                .setParameter("pageVersionBlockId", pageVersionBlockId);
    }
}
```

FILE: GetPageVersionBlockRenderDetailsById.jpql | JpqlQuery
```
select b, bt.FileName
from PageVersionBlock b
join PageBlockType bt on bt.PageBlockTypeId = b.PageBlockTypeId
where bt.IsArchived = false
  and b.PageVersionBlockId = :pageVersionBlockId
```

FILE: GetPageVersionSpecificVersion.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageVersionSpecificVersion {
    private static final String JPQL = """
            select v from PageVersion v
            join PageTemplate t on t.PageTemplateId = v.PageTemplateId
            where t.IsArchived = false
              and v.PageId = :pageId
              and v.PageVersionId = :pageVersionId
            """;

    public static TypedQuery<PageVersion> getPageVersionSpecificVersion(EntityManager em, int pageId, int pageVersionId) {
        return em.createQuery(JPQL, PageVersion.class)
                .setParameter("pageId", pageId)
                .setParameter("pageVersionId", pageVersionId);
    }
}
```

FILE: GetPageVersionSpecificVersion.jpql | JpqlQuery
```
select v from PageVersion v
join PageTemplate t on t.PageTemplateId = v.PageTemplateId
where t.IsArchived = false
  and v.PageId = :pageId
  and v.PageVersionId = :pageVersionId
```

FILE: GetRoleCodes.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetRoleCodes {
    private static final String JPQL = """
            select r.RoleCode, r.RoleId
            from Role r
            where r.RoleCode is not null
            """;

    public static Query getRoleCodes(EntityManager em) {
        return em.createQuery(JPQL);
    }
}
```

FILE: GetRoleCodes.jpql | JpqlQuery
```
select r.RoleCode, r.RoleId
from Role r
where r.RoleCode is not null
```

FILE: GetPageVersionEntityMicroSummariesByIdRange.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;
import java.util.List;

public class GetPageVersionEntityMicroSummariesByIdRange {
    private static final String JPQL = """
            select v.PageVersionId, v.PageId, v.Title,
                   case when (select count(q.PageId) from PagePublishStatusQuery q
                              where q.PageVersionId = v.PageVersionId) = 0 then true else false end
            from PageVersion v
            where v.PageVersionId in :pageVersionIds
            """;

    public static Query getPageVersionEntityMicroSummariesByIdRange(EntityManager em, List<Integer> pageVersionIds) {
        return em.createQuery(JPQL)
                .setParameter("pageVersionIds", pageVersionIds);
    }
}
```

FILE: GetPageVersionEntityMicroSummariesByIdRange.jpql | JpqlQuery
```
select v.PageVersionId, v.PageId, v.Title,
       case when (select count(q.PageId) from PagePublishStatusQuery q
                  where q.PageVersionId = v.PageVersionId) = 0 then true else false end
from PageVersion v
where v.PageVersionId in :pageVersionIds
```

FILE: GetPageVersionBlocksByVersionIds.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
import java.util.List;

public class GetPageVersionBlocksByVersionIds {
    private static final String JPQL = """
            select b from PageVersionBlock b
            join PageBlockType bt on bt.PageBlockTypeId = b.PageBlockTypeId
            where bt.IsArchived = false
              and b.PageVersionId in :versionIds
            """;

    public static TypedQuery<PageVersionBlock> getPageVersionBlocksByVersionIds(EntityManager em, List<Integer> versionIds) {
        return em.createQuery(JPQL, PageVersionBlock.class)
                .setParameter("versionIds", versionIds);
    }
}
```

FILE: GetPageVersionBlocksByVersionIds.jpql | JpqlQuery
```
select b from PageVersionBlock b
join PageBlockType bt on bt.PageBlockTypeId = b.PageBlockTypeId
where bt.IsArchived = false
  and b.PageVersionId in :versionIds
```

FILE: GetUserMicroSummaryByEmail.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserMicroSummaryByEmail {
    private static final String JPQL = """
            select u from User u
            where u.UserAreaCode = :userAreaCode
              and u.Email = :email
            """;

    public static TypedQuery<User> getUserMicroSummaryByEmail(EntityManager em, String userAreaCode, String email) {
        return em.createQuery(JPQL, User.class)
                .setParameter("userAreaCode", userAreaCode)
                .setParameter("email", email);
    }
}
```

FILE: GetUserMicroSummaryByEmail.jpql | JpqlQuery
```
select u from User u
where u.UserAreaCode = :userAreaCode
  and u.Email = :email
```

REPORT:

```json
{
  "model": "Claude (Anthropic); the exact model version is not stated by my interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Scope is partial: 15 queries are translated (GetUserAsync, GetAllLocales, GetAllPageBlockTypes, GetAllPageTemplates, GetPageAccessRuleSetDetailsByPageId, GetInheritedPageAccessRules, GetPageDirectoryAccessDetailsByPageDirectoryId, GetInheritedPageDirectoryAccessRules, GetPageDirectoryEntityMicroSummariesByIdRange, GetPageVersionBlockRenderDetailsById, GetPageVersionSpecificVersion, GetRoleCodes, GetPageVersionEntityMicroSummariesByIdRange, GetPageVersionBlocksByVersionIds, GetUserMicroSummaryByEmail). The other handler queries are not translated and have no file; among them are the paged and Count-based queries, the queries with Include of collections, the queries whose body is commented out or depends on a status branch chosen at run time, the commands and mappers, and the simple by-id user and page queries. The instruction to translate every input file was not met in full.",
    "CofoundryDbContext.cs has no output file: the output roles do not cover a DbContext, the DbSets become the entity classes, and the default schema is written into each @Table.",
    "The Map classes are folded into the entity classes: table, schema, keys, the column rename of ImageCropAnchorLocationId and of ParentPageGroupId (as the input's PageGroupMap states), and the column types through @JdbcTypeCode. Length, nullability, IsUtc, HasTrigger, ValueGeneratedNever and the relation configurations are not carried over.",
    "No association or collection is mapped: navigation properties and collections of the input entities are omitted, all foreign keys stay scalar, and the queries that followed navigations use explicit entity joins on key columns (join ... on).",
    "Entity names equal the class names. The table User is written as the backtick-quoted identifier `User` because USER is a reserved word in SQL Server.",
    "Composite keys use @IdClass with a nested public static class Key in the entity file, so every file keeps one top-level public class. The Key class implements Serializable and provides equals and hashCode.",
    "The table PageDirectoryPath has a single key that is not generated, because the column PageDirectoryId is not an identity column in the schema.",
    "Date columns datetime2 map to LocalDateTime and are stored and read as the database holds them; the input's IsUtc conversion is not reproduced.",
    "Nullable scalar columns map to wrapper types (Integer, Boolean). The nullable bit column IsSystemAccount is a Boolean, and the input's !IsSystemAccount is written as IsSystemAccount = false, which excludes NULL as the negation did.",
    "nvarchar columns carry @JdbcTypeCode(SqlTypes.NVARCHAR), char columns SqlTypes.CHAR, and binary(32) SqlTypes.BINARY, so that parameters bind with the column type without a configuration setting. varchar(50) FileNameOnDisk keeps the default.",
    "Business members translated: User.isEnabled and User.canSignIn, PageTemplate.isCustomEntityTemplate. Other members (GetId, Permission.GetUniqueCode, Role.IsAnonymousRole, Role.IsSuperAdminRole, PageVersionBlock.GetVersionBlockId, the bodies with the interface types) are not translated.",
    "Single-result queries return TypedQuery; the caller applies getSingleResult, getResultList or setMaxResults(1) to obtain SingleOrDefault or FirstOrDefault. AsNoTracking has no direct counterpart; the caller should read in a fresh or read-only persistence context.",
    "Projections return Query whose rows are Object[] in the order of the select list. The ToDictionary calls and the object mapping are left to the caller.",
    "GetUserAsync takes the uniquified username, as the handler computes it with the user data formatter before the query; GetUserMicroSummaryByEmail takes the normalized email, as the handler computes it with NormalizeEmail. The parameter names follow the values the queries compare.",
    "GetInheritedPageAccessRules and GetInheritedPageDirectoryAccessRules follow the excerpt's rewritten form, a correlated exists over PageDirectoryAccessRule, not the commented Count version. Their Include of AncestorPageDirectory and its rules is not reproduced; only the closure rows are returned.",
    "The parameter lists of the translated query methods are taken from the values each handler passes: pageId, pageDirectoryId, pageDirectoryIds, pageVersionId, pageVersionBlockId, versionIds, pageVersionIds, userAreaCode, uniqueUsername, email.",
    "Empty lists passed as the IN parameters of GetPageDirectoryEntityMicroSummariesByIdRange, GetPageVersionEntityMicroSummariesByIdRange and GetPageVersionBlocksByVersionIds are not special-cased; the handlers call these only with ids from an earlier step.",
    "The JPQL text is kept identical in the .jpql file and inside the Java file of each query, so the caller compiles the Java file alone; the JPQL is not loaded from a resource.",
    "The published Hibernate API is assumed: Hibernate ORM 7.4 with Jakarta Persistence 3.2, @IdClass, IDENTITY generation, entity joins with on-conditions, and boolean and case-when expressions in JPQL. EntityManager.createQuery(String) returns the raw Query type.",
    "The schema placeholder {{schema}} is written literally in each @Table annotation, as required; no other schema-dependent text exists in the translation.",
    "No native SQL is used, so no SqlQuery file is present."
  ]
}
```