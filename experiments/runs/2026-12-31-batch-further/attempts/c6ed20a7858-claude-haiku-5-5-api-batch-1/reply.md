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
    @Column(name = "ImageAssetId")
    private Integer ImageAssetId;

    @Column(name = "FileName", nullable = false)
    private String FileName;

    @Column(name = "FileNameOnDisk", nullable = false)
    private String FileNameOnDisk;

    @Column(name = "FileExtension", nullable = false)
    private String FileExtension;

    @Column(name = "VerificationToken", nullable = false)
    private String VerificationToken;

    @Column(name = "WidthInPixels", nullable = false)
    private Integer WidthInPixels;

    @Column(name = "HeightInPixels", nullable = false)
    private Integer HeightInPixels;

    @Column(name = "ImageCropAnchorLocationId")
    private Integer DefaultAnchorLocation;

    @Column(name = "Title", nullable = false)
    private String Title;

    @Column(name = "FileSizeInBytes", nullable = false)
    private Long FileSizeInBytes;

    @Column(name = "FileUpdateDate", nullable = false)
    private LocalDateTime FileUpdateDate;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId", nullable = false)
    private Integer CreatorId;

    @Column(name = "UpdateDate", nullable = false)
    private LocalDateTime UpdateDate;

    @Column(name = "UpdaterId", nullable = false)
    private Integer UpdaterId;

    public Integer getImageAssetId() { return ImageAssetId; }
    public void setImageAssetId(Integer value) { ImageAssetId = value; }

    public String getFileName() { return FileName; }
    public void setFileName(String value) { FileName = value; }

    public String getFileNameOnDisk() { return FileNameOnDisk; }
    public void setFileNameOnDisk(String value) { FileNameOnDisk = value; }

    public String getFileExtension() { return FileExtension; }
    public void setFileExtension(String value) { FileExtension = value; }

    public String getVerificationToken() { return VerificationToken; }
    public void setVerificationToken(String value) { VerificationToken = value; }

    public Integer getWidthInPixels() { return WidthInPixels; }
    public void setWidthInPixels(Integer value) { WidthInPixels = value; }

    public Integer getHeightInPixels() { return HeightInPixels; }
    public void setHeightInPixels(Integer value) { HeightInPixels = value; }

    public Integer getDefaultAnchorLocation() { return DefaultAnchorLocation; }
    public void setDefaultAnchorLocation(Integer value) { DefaultAnchorLocation = value; }

    public String getTitle() { return Title; }
    public void setTitle(String value) { Title = value; }

    public Long getFileSizeInBytes() { return FileSizeInBytes; }
    public void setFileSizeInBytes(Long value) { FileSizeInBytes = value; }

    public LocalDateTime getFileUpdateDate() { return FileUpdateDate; }
    public void setFileUpdateDate(LocalDateTime value) { FileUpdateDate = value; }

    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { CreateDate = value; }

    public Integer getCreatorId() { return CreatorId; }
    public void setCreatorId(Integer value) { CreatorId = value; }

    public LocalDateTime getUpdateDate() { return UpdateDate; }
    public void setUpdateDate(LocalDateTime value) { UpdateDate = value; }

    public Integer getUpdaterId() { return UpdaterId; }
    public void setUpdaterId(Integer value) { UpdaterId = value; }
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
    private Integer CreatorId;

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
    private Integer CreatorId;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "Ordering", nullable = false)
    private Integer Ordering;

    public Integer getImageAssetId() { return ImageAssetId; }
    public void setImageAssetId(Integer value) { ImageAssetId = value; }

    public Integer getImageAssetGroupId() { return ImageAssetGroupId; }
    public void setImageAssetGroupId(Integer value) { ImageAssetGroupId = value; }

    public Integer getCreatorId() { return CreatorId; }
    public void setCreatorId(Integer value) { CreatorId = value; }

    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { CreateDate = value; }

    public Integer getOrdering() { return Ordering; }
    public void setOrdering(Integer value) { Ordering = value; }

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
    private Integer CreatorId;

    public Integer getImageAssetId() { return ImageAssetId; }
    public void setImageAssetId(Integer value) { ImageAssetId = value; }

    public Integer getTagId() { return TagId; }
    public void setTagId(Integer value) { TagId = value; }

    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { CreateDate = value; }

    public Integer getCreatorId() { return CreatorId; }
    public void setCreatorId(Integer value) { CreatorId = value; }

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
    @Column(name = "PageId")
    private Integer PageId;

    @Column(name = "PageDirectoryId", nullable = false)
    private Integer PageDirectoryId;

    @Column(name = "LocaleId")
    private Integer LocaleId;

    @Column(name = "UrlPath", nullable = false)
    private String UrlPath;

    @Column(name = "PageTypeId", nullable = false)
    private Integer PageTypeId;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId", nullable = false)
    private Integer CreatorId;

    @Column(name = "CustomEntityDefinitionCode")
    private String CustomEntityDefinitionCode;

    @Column(name = "PublishStatusCode", nullable = false)
    private String PublishStatusCode;

    @Column(name = "PublishDate")
    private LocalDateTime PublishDate;

    @Column(name = "AccessRuleViolationActionId", nullable = false)
    private Integer AccessRuleViolationActionId;

    @Column(name = "UserAreaCodeForSignInRedirect")
    private String UserAreaCodeForSignInRedirect;

    @Column(name = "LastPublishDate")
    private LocalDateTime LastPublishDate;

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
    @Column(name = "PageAccessRuleId")
    private Integer PageAccessRuleId;

    @Column(name = "PageId", nullable = false)
    private Integer PageId;

    @Column(name = "UserAreaCode", nullable = false)
    private String UserAreaCode;

    @Column(name = "RoleId")
    private Integer RoleId;

    @Column(name = "CreatorId", nullable = false)
    private Integer CreatorId;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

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
    @Column(name = "PageBlockTypeTemplateId")
    private Integer PageBlockTypeTemplateId;

    @Column(name = "PageBlockTypeId", nullable = false)
    private Integer PageBlockTypeId;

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
    @Column(name = "PageDirectoryId")
    private Integer PageDirectoryId;

    @Column(name = "ParentPageDirectoryId")
    private Integer ParentPageDirectoryId;

    @Column(name = "Name")
    private String Name;

    @Column(name = "UrlPath", nullable = false)
    private String UrlPath;

    @Column(name = "AccessRuleViolationActionId", nullable = false)
    private Integer AccessRuleViolationActionId;

    @Column(name = "UserAreaCodeForSignInRedirect")
    private String UserAreaCodeForSignInRedirect;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId", nullable = false)
    private Integer CreatorId;

    public Integer getPageDirectoryId() { return PageDirectoryId; }
    public void setPageDirectoryId(Integer value) { PageDirectoryId = value; }

    public Integer getParentPageDirectoryId() { return ParentPageDirectoryId; }
    public void setParentPageDirectoryId(Integer value) { ParentPageDirectoryId = value; }

    public String getName() { return Name; }
    public void setName(String value) { Name = value; }

    public String getUrlPath() { return UrlPath; }
    public void setUrlPath(String value) { UrlPath = value; }

    public Integer getAccessRuleViolationActionId() { return AccessRuleViolationActionId; }
    public void setAccessRuleViolationActionId(Integer value) { AccessRuleViolationActionId = value; }

    public String getUserAreaCodeForSignInRedirect() { return UserAreaCodeForSignInRedirect; }
    public void setUserAreaCodeForSignInRedirect(String value) { UserAreaCodeForSignInRedirect = value; }

    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { CreateDate = value; }

    public Integer getCreatorId() { return CreatorId; }
    public void setCreatorId(Integer value) { CreatorId = value; }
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
    @Column(name = "PageDirectoryAccessRuleId")
    private Integer PageDirectoryAccessRuleId;

    @Column(name = "PageDirectoryId", nullable = false)
    private Integer PageDirectoryId;

    @Column(name = "UserAreaCode", nullable = false)
    private String UserAreaCode;

    @Column(name = "RoleId")
    private Integer RoleId;

    @Column(name = "CreatorId", nullable = false)
    private Integer CreatorId;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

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
    @Column(name = "AncestorPageDirectoryId")
    private Integer AncestorPageDirectoryId;

    @Id
    @Column(name = "DescendantPageDirectoryId")
    private Integer DescendantPageDirectoryId;

    @Column(name = "Distance", nullable = false)
    private Integer Distance;

    public Integer getAncestorPageDirectoryId() { return AncestorPageDirectoryId; }
    public void setAncestorPageDirectoryId(Integer value) { AncestorPageDirectoryId = value; }

    public Integer getDescendantPageDirectoryId() { return DescendantPageDirectoryId; }
    public void setDescendantPageDirectoryId(Integer value) { DescendantPageDirectoryId = value; }

    public Integer getDistance() { return Distance; }
    public void setDistance(Integer value) { Distance = value; }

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
    @Column(name = "PageDirectoryLocaleId")
    private Integer PageDirectoryLocaleId;

    @Column(name = "PageDirectoryId", nullable = false)
    private Integer PageDirectoryId;

    @Column(name = "LocaleId", nullable = false)
    private Integer LocaleId;

    @Column(name = "UrlPath", nullable = false)
    private String UrlPath;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId", nullable = false)
    private Integer CreatorId;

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
    @Column(name = "PageDirectoryId")
    private Integer PageDirectoryId;

    @Column(name = "FullUrlPath", nullable = false)
    private String FullUrlPath;

    @Column(name = "Depth", nullable = false)
    private Integer Depth;

    public Integer getPageDirectoryId() { return PageDirectoryId; }
    public void setPageDirectoryId(Integer value) { PageDirectoryId = value; }

    public String getFullUrlPath() { return FullUrlPath; }
    public void setFullUrlPath(String value) { FullUrlPath = value; }

    public Integer getDepth() { return Depth; }
    public void setDepth(Integer value) { Depth = value; }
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
    @Column(name = "PageGroupId")
    private Integer PageGroupId;

    @Column(name = "GroupName", nullable = false)
    private String GroupName;

    @Column(name = "ParentPageGroupId")
    private Integer ParentGroupId;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId", nullable = false)
    private Integer CreatorId;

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
    @Column(name = "PageId")
    private Integer PageId;

    @Id
    @Column(name = "PageGroupId")
    private Integer PageGroupId;

    @Column(name = "Ordering", nullable = false)
    private Integer Ordering;

    @Column(name = "CreatorId", nullable = false)
    private Integer CreatorId;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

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
    @Column(name = "PageId")
    private Integer PageId;

    @Id
    @Column(name = "TagId")
    private Integer TagId;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId", nullable = false)
    private Integer CreatorId;

    public Integer getPageId() { return PageId; }
    public void setPageId(Integer value) { PageId = value; }

    public Integer getTagId() { return TagId; }
    public void setTagId(Integer value) { TagId = value; }

    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { CreateDate = value; }

    public Integer getCreatorId() { return CreatorId; }
    public void setCreatorId(Integer value) { CreatorId = value; }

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
    private Integer PageTypeId;

    @Column(name = "IsArchived", nullable = false)
    private boolean IsArchived;

    @Column(name = "UpdateDate", nullable = false)
    private LocalDateTime UpdateDate;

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

    public boolean isIsArchived() { return IsArchived; }
    public void setIsArchived(boolean value) { IsArchived = value; }

    public LocalDateTime getUpdateDate() { return UpdateDate; }
    public void setUpdateDate(LocalDateTime value) { UpdateDate = value; }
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
    @Column(name = "PageTemplateRegionId")
    private Integer PageTemplateRegionId;

    @Column(name = "PageTemplateId", nullable = false)
    private Integer PageTemplateId;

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

    public Integer getPageTemplateId() { return PageTemplateId; }
    public void setPageTemplateId(Integer value) { PageTemplateId = value; }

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
    @Column(name = "PageVersionId")
    private Integer PageVersionId;

    @Column(name = "PageId", nullable = false)
    private Integer PageId;

    @Column(name = "PageTemplateId", nullable = false)
    private Integer PageTemplateId;

    @Column(name = "Title", nullable = false)
    private String Title;

    @Column(name = "MetaDescription")
    private String MetaDescription;

    @Column(name = "WorkFlowStatusId", nullable = false)
    private Integer WorkFlowStatusId;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId", nullable = false)
    private Integer CreatorId;

    @Column(name = "ExcludeFromSitemap", nullable = false)
    private boolean ExcludeFromSitemap;

    @Column(name = "OpenGraphTitle")
    private String OpenGraphTitle;

    @Column(name = "OpenGraphDescription")
    private String OpenGraphDescription;

    @Column(name = "OpenGraphImageId")
    private Integer OpenGraphImageId;

    @Column(name = "DisplayVersion", nullable = false)
    private Integer DisplayVersion;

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

    public boolean isExcludeFromSitemap() { return ExcludeFromSitemap; }
    public void setExcludeFromSitemap(boolean value) { ExcludeFromSitemap = value; }

    public String getOpenGraphTitle() { return OpenGraphTitle; }
    public void setOpenGraphTitle(String value) { OpenGraphTitle = value; }

    public String getOpenGraphDescription() { return OpenGraphDescription; }
    public void setOpenGraphDescription(String value) { OpenGraphDescription = value; }

    public Integer getOpenGraphImageId() { return OpenGraphImageId; }
    public void setOpenGraphImageId(Integer value) { OpenGraphImageId = value; }

    public Integer getDisplayVersion() { return DisplayVersion; }
    public void setDisplayVersion(Integer value) { DisplayVersion = value; }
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
    @Column(name = "PageId")
    private Integer PageId;

    @Id
    @Column(name = "PublishStatusQueryId")
    private Short PublishStatusQueryId;

    @Column(name = "PageVersionId", nullable = false)
    private Integer PageVersionId;

    public Integer getPageId() { return PageId; }
    public void setPageId(Integer value) { PageId = value; }

    public Short getPublishStatusQueryId() { return PublishStatusQueryId; }
    public void setPublishStatusQueryId(Short value) { PublishStatusQueryId = value; }

    public Integer getPageVersionId() { return PageVersionId; }
    public void setPageVersionId(Integer value) { PageVersionId = value; }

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

FILE: GetSignInUserByUniqueUsernameQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetSignInUserByUniqueUsernameQuery {

    public static TypedQuery<User> getSignInUserByUniqueUsername(EntityManager em, String userAreaCode, String uniqueUsername) {
        return em.createQuery(
                "select u from User u where u.UserAreaCode = :userAreaCode and u.IsSystemAccount = false and u.DeletedDate is null and u.DeactivatedDate is null and u.UniqueUsername = :uniqueUsername",
                User.class)
            .setParameter("userAreaCode", userAreaCode)
            .setParameter("uniqueUsername", uniqueUsername)
            .setMaxResults(1);
    }
}
```

FILE: GetSignInUserByUniqueUsername.jpql | JpqlQuery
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

FILE: GetAllActivePageBlockTypesQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetAllActivePageBlockTypesQuery {

    public static TypedQuery<PageBlockType> getAllActivePageBlockTypes(EntityManager em) {
        return em.createQuery(
                "select p from PageBlockType p where p.IsArchived = false order by p.Name",
                PageBlockType.class);
    }
}
```

FILE: GetAllActivePageBlockTypes.jpql | JpqlQuery
```jpql
select p from PageBlockType p where p.IsArchived = false order by p.Name
```

FILE: GetAllPageDirectoriesQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetAllPageDirectoriesQuery {

    public static TypedQuery<PageDirectory> getAllPageDirectories(EntityManager em) {
        return em.createQuery(
                "select d from PageDirectory d",
                PageDirectory.class);
    }
}
```

FILE: GetAllPageDirectories.jpql | JpqlQuery
```jpql
select d from PageDirectory d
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
                "select g, c, count(i) from PageGroup g join User c on c.UserId = g.CreatorId left join PageGroupItem i on i.PageGroupId = g.PageGroupId group by g, c order by g.GroupName");
    }
}
```

FILE: GetAllPageGroupSummaries.jpql | JpqlQuery
```jpql
select g, c, count(i) from PageGroup g join User c on c.UserId = g.CreatorId left join PageGroupItem i on i.PageGroupId = g.PageGroupId group by g, c order by g.GroupName
```

FILE: GetAllPageTemplatesQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetAllPageTemplatesQuery {

    public static TypedQuery<PageTemplate> getAllPageTemplates(EntityManager em) {
        return em.createQuery(
                "select t from PageTemplate t where t.IsArchived = false order by t.FileName",
                PageTemplate.class);
    }
}
```

FILE: GetAllPageTemplates.jpql | JpqlQuery
```jpql
select t from PageTemplate t where t.IsArchived = false order by t.FileName
```

FILE: GetPageByIdQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetPageByIdQuery {

    public static TypedQuery<Page> getPageById(EntityManager em, Integer pageId) {
        return em.createQuery(
                "select p from Page p where p.PageId = :pageId",
                Page.class)
            .setParameter("pageId", pageId);
    }
}
```

FILE: GetPageById.jpql | JpqlQuery
```jpql
select p from Page p where p.PageId = :pageId
```

FILE: GetPageDirectoryByIdQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetPageDirectoryByIdQuery {

    public static TypedQuery<PageDirectory> getPageDirectoryById(EntityManager em, Integer pageDirectoryId) {
        return em.createQuery(
                "select d from PageDirectory d where d.PageDirectoryId = :pageDirectoryId",
                PageDirectory.class)
            .setParameter("pageDirectoryId", pageDirectoryId);
    }
}
```

FILE: GetPageDirectoryById.jpql | JpqlQuery
```jpql
select d from PageDirectory d where d.PageDirectoryId = :pageDirectoryId
```

FILE: GetInheritedPageDirectoryClosuresQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetInheritedPageDirectoryClosuresQuery {

    public static TypedQuery<PageDirectoryClosure> getInheritedPageDirectoryClosures(EntityManager em, Integer pageDirectoryId) {
        return em.createQuery(
                "select c from PageDirectoryClosure c where c.DescendantPageDirectoryId = :pageDirectoryId and exists (select r from PageDirectoryAccessRule r where r.PageDirectoryId = c.AncestorPageDirectoryId) order by c.Distance desc",
                PageDirectoryClosure.class)
            .setParameter("pageDirectoryId", pageDirectoryId);
    }
}
```

FILE: GetInheritedPageDirectoryClosures.jpql | JpqlQuery
```jpql
select c from PageDirectoryClosure c where c.DescendantPageDirectoryId = :pageDirectoryId and exists (select r from PageDirectoryAccessRule r where r.PageDirectoryId = c.AncestorPageDirectoryId) order by c.Distance desc
```

FILE: GetInheritedPageDirectoryClosuresExcludingSelfQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetInheritedPageDirectoryClosuresExcludingSelfQuery {

    public static TypedQuery<PageDirectoryClosure> getInheritedPageDirectoryClosuresExcludingSelf(EntityManager em, Integer pageDirectoryId) {
        return em.createQuery(
                "select c from PageDirectoryClosure c where c.DescendantPageDirectoryId = :pageDirectoryId and c.AncestorPageDirectoryId <> c.DescendantPageDirectoryId and exists (select r from PageDirectoryAccessRule r where r.PageDirectoryId = c.AncestorPageDirectoryId) order by c.Distance desc",
                PageDirectoryClosure.class)
            .setParameter("pageDirectoryId", pageDirectoryId);
    }
}
```

FILE: GetInheritedPageDirectoryClosuresExcludingSelf.jpql | JpqlQuery
```jpql
select c from PageDirectoryClosure c where c.DescendantPageDirectoryId = :pageDirectoryId and c.AncestorPageDirectoryId <> c.DescendantPageDirectoryId and exists (select r from PageDirectoryAccessRule r where r.PageDirectoryId = c.AncestorPageDirectoryId) order by c.Distance desc
```

FILE: GetPreferredPageVersionQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class GetPreferredPageVersionQuery {

    public static Query getPreferredPageVersion(EntityManager em, Integer pageId) {
        return em.createNativeQuery(
                "SELECT TOP (1) v.* FROM [{{schema}}].[PageVersion] AS v INNER JOIN [{{schema}}].[PageTemplate] AS t ON t.[PageTemplateId] = v.[PageTemplateId] WHERE t.[IsArchived] = 0 AND v.[PageId] = ?1 ORDER BY CASE WHEN v.[WorkFlowStatusId] = 1 THEN 1 ELSE 0 END DESC, CASE WHEN v.[WorkFlowStatusId] = 2 THEN 1 ELSE 0 END DESC, v.[CreateDate] DESC",
                PageVersion.class)
            .setParameter(1, pageId);
    }
}
```

FILE: GetPreferredPageVersion.sql | SqlQuery
```sql
SELECT TOP (1) v.*
FROM [{{schema}}].[PageVersion] AS v
INNER JOIN [{{schema}}].[PageTemplate] AS t ON t.[PageTemplateId] = v.[PageTemplateId]
WHERE t.[IsArchived] = 0 AND v.[PageId] = ?1
ORDER BY CASE WHEN v.[WorkFlowStatusId] = 1 THEN 1 ELSE 0 END DESC,
         CASE WHEN v.[WorkFlowStatusId] = 2 THEN 1 ELSE 0 END DESC,
         v.[CreateDate] DESC
```

FILE: GetActivePageVersionBlocksQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetActivePageVersionBlocksQuery {

    public static TypedQuery<PageVersionBlock> getActivePageVersionBlocks(EntityManager em, Integer pageVersionId) {
        return em.createQuery(
                "select b from PageVersionBlock b join PageBlockType t on t.PageBlockTypeId = b.PageBlockTypeId where t.IsArchived = false and b.PageVersionId = :pageVersionId",
                PageVersionBlock.class)
            .setParameter("pageVersionId", pageVersionId);
    }
}
```

FILE: GetActivePageVersionBlocks.jpql | JpqlQuery
```jpql
select b from PageVersionBlock b join PageBlockType t on t.PageBlockTypeId = b.PageBlockTypeId where t.IsArchived = false and b.PageVersionId = :pageVersionId
```

FILE: GetActivePageVersionBlocksByPageVersionIdsQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.Collection;
import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetActivePageVersionBlocksByPageVersionIdsQuery {

    public static TypedQuery<PageVersionBlock> getActivePageVersionBlocksByPageVersionIds(EntityManager em, Collection<Integer> pageVersionIds) {
        return em.createQuery(
                "select b from PageVersionBlock b join PageBlockType t on t.PageBlockTypeId = b.PageBlockTypeId where t.IsArchived = false and b.PageVersionId in :pageVersionIds",
                PageVersionBlock.class)
            .setParameter("pageVersionIds", pageVersionIds);
    }
}
```

FILE: GetActivePageVersionBlocksByPageVersionIds.jpql | JpqlQuery
```jpql
select b from PageVersionBlock b join PageBlockType t on t.PageBlockTypeId = b.PageBlockTypeId where t.IsArchived = false and b.PageVersionId in :pageVersionIds
```

FILE: GetActivePageTemplateRegionsByPageVersionIdQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetActivePageTemplateRegionsByPageVersionIdQuery {

    public static TypedQuery<PageTemplateRegion> getActivePageTemplateRegionsByPageVersionId(EntityManager em, Integer pageVersionId) {
        return em.createQuery(
                "select r from PageVersion v join PageTemplate t on t.PageTemplateId = v.PageTemplateId join PageTemplateRegion r on r.PageTemplateId = t.PageTemplateId where t.IsArchived = false and v.PageVersionId = :pageVersionId and r.IsCustomEntityRegion = false order by r.UpdateDate",
                PageTemplateRegion.class)
            .setParameter("pageVersionId", pageVersionId);
    }
}
```

FILE: GetActivePageTemplateRegionsByPageVersionId.jpql | JpqlQuery
```jpql
select r from PageVersion v join PageTemplate t on t.PageTemplateId = v.PageTemplateId join PageTemplateRegion r on r.PageTemplateId = t.PageTemplateId where t.IsArchived = false and v.PageVersionId = :pageVersionId and r.IsCustomEntityRegion = false order by r.UpdateDate
```

FILE: GetSpecificPageVersionQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetSpecificPageVersionQuery {

    public static TypedQuery<PageVersion> getSpecificPageVersion(EntityManager em, Integer pageId, Integer pageVersionId) {
        return em.createQuery(
                "select v from PageVersion v join PageTemplate t on t.PageTemplateId = v.PageTemplateId where t.IsArchived = false and v.PageId = :pageId and v.PageVersionId = :pageVersionId",
                PageVersion.class)
            .setParameter("pageId", pageId)
            .setParameter("pageVersionId", pageVersionId);
    }
}
```

FILE: GetSpecificPageVersion.jpql | JpqlQuery
```jpql
select v from PageVersion v join PageTemplate t on t.PageTemplateId = v.PageTemplateId where t.IsArchived = false and v.PageId = :pageId and v.PageVersionId = :pageVersionId
```

FILE: GetPageVersionByPublishStatusQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetPageVersionByPublishStatusQuery {

    public static TypedQuery<PageVersion> getPageVersionByPublishStatus(EntityManager em, Integer pageId, Short publishStatusQueryId) {
        return em.createQuery(
                "select v from PagePublishStatusQuery q join PageVersion v on v.PageVersionId = q.PageVersionId join PageTemplate t on t.PageTemplateId = v.PageTemplateId where t.IsArchived = false and q.PageId = :pageId and q.PublishStatusQueryId = :publishStatusQueryId",
                PageVersion.class)
            .setParameter("pageId", pageId)
            .setParameter("publishStatusQueryId", publishStatusQueryId);
    }
}
```

FILE: GetPageVersionByPublishStatus.jpql | JpqlQuery
```jpql
select v from PagePublishStatusQuery q join PageVersion v on v.PageVersionId = q.PageVersionId join PageTemplate t on t.PageTemplateId = v.PageTemplateId where t.IsArchived = false and q.PageId = :pageId and q.PublishStatusQueryId = :publishStatusQueryId
```

FILE: GetPageVersionsByPublishStatusForPageIdsQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.Collection;
import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetPageVersionsByPublishStatusForPageIdsQuery {

    public static TypedQuery<PageVersion> getPageVersionsByPublishStatusForPageIds(EntityManager em, Short publishStatusQueryId, Collection<Integer> pageIds) {
        return em.createQuery(
                "select v from PagePublishStatusQuery q join PageVersion v on v.PageVersionId = q.PageVersionId join PageTemplate t on t.PageTemplateId = v.PageTemplateId where t.IsArchived = false and q.PublishStatusQueryId = :publishStatusQueryId and q.PageId in :pageIds",
                PageVersion.class)
            .setParameter("publishStatusQueryId", publishStatusQueryId)
            .setParameter("pageIds", pageIds);
    }
}
```

FILE: GetPageVersionsByPublishStatusForPageIds.jpql | JpqlQuery
```jpql
select v from PagePublishStatusQuery q join PageVersion v on v.PageVersionId = q.PageVersionId join PageTemplate t on t.PageTemplateId = v.PageTemplateId where t.IsArchived = false and q.PublishStatusQueryId = :publishStatusQueryId and q.PageId in :pageIds
```

FILE: GetLatestPagesByIdRangeQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.Collection;
import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetLatestPagesByIdRangeQuery {

    public static TypedQuery<Page> getLatestPagesByIdRange(EntityManager em, Short publishStatusQueryId, Collection<Integer> pageIds) {
        return em.createQuery(
                "select p from PagePublishStatusQuery q join Page p on p.PageId = q.PageId join PageVersion v on v.PageVersionId = q.PageVersionId join PageTemplate t on t.PageTemplateId = v.PageTemplateId where q.PublishStatusQueryId = :publishStatusQueryId and t.IsArchived = false and q.PageId in :pageIds",
                Page.class)
            .setParameter("publishStatusQueryId", publishStatusQueryId)
            .setParameter("pageIds", pageIds);
    }
}
```

FILE: GetLatestPagesByIdRange.jpql | JpqlQuery
```jpql
select p from PagePublishStatusQuery q join Page p on p.PageId = q.PageId join PageVersion v on v.PageVersionId = q.PageVersionId join PageTemplate t on t.PageTemplateId = v.PageTemplateId where q.PublishStatusQueryId = :publishStatusQueryId and t.IsArchived = false and q.PageId in :pageIds
```

FILE: GetAllPagesQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetAllPagesQuery {

    public static TypedQuery<Page> getAllPages(EntityManager em) {
        return em.createQuery(
                "select p from Page p",
                Page.class);
    }
}
```

FILE: GetAllPages.jpql | JpqlQuery
```jpql
select p from Page p
```

FILE: GetPageVersionRouteRowsQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class GetPageVersionRouteRowsQuery {

    public static Query getPageVersionRouteRows(EntityManager em) {
        return em.createQuery(
                "select v.PageId, v.PageVersionId, v.Title, v.WorkFlowStatusId, v.CreateDate, v.ExcludeFromSitemap, v.PageTemplateId from PageVersion v join PageTemplate t on t.PageTemplateId = v.PageTemplateId where t.IsArchived = false");
    }
}
```

FILE: GetPageVersionRouteRows.jpql | JpqlQuery
```jpql
select v.PageId, v.PageVersionId, v.Title, v.WorkFlowStatusId, v.CreateDate, v.ExcludeFromSitemap, v.PageTemplateId from PageVersion v join PageTemplate t on t.PageTemplateId = v.PageTemplateId where t.IsArchived = false
```

FILE: GetPageTemplateRouteFlagsQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class GetPageTemplateRouteFlagsQuery {

    public static Query getPageTemplateRouteFlags(EntityManager em) {
        return em.createQuery(
                "select t.PageTemplateId, case when exists (select r from PageTemplateRegion r where r.PageTemplateId = t.PageTemplateId and r.IsCustomEntityRegion = false) then true else false end, case when exists (select r from PageTemplateRegion r where r.PageTemplateId = t.PageTemplateId and r.IsCustomEntityRegion = true) then true else false end from PageTemplate t where t.IsArchived = false");
    }
}
```

FILE: GetPageTemplateRouteFlags.jpql | JpqlQuery
```jpql
select t.PageTemplateId, case when exists (select r from PageTemplateRegion r where r.PageTemplateId = t.PageTemplateId and r.IsCustomEntityRegion = false) then true else false end, case when exists (select r from PageTemplateRegion r where r.PageTemplateId = t.PageTemplateId and r.IsCustomEntityRegion = true) then true else false end from PageTemplate t where t.IsArchived = false
```

FILE: GetPageAccessRulesOrderedQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetPageAccessRulesOrderedQuery {

    public static TypedQuery<PageAccessRule> getPageAccessRulesOrdered(EntityManager em) {
        return em.createQuery(
                "select r from PageAccessRule r order by r.UserAreaCode, r.RoleId",
                PageAccessRule.class);
    }
}
```

FILE: GetPageAccessRulesOrdered.jpql | JpqlQuery
```jpql
select r from PageAccessRule r order by r.UserAreaCode, r.RoleId
```

FILE: GetPageVersionsByPageIdQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class GetPageVersionsByPageIdQuery {

    public static Query getPageVersionsByPageId(EntityManager em, Integer pageId) {
        return em.createNativeQuery(
                "SELECT v.* FROM [{{schema}}].[PageVersion] AS v INNER JOIN [{{schema}}].[PageTemplate] AS t ON t.[PageTemplateId] = v.[PageTemplateId] WHERE t.[IsArchived] = 0 AND v.[PageId] = ?1 ORDER BY CASE WHEN v.[WorkFlowStatusId] = 1 THEN 0 ELSE 1 END, v.[CreateDate] DESC",
                PageVersion.class)
            .setParameter(1, pageId);
    }
}
```

FILE: GetPageVersionsByPageId.sql | SqlQuery
```sql
SELECT v.*
FROM [{{schema}}].[PageVersion] AS v
INNER JOIN [{{schema}}].[PageTemplate] AS t ON t.[PageTemplateId] = v.[PageTemplateId]
WHERE t.[IsArchived] = 0 AND v.[PageId] = ?1
ORDER BY CASE WHEN v.[WorkFlowStatusId] = 1 THEN 0 ELSE 1 END, v.[CreateDate] DESC
```

FILE: GetPageVersionBlockEntityMicroSummariesQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.Collection;
import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class GetPageVersionBlockEntityMicroSummariesQuery {

    public static Query getPageVersionBlockEntityMicroSummaries(EntityManager em, Collection<Integer> pageVersionBlockIds) {
        return em.createQuery(
                "select b.PageVersionBlockId, v.PageId, v.Title, case when exists (select q from PagePublishStatusQuery q where q.PageVersionId = v.PageVersionId) then false else true end from PageVersionBlock b join PageVersion v on v.PageVersionId = b.PageVersionId join PageBlockType t on t.PageBlockTypeId = b.PageBlockTypeId where t.IsArchived = false and b.PageVersionBlockId in :pageVersionBlockIds")
            .setParameter("pageVersionBlockIds", pageVersionBlockIds);
    }
}
```

FILE: GetPageVersionBlockEntityMicroSummaries.jpql | JpqlQuery
```jpql
select b.PageVersionBlockId, v.PageId, v.Title, case when exists (select q from PagePublishStatusQuery q where q.PageVersionId = v.PageVersionId) then false else true end from PageVersionBlock b join PageVersion v on v.PageVersionId = b.PageVersionId join PageBlockType t on t.PageBlockTypeId = b.PageBlockTypeId where t.IsArchived = false and b.PageVersionBlockId in :pageVersionBlockIds
```

FILE: GetPageVersionEntityMicroSummariesQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.Collection;
import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class GetPageVersionEntityMicroSummariesQuery {

    public static Query getPageVersionEntityMicroSummaries(EntityManager em, Collection<Integer> pageVersionIds) {
        return em.createQuery(
                "select v.PageVersionId, v.PageId, v.Title, case when exists (select q from PagePublishStatusQuery q where q.PageVersionId = v.PageVersionId) then false else true end from PageVersion v where v.PageVersionId in :pageVersionIds")
            .setParameter("pageVersionIds", pageVersionIds);
    }
}
```

FILE: GetPageVersionEntityMicroSummaries.jpql | JpqlQuery
```jpql
select v.PageVersionId, v.PageId, v.Title, case when exists (select q from PagePublishStatusQuery q where q.PageVersionId = v.PageVersionId) then false else true end from PageVersion v where v.PageVersionId in :pageVersionIds
```

FILE: GetPageVersionBlockRenderRowQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class GetPageVersionBlockRenderRowQuery {

    public static Query getPageVersionBlockRenderRow(EntityManager em, Integer pageVersionBlockId) {
        return em.createQuery(
                "select b, t.FileName from PageVersionBlock b join PageBlockType t on t.PageBlockTypeId = b.PageBlockTypeId where t.IsArchived = false and b.PageVersionBlockId = :pageVersionBlockId")
            .setParameter("pageVersionBlockId", pageVersionBlockId);
    }
}
```

FILE: GetPageVersionBlockRenderRow.jpql | JpqlQuery
```jpql
select b, t.FileName from PageVersionBlock b join PageBlockType t on t.PageBlockTypeId = b.PageBlockTypeId where t.IsArchived = false and b.PageVersionBlockId = :pageVersionBlockId
```

FILE: GetOrderedPageVersionBlockIdsQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetOrderedPageVersionBlockIdsQuery {

    public static TypedQuery<Integer> getOrderedPageVersionBlockIds(EntityManager em, Integer pageVersionId, Integer pageTemplateRegionId) {
        return em.createQuery(
                "select b.PageVersionBlockId from PageVersionBlock b join PageBlockType t on t.PageBlockTypeId = b.PageBlockTypeId where t.IsArchived = false and b.PageVersionId = :pageVersionId and b.PageTemplateRegionId = :pageTemplateRegionId order by b.Ordering",
                Integer.class)
            .setParameter("pageVersionId", pageVersionId)
            .setParameter("pageTemplateRegionId", pageTemplateRegionId);
    }
}
```

FILE: GetOrderedPageVersionBlockIds.jpql | JpqlQuery
```jpql
select b.PageVersionBlockId from PageVersionBlock b join PageBlockType t on t.PageBlockTypeId = b.PageBlockTypeId where t.IsArchived = false and b.PageVersionId = :pageVersionId and b.PageTemplateRegionId = :pageTemplateRegionId order by b.Ordering
```

FILE: GetDraftPageVersionQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetDraftPageVersionQuery {

    public static TypedQuery<PageVersion> getDraftPageVersion(EntityManager em, Integer pageId) {
        return em.createQuery(
                "select v from PageVersion v join PageTemplate t on t.PageTemplateId = v.PageTemplateId where t.IsArchived = false and v.PageId = :pageId and v.WorkFlowStatusId = 1",
                PageVersion.class)
            .setParameter("pageId", pageId);
    }
}
```

FILE: GetDraftPageVersion.jpql | JpqlQuery
```jpql
select v from PageVersion v join PageTemplate t on t.PageTemplateId = v.PageTemplateId where t.IsArchived = false and v.PageId = :pageId and v.WorkFlowStatusId = 1
```

FILE: GetPageVersionBlockForUpdateQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class GetPageVersionBlockForUpdateQuery {

    public static Query getPageVersionBlockForUpdate(EntityManager em, Integer pageVersionBlockId) {
        return em.createQuery(
                "select b, t.FileName from PageVersionBlock b join PageBlockType t on t.PageBlockTypeId = b.PageBlockTypeId where b.PageVersionBlockId = :pageVersionBlockId")
            .setParameter("pageVersionBlockId", pageVersionBlockId);
    }
}
```

FILE: GetPageVersionBlockForUpdate.jpql | JpqlQuery
```jpql
select b, t.FileName from PageVersionBlock b join PageBlockType t on t.PageBlockTypeId = b.PageBlockTypeId where b.PageVersionBlockId = :pageVersionBlockId
```

FILE: GetRoleCodeRowsQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class GetRoleCodeRowsQuery {

    public static Query getRoleCodeRows(EntityManager em) {
        return em.createQuery(
                "select r.RoleCode, r.RoleId from Role r where r.RoleCode is not null");
    }
}
```

FILE: GetRoleCodeRows.jpql | JpqlQuery
```jpql
select r.RoleCode, r.RoleId from Role r where r.RoleCode is not null
```

FILE: GetUpdatableCurrentUserValuesQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class GetUpdatableCurrentUserValuesQuery {

    public static Query getUpdatableCurrentUserValues(EntityManager em, Integer userId) {
        return em.createQuery(
                "select u.Email, u.FirstName, u.LastName from User u where u.IsSystemAccount = false and u.DeletedDate is null and u.DeactivatedDate is null and u.UserId = :userId")
            .setParameter("userId", userId);
    }
}
```

FILE: GetUpdatableCurrentUserValues.jpql | JpqlQuery
```jpql
select u.Email, u.FirstName, u.LastName from User u where u.IsSystemAccount = false and u.DeletedDate is null and u.DeactivatedDate is null and u.UserId = :userId
```

FILE: GetUpdatableUserByIdQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetUpdatableUserByIdQuery {

    public static TypedQuery<User> getUpdatableUserById(EntityManager em, Integer userId) {
        return em.createQuery(
                "select u from User u where u.DeletedDate is null and u.IsSystemAccount = false and u.UserId = :userId",
                User.class)
            .setParameter("userId", userId);
    }
}
```

FILE: GetUpdatableUserById.jpql | JpqlQuery
```jpql
select u from User u where u.DeletedDate is null and u.IsSystemAccount = false and u.UserId = :userId
```

FILE: GetUserByIdQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetUserByIdQuery {

    public static TypedQuery<User> getUserById(EntityManager em, Integer userId) {
        return em.createQuery(
                "select u from User u where u.UserId = :userId",
                User.class)
            .setParameter("userId", userId);
    }
}
```

FILE: GetUserById.jpql | JpqlQuery
```jpql
select u from User u where u.UserId = :userId
```

FILE: GetUserByEmailQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetUserByEmailQuery {

    public static TypedQuery<User> getUserByEmail(EntityManager em, String userAreaCode, String email) {
        return em.createQuery(
                "select u from User u where u.UserAreaCode = :userAreaCode and u.Email = :email",
                User.class)
            .setParameter("userAreaCode", userAreaCode)
            .setParameter("email", email);
    }
}
```

FILE: GetUserByEmail.jpql | JpqlQuery
```jpql
select u from User u where u.UserAreaCode = :userAreaCode and u.Email = :email
```

FILE: GetUserByUniqueUsernameQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetUserByUniqueUsernameQuery {

    public static TypedQuery<User> getUserByUniqueUsername(EntityManager em, String userAreaCode, String uniqueUsername) {
        return em.createQuery(
                "select u from User u where u.UserAreaCode = :userAreaCode and u.UniqueUsername = :uniqueUsername",
                User.class)
            .setParameter("userAreaCode", userAreaCode)
            .setParameter("uniqueUsername", uniqueUsername);
    }
}
```

FILE: GetUserByUniqueUsername.jpql | JpqlQuery
```jpql
select u from User u where u.UserAreaCode = :userAreaCode and u.UniqueUsername = :uniqueUsername
```

FILE: GetUserEmailByIdQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class GetUserEmailByIdQuery {

    public static Query getUserEmailById(EntityManager em, Integer userId) {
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

FILE: GetPageDirectoryEntitySummariesQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.Collection;
import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class GetPageDirectoryEntitySummariesQuery {

    public static Query getPageDirectoryEntitySummaries(EntityManager em, Collection<Integer> pageDirectoryIds) {
        return em.createQuery(
                "select d.PageDirectoryId, coalesce(d.Name, d.UrlPath) from PageDirectory d where d.PageDirectoryId in :pageDirectoryIds")
            .setParameter("pageDirectoryIds", pageDirectoryIds);
    }
}
```

FILE: GetPageDirectoryEntitySummaries.jpql | JpqlQuery
```jpql
select d.PageDirectoryId, coalesce(d.Name, d.UrlPath) from PageDirectory d where d.PageDirectoryId in :pageDirectoryIds
```

FILE: GetPageDirectoryTreeRowsQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class GetPageDirectoryTreeRowsQuery {

    public static Query getPageDirectoryTreeRows(EntityManager em) {
        return em.createQuery(
                "select d, c, count(p) from PageDirectory d join User c on c.UserId = d.CreatorId left join Page p on p.PageDirectoryId = d.PageDirectoryId group by d, c");
    }
}
```

FILE: GetPageDirectoryTreeRows.jpql | JpqlQuery
```jpql
select d, c, count(p) from PageDirectory d join User c on c.UserId = d.CreatorId left join Page p on p.PageDirectoryId = d.PageDirectoryId group by d, c
```

FILE: GetPageTemplateByIdQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetPageTemplateByIdQuery {

    public static TypedQuery<PageTemplate> getPageTemplateById(EntityManager em, Integer pageTemplateId) {
        return em.createQuery(
                "select t from PageTemplate t where t.PageTemplateId = :pageTemplateId",
                PageTemplate.class)
            .setParameter("pageTemplateId", pageTemplateId);
    }
}
```

FILE: GetPageTemplateById.jpql | JpqlQuery
```jpql
select t from PageTemplate t where t.PageTemplateId = :pageTemplateId
```

REPORT:

```json
{
  "model": "Claude, made by Anthropic (exact version not stated to me by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Every table is written as [{{schema}}].[Table] in native SQL and as schema = \"{{schema}}\" in @Table annotations.",
    "Entities map scalar columns only. EF navigation properties and collections are not mapped; foreign keys stay scalar, and the EF joins that filter rows (required navigations) are written as explicit JPQL joins with ON clauses, as in the worked example.",
    "EF Include() calls are not translated. Root rows of each query are kept; child rows that were loaded only by Include (access rules, page tags, directory locales, block type templates, template regions, creator and other reference navigations) are not returned. The caller must add queries for child data if needed.",
    "The DbContext class, the IEntityTypeConfiguration map classes and the IQueryable extension helpers are not emitted as files. Their table, column and key information is carried by the annotations; the persistence unit is built from the entity classes as the rules state.",
    "Map settings with no read-time effect (HasMaxLength, IsCharType, IsNVarCharMaxType, IsUtc, IsRequired) are not reproduced; the DDL is not generated. Datetime2 columns are read as LocalDateTime without UTC conversion, as the database holds them.",
    "Database triggers named in HasTrigger (Cofoundry.*_CascadeDelete) are database objects, not mappings; they are not referenced by the translation.",
    "The table \"User\" is a reserved word in T-SQL; it is written as \"\\\"User\\\"\" so that EclipseLink quotes it with the delimiters of the SQL Server platform. This assumes EclipseLink converts quoted identifiers for SQLServer.",
    "The char(n) columns (UserAreaCode, RoleCode, PermissionCode, EntityDefinitionCode, VerificationToken, CustomEntityDefinitionCode, PublishStatusCode, UserAreaCode of Page and PageDirectory) are mapped as String. Values are read as stored with padding, as EF also reads them.",
    "The bit NULL column IsSystemAccount is mapped to Boolean; all bit NOT NULL columns are primitive boolean. Integer columns are Integer, bigint is Long, smallint (PublishStatusQueryId) is Short, binary(32) is byte[].",
    "Identity primary keys use GenerationType.IDENTITY as EF Core does by convention; non-identity keys (UserAreaCode, PageDirectoryPath.PageDirectoryId, composite keys) have no generation.",
    "Composite keys are mapped with @IdClass and a nested public static key class, as in the worked example (ImageAssetGroupItem, ImageAssetTag, PageDirectoryClosure, PageGroupItem, PageTag, PagePublishStatusQuery, RolePermission).",
    "Column renames from the input maps are kept: DefaultAnchorLocation maps ImageCropAnchorLocationId; ParentGroupId maps ParentPageGroupId. Java field names equal the C# property names, as in the worked example.",
    "The package of all classes is Cofoundry.Domain.Data, the namespace of the entity classes; the handler namespaces Cofoundry.Domain.Internal and Cofoundry.Domain are merged into it, because all classes of the answer share one package.",
    "WorkFlowStatus numeric values are not given in the input. Draft is assumed to be 1 and Published to be 2 (hard-coded in GetPreferredPageVersion, GetPageVersionsByPageId, GetDraftPageVersion).",
    "PublishStatusQuery numeric values are not given in the input. Queries that filter by publish status take the value as a parameter publishStatusQueryId (Short); the caller passes the value of Latest (the handler GetPageSummariesByIdRange uses (short)PublishStatusQuery.Latest).",
    "The helpers FilterActive and FilterByStatus are not in the input. FilterActive is assumed to mean PageTemplate.IsArchived = false; FilterByStatus is assumed to mean PublishStatusQueryId equality with no date filter.",
    "Several handler bodies are incomplete or only commented out (GetRegionsAsync, QueryPageAsync else branches, GetPagesAsync of the range render handler, GetCustomTemplate, the else branch of GetPageRenderSummary). Where the commented LINQ states the intent it was translated (GetActivePageTemplateRegionsByPageVersionId, GetPageVersionByPublishStatus, GetPageVersionsByPublishStatusForPageIds). Otherwise no query was produced.",
    "Queries shared by several handlers are written once: GetPageById (3 handlers), GetPageDirectoryById (3), GetUserById (3), GetActivePageVersionBlocks (2), GetSpecificPageVersion (2), GetPageVersionByPublishStatus (2), GetInheritedPageDirectoryClosures (1, page variant), GetPageVersionBlockForUpdate and similar are single-use.",
    "Calls to other handlers, mappers, caches, the domain repository, write commands (LogSuccessfulAuthenticationCommand, LogFailedAuthenticationAttemptCommand), HasExceededMaxAuthenticationAttemptsQuery, GetPageRouteByIdQuery and other queries outside the input are not translated.",
    "Projections (anonymous types, dictionaries, tuples) are returned as Query with Object[] rows; the caller maps the rows, as the EF code maps them.",
    "Paging (ToPagedResultAsync) of GetPageVersionSummariesByPageId is not translated; the caller applies setFirstResult and setMaxResults on the returned query.",
    "FirstOrDefaultAsync is translated with setMaxResults(1) only in GetSignInUserByUniqueUsername; SingleOrDefault and list queries are returned unbounded for the caller to run with getResultList or getSingleResult.",
    "Native queries use EclipseLink positional parameters ?1 with setParameter(1, value), and T-SQL TOP and CASE in ORDER BY, which JPQL does not express; they return entity rows of PageVersion.",
    "EF Count() and Any() over navigation collections are translated as EXISTS subqueries; the EF COUNT over PageGroupItems and PageTemplateRegions is translated with a left join and count.",
    "Collection parameters (IN lists) must not be empty when passed by the caller; EF would produce a constant false for an empty list, while EclipseLink may fail on an empty IN.",
    "The handler GetRoleDetailsByRoleCode uses the projection GetRoleCodeRows, which returns RoleCode and RoleId rows; the dictionary is built by the caller.",
    "The deprecated entities ImageAssetGroup, ImageAssetGroupItem, PageGroup and PageGroupItem are translated as they are in the input, with their Obsolete markers not reproduced.",
    "The query methods of GetPageRouteLookup use the four queries GetAllPages, GetPageVersionRouteRows, GetPageTemplateRouteFlags and GetPageAccessRulesOrdered; the GetAllActiveLocales query is the one used by the route lookup for the locale list.",
    "EclipseLink entity names are the unqualified class names (Page, User, PageVersion, and so on) and JPQL identifiers do not collide with JPQL keywords."
  ]
}
```