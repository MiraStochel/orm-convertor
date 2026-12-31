FILE: EmailDomain.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.time.LocalDateTime;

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

    public int getEmailDomainId() { return EmailDomainId; }
    public void setEmailDomainId(int emailDomainId) { EmailDomainId = emailDomainId; }
    public String getName() { return Name; }
    public void setName(String name) { Name = name; }
    public byte[] getNameHash() { return NameHash; }
    public void setNameHash(byte[] nameHash) { NameHash = nameHash; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime createDate) { CreateDate = createDate; }
}
```

FILE: ImageAsset.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@Table(name = "ImageAsset", schema = "{{schema}}")
public class ImageAsset {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "ImageAssetId")
    private int ImageAssetId;

    @Column(name = "FileName")
    private String FileName;

    @Column(name = "WidthInPixels")
    private int WidthInPixels;

    @Column(name = "HeightInPixels")
    private int HeightInPixels;

    @Column(name = "FileExtension")
    private String FileExtension;

    @Column(name = "FileSizeInBytes")
    private long FileSizeInBytes;

    @Column(name = "CreateDate")
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId")
    private int CreatorId;

    @Column(name = "UpdateDate")
    private LocalDateTime UpdateDate;

    @Column(name = "ImageCropAnchorLocationId")
    private Integer DefaultAnchorLocation;

    @Column(name = "UpdaterId")
    private int UpdaterId;

    @Column(name = "Title")
    private String Title;

    @Column(name = "FileUpdateDate")
    private LocalDateTime FileUpdateDate;

    @Column(name = "FileNameOnDisk")
    private String FileNameOnDisk;

    @Column(name = "VerificationToken")
    private String VerificationToken;

    public int getImageAssetId() { return ImageAssetId; }
    public void setImageAssetId(int imageAssetId) { ImageAssetId = imageAssetId; }
    public String getFileName() { return FileName; }
    public void setFileName(String fileName) { FileName = fileName; }
    public int getWidthInPixels() { return WidthInPixels; }
    public void setWidthInPixels(int widthInPixels) { WidthInPixels = widthInPixels; }
    public int getHeightInPixels() { return HeightInPixels; }
    public void setHeightInPixels(int heightInPixels) { HeightInPixels = heightInPixels; }
    public String getFileExtension() { return FileExtension; }
    public void setFileExtension(String fileExtension) { FileExtension = fileExtension; }
    public long getFileSizeInBytes() { return FileSizeInBytes; }
    public void setFileSizeInBytes(long fileSizeInBytes) { FileSizeInBytes = fileSizeInBytes; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime createDate) { CreateDate = createDate; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int creatorId) { CreatorId = creatorId; }
    public LocalDateTime getUpdateDate() { return UpdateDate; }
    public void setUpdateDate(LocalDateTime updateDate) { UpdateDate = updateDate; }
    public Integer getDefaultAnchorLocation() { return DefaultAnchorLocation; }
    public void setDefaultAnchorLocation(Integer defaultAnchorLocation) { DefaultAnchorLocation = defaultAnchorLocation; }
    public int getUpdaterId() { return UpdaterId; }
    public void setUpdaterId(int updaterId) { UpdaterId = updaterId; }
    public String getTitle() { return Title; }
    public void setTitle(String title) { Title = title; }
    public LocalDateTime getFileUpdateDate() { return FileUpdateDate; }
    public void setFileUpdateDate(LocalDateTime fileUpdateDate) { FileUpdateDate = fileUpdateDate; }
    public String getFileNameOnDisk() { return FileNameOnDisk; }
    public void setFileNameOnDisk(String fileNameOnDisk) { FileNameOnDisk = fileNameOnDisk; }
    public String getVerificationToken() { return VerificationToken; }
    public void setVerificationToken(String verificationToken) { VerificationToken = verificationToken; }
}
```

FILE: ImageAssetGroup.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.time.LocalDateTime;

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

    @Column(name = "CreateDate")
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId")
    private int CreatorId;

    public int getImageAssetGroupId() { return ImageAssetGroupId; }
    public void setImageAssetGroupId(int imageAssetGroupId) { ImageAssetGroupId = imageAssetGroupId; }
    public String getGroupName() { return GroupName; }
    public void setGroupName(String groupName) { GroupName = groupName; }
    public Integer getParentImageAssetGroupId() { return ParentImageAssetGroupId; }
    public void setParentImageAssetGroupId(Integer parentImageAssetGroupId) { ParentImageAssetGroupId = parentImageAssetGroupId; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime createDate) { CreateDate = createDate; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int creatorId) { CreatorId = creatorId; }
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
@IdClass(ImageAssetGroupItem.Id.class)
public class ImageAssetGroupItem {
    @Id
    @Column(name = "ImageAssetId")
    private int ImageAssetId;

    @Id
    @Column(name = "ImageAssetGroupId")
    private int ImageAssetGroupId;

    @Column(name = "CreatorId")
    private int CreatorId;

    @Column(name = "CreateDate")
    private LocalDateTime CreateDate;

    @Column(name = "Ordering")
    private int Ordering;

    public int getImageAssetId() { return ImageAssetId; }
    public void setImageAssetId(int imageAssetId) { ImageAssetId = imageAssetId; }
    public int getImageAssetGroupId() { return ImageAssetGroupId; }
    public void setImageAssetGroupId(int imageAssetGroupId) { ImageAssetGroupId = imageAssetGroupId; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int creatorId) { CreatorId = creatorId; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime createDate) { CreateDate = createDate; }
    public int getOrdering() { return Ordering; }
    public void setOrdering(int ordering) { Ordering = ordering; }

    public static class Id implements Serializable {
        public int ImageAssetId;
        public int ImageAssetGroupId;
        public Id() {}
        public Id(int imageAssetId, int imageAssetGroupId) {
            ImageAssetId = imageAssetId;
            ImageAssetGroupId = imageAssetGroupId;
        }
        @Override public boolean equals(Object o) {
            if (this == o) return true;
            if (!(o instanceof Id other)) return false;
            return ImageAssetId == other.ImageAssetId && ImageAssetGroupId == other.ImageAssetGroupId;
        }
        @Override public int hashCode() { return Objects.hash(ImageAssetId, ImageAssetGroupId); }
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
@IdClass(ImageAssetTag.Id.class)
public class ImageAssetTag {
    @Id
    @Column(name = "ImageAssetId")
    private int ImageAssetId;

    @Id
    @Column(name = "TagId")
    private int TagId;

    @Column(name = "CreateDate")
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId")
    private int CreatorId;

    public int getImageAssetId() { return ImageAssetId; }
    public void setImageAssetId(int imageAssetId) { ImageAssetId = imageAssetId; }
    public int getTagId() { return TagId; }
    public void setTagId(int tagId) { TagId = tagId; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime createDate) { CreateDate = createDate; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int creatorId) { CreatorId = creatorId; }

    public static class Id implements Serializable {
        public int ImageAssetId;
        public int TagId;
        public Id() {}
        public Id(int imageAssetId, int tagId) { ImageAssetId = imageAssetId; TagId = tagId; }
        @Override public boolean equals(Object o) {
            if (this == o) return true;
            if (!(o instanceof Id other)) return false;
            return ImageAssetId == other.ImageAssetId && TagId == other.TagId;
        }
        @Override public int hashCode() { return Objects.hash(ImageAssetId, TagId); }
    }
}
```

FILE: Locale.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;

@Entity
@Table(name = "Locale", schema = "{{schema}}")
public class Locale {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "LocaleId")
    private int LocaleId;

    @Column(name = "ParentLocaleId")
    private Integer ParentLocaleId;

    @Column(name = "IETFLanguageTag")
    private String IETFLanguageTag;

    @Column(name = "LocaleName")
    private String LocaleName;

    @Column(name = "IsActive")
    private boolean IsActive;

    public int getLocaleId() { return LocaleId; }
    public void setLocaleId(int localeId) { LocaleId = localeId; }
    public Integer getParentLocaleId() { return ParentLocaleId; }
    public void setParentLocaleId(Integer parentLocaleId) { ParentLocaleId = parentLocaleId; }
    public String getIETFLanguageTag() { return IETFLanguageTag; }
    public void setIETFLanguageTag(String iETFLanguageTag) { IETFLanguageTag = iETFLanguageTag; }
    public String getLocaleName() { return LocaleName; }
    public void setLocaleName(String localeName) { LocaleName = localeName; }
    public boolean isIsActive() { return IsActive; }
    public void setIsActive(boolean isActive) { IsActive = isActive; }
}
```

FILE: PageDirectory.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@Table(name = "PageDirectory", schema = "{{schema}}")
public class PageDirectory {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageDirectoryId")
    private int PageDirectoryId;

    @Column(name = "ParentPageDirectoryId")
    private Integer ParentPageDirectoryId;

    @Column(name = "Name")
    private String Name;

    @Column(name = "UrlPath")
    private String UrlPath;

    @Column(name = "CreateDate")
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId")
    private int CreatorId;

    @Column(name = "AccessRuleViolationActionId")
    private Integer AccessRuleViolationActionId;

    @Column(name = "UserAreaCodeForSignInRedirect")
    private String UserAreaCodeForSignInRedirect;

    public int getPageDirectoryId() { return PageDirectoryId; }
    public void setPageDirectoryId(int pageDirectoryId) { PageDirectoryId = pageDirectoryId; }
    public Integer getParentPageDirectoryId() { return ParentPageDirectoryId; }
    public void setParentPageDirectoryId(Integer parentPageDirectoryId) { ParentPageDirectoryId = parentPageDirectoryId; }
    public String getName() { return Name; }
    public void setName(String name) { Name = name; }
    public String getUrlPath() { return UrlPath; }
    public void setUrlPath(String urlPath) { UrlPath = urlPath; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime createDate) { CreateDate = createDate; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int creatorId) { CreatorId = creatorId; }
    public Integer getAccessRuleViolationActionId() { return AccessRuleViolationActionId; }
    public void setAccessRuleViolationActionId(Integer accessRuleViolationActionId) { AccessRuleViolationActionId = accessRuleViolationActionId; }
    public String getUserAreaCodeForSignInRedirect() { return UserAreaCodeForSignInRedirect; }
    public void setUserAreaCodeForSignInRedirect(String userAreaCodeForSignInRedirect) { UserAreaCodeForSignInRedirect = userAreaCodeForSignInRedirect; }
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
@IdClass(PageDirectoryClosure.Id.class)
public class PageDirectoryClosure {
    @Id
    @Column(name = "AncestorPageDirectoryId")
    private int AncestorPageDirectoryId;

    @Id
    @Column(name = "DescendantPageDirectoryId")
    private int DescendantPageDirectoryId;

    @Column(name = "Distance")
    private int Distance;

    public int getAncestorPageDirectoryId() { return AncestorPageDirectoryId; }
    public void setAncestorPageDirectoryId(int ancestorPageDirectoryId) { AncestorPageDirectoryId = ancestorPageDirectoryId; }
    public int getDescendantPageDirectoryId() { return DescendantPageDirectoryId; }
    public void setDescendantPageDirectoryId(int descendantPageDirectoryId) { DescendantPageDirectoryId = descendantPageDirectoryId; }
    public int getDistance() { return Distance; }
    public void setDistance(int distance) { Distance = distance; }

    public static class Id implements Serializable {
        public int AncestorPageDirectoryId;
        public int DescendantPageDirectoryId;
        public Id() {}
        public Id(int ancestorPageDirectoryId, int descendantPageDirectoryId) {
            AncestorPageDirectoryId = ancestorPageDirectoryId;
            DescendantPageDirectoryId = descendantPageDirectoryId;
        }
        @Override public boolean equals(Object o) {
            if (this == o) return true;
            if (!(o instanceof Id other)) return false;
            return AncestorPageDirectoryId == other.AncestorPageDirectoryId
                && DescendantPageDirectoryId == other.DescendantPageDirectoryId;
        }
        @Override public int hashCode() { return Objects.hash(AncestorPageDirectoryId, DescendantPageDirectoryId); }
    }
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
    @Column(name = "PageDirectoryId")
    private int PageDirectoryId;

    @Column(name = "FullUrlPath")
    private String FullUrlPath;

    @Column(name = "Depth")
    private int Depth;

    public int getPageDirectoryId() { return PageDirectoryId; }
    public void setPageDirectoryId(int pageDirectoryId) { PageDirectoryId = pageDirectoryId; }
    public String getFullUrlPath() { return FullUrlPath; }
    public void setFullUrlPath(String fullUrlPath) { FullUrlPath = fullUrlPath; }
    public int getDepth() { return Depth; }
    public void setDepth(int depth) { Depth = depth; }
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
    private int PageDirectoryLocaleId;

    @Column(name = "PageDirectoryId")
    private int PageDirectoryId;

    @Column(name = "LocaleId")
    private int LocaleId;

    @Column(name = "UrlPath")
    private String UrlPath;

    @Column(name = "CreateDate")
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId")
    private int CreatorId;

    public int getPageDirectoryLocaleId() { return PageDirectoryLocaleId; }
    public void setPageDirectoryLocaleId(int pageDirectoryLocaleId) { PageDirectoryLocaleId = pageDirectoryLocaleId; }
    public int getPageDirectoryId() { return PageDirectoryId; }
    public void setPageDirectoryId(int pageDirectoryId) { PageDirectoryId = pageDirectoryId; }
    public int getLocaleId() { return LocaleId; }
    public void setLocaleId(int localeId) { LocaleId = localeId; }
    public String getUrlPath() { return UrlPath; }
    public void setUrlPath(String urlPath) { UrlPath = urlPath; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime createDate) { CreateDate = createDate; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int creatorId) { CreatorId = creatorId; }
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
    private int PageDirectoryAccessRuleId;

    @Column(name = "PageDirectoryId")
    private int PageDirectoryId;

    @Column(name = "UserAreaCode")
    private String UserAreaCode;

    @Column(name = "RoleId")
    private Integer RoleId;

    @Column(name = "CreatorId")
    private int CreatorId;

    @Column(name = "CreateDate")
    private LocalDateTime CreateDate;

    public int getPageDirectoryAccessRuleId() { return PageDirectoryAccessRuleId; }
    public void setPageDirectoryAccessRuleId(int pageDirectoryAccessRuleId) { PageDirectoryAccessRuleId = pageDirectoryAccessRuleId; }
    public int getPageDirectoryId() { return PageDirectoryId; }
    public void setPageDirectoryId(int pageDirectoryId) { PageDirectoryId = pageDirectoryId; }
    public String getUserAreaCode() { return UserAreaCode; }
    public void setUserAreaCode(String userAreaCode) { UserAreaCode = userAreaCode; }
    public Integer getRoleId() { return RoleId; }
    public void setRoleId(Integer roleId) { RoleId = roleId; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int creatorId) { CreatorId = creatorId; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime createDate) { CreateDate = createDate; }
}
```

FILE: PageTemplate.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@Table(name = "PageTemplate", schema = "{{schema}}")
public class PageTemplate {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageTemplateId")
    private int PageTemplateId;

    @Column(name = "FileName")
    private String FileName;

    @Column(name = "Description")
    private String Description;

    @Column(name = "CreateDate")
    private LocalDateTime CreateDate;

    @Column(name = "FullPath")
    private String FullPath;

    @Column(name = "Name")
    private String Name;

    @Column(name = "CustomEntityDefinitionCode")
    private String CustomEntityDefinitionCode;

    @Column(name = "CustomEntityModelType")
    private String CustomEntityModelType;

    @Column(name = "PageTypeId")
    private int PageTypeId;

    @Column(name = "IsArchived")
    private boolean IsArchived;

    @Column(name = "UpdateDate")
    private LocalDateTime UpdateDate;

    public int getPageTemplateId() { return PageTemplateId; }
    public void setPageTemplateId(int pageTemplateId) { PageTemplateId = pageTemplateId; }
    public String getFileName() { return FileName; }
    public void setFileName(String fileName) { FileName = fileName; }
    public String getDescription() { return Description; }
    public void setDescription(String description) { Description = description; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime createDate) { CreateDate = createDate; }
    public String getFullPath() { return FullPath; }
    public void setFullPath(String fullPath) { FullPath = fullPath; }
    public String getName() { return Name; }
    public void setName(String name) { Name = name; }
    public String getCustomEntityDefinitionCode() { return CustomEntityDefinitionCode; }
    public void setCustomEntityDefinitionCode(String customEntityDefinitionCode) { CustomEntityDefinitionCode = customEntityDefinitionCode; }
    public String getCustomEntityModelType() { return CustomEntityModelType; }
    public void setCustomEntityModelType(String customEntityModelType) { CustomEntityModelType = customEntityModelType; }
    public int getPageTypeId() { return PageTypeId; }
    public void setPageTypeId(int pageTypeId) { PageTypeId = pageTypeId; }
    public boolean isIsArchived() { return IsArchived; }
    public void setIsArchived(boolean isArchived) { IsArchived = isArchived; }
    public LocalDateTime getUpdateDate() { return UpdateDate; }
    public void setUpdateDate(LocalDateTime updateDate) { UpdateDate = updateDate; }
}
```

FILE: PageTemplateRegion.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@Table(name = "PageTemplateRegion", schema = "{{schema}}")
public class PageTemplateRegion {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageTemplateRegionId")
    private int PageTemplateRegionId;

    @Column(name = "PageTemplateId")
    private int PageTemplateId;

    @Column(name = "Name")
    private String Name;

    @Column(name = "CreateDate")
    private LocalDateTime CreateDate;

    @Column(name = "IsCustomEntityRegion")
    private boolean IsCustomEntityRegion;

    @Column(name = "UpdateDate")
    private LocalDateTime UpdateDate;

    public int getPageTemplateRegionId() { return PageTemplateRegionId; }
    public void setPageTemplateRegionId(int pageTemplateRegionId) { PageTemplateRegionId = pageTemplateRegionId; }
    public int getPageTemplateId() { return PageTemplateId; }
    public void setPageTemplateId(int pageTemplateId) { PageTemplateId = pageTemplateId; }
    public String getName() { return Name; }
    public void setName(String name) { Name = name; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime createDate) { CreateDate = createDate; }
    public boolean isIsCustomEntityRegion() { return IsCustomEntityRegion; }
    public void setIsCustomEntityRegion(boolean isCustomEntityRegion) { IsCustomEntityRegion = isCustomEntityRegion; }
    public LocalDateTime getUpdateDate() { return UpdateDate; }
    public void setUpdateDate(LocalDateTime updateDate) { UpdateDate = updateDate; }
}
```

FILE: PageBlockType.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.time.LocalDateTime;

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

    @Column(name = "CreateDate")
    private LocalDateTime CreateDate;

    @Column(name = "IsArchived")
    private boolean IsArchived;

    @Column(name = "UpdateDate")
    private LocalDateTime UpdateDate;

    public int getPageBlockTypeId() { return PageBlockTypeId; }
    public void setPageBlockTypeId(int pageBlockTypeId) { PageBlockTypeId = pageBlockTypeId; }
    public String getName() { return Name; }
    public void setName(String name) { Name = name; }
    public String getDescription() { return Description; }
    public void setDescription(String description) { Description = description; }
    public String getFileName() { return FileName; }
    public void setFileName(String fileName) { FileName = fileName; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime createDate) { CreateDate = createDate; }
    public boolean isIsArchived() { return IsArchived; }
    public void setIsArchived(boolean isArchived) { IsArchived = isArchived; }
    public LocalDateTime getUpdateDate() { return UpdateDate; }
    public void setUpdateDate(LocalDateTime updateDate) { UpdateDate = updateDate; }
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
    private int PageBlockTypeTemplateId;

    @Column(name = "PageBlockTypeId")
    private int PageBlockTypeId;

    @Column(name = "Name")
    private String Name;

    @Column(name = "FileName")
    private String FileName;

    @Column(name = "CreateDate")
    private LocalDateTime CreateDate;

    @Column(name = "Description")
    private String Description;

    public int getPageBlockTypeTemplateId() { return PageBlockTypeTemplateId; }
    public void setPageBlockTypeTemplateId(int pageBlockTypeTemplateId) { PageBlockTypeTemplateId = pageBlockTypeTemplateId; }
    public int getPageBlockTypeId() { return PageBlockTypeId; }
    public void setPageBlockTypeId(int pageBlockTypeId) { PageBlockTypeId = pageBlockTypeId; }
    public String getName() { return Name; }
    public void setName(String name) { Name = name; }
    public String getFileName() { return FileName; }
    public void setFileName(String fileName) { FileName = fileName; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime createDate) { CreateDate = createDate; }
    public String getDescription() { return Description; }
    public void setDescription(String description) { Description = description; }
}
```

FILE: Page.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@Table(name = "Page", schema = "{{schema}}")
public class Page {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageId")
    private int PageId;

    @Column(name = "PageDirectoryId")
    private int PageDirectoryId;

    @Column(name = "LocaleId")
    private Integer LocaleId;

    @Column(name = "UrlPath")
    private String UrlPath;

    @Column(name = "PageTypeId")
    private int PageTypeId;

    @Column(name = "CreateDate")
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId")
    private int CreatorId;

    @Column(name = "CustomEntityDefinitionCode")
    private String CustomEntityDefinitionCode;

    @Column(name = "PublishStatusCode")
    private String PublishStatusCode;

    @Column(name = "PublishDate")
    private LocalDateTime PublishDate;

    @Column(name = "AccessRuleViolationActionId")
    private int AccessRuleViolationActionId;

    @Column(name = "UserAreaCodeForSignInRedirect")
    private String UserAreaCodeForSignInRedirect;

    @Column(name = "LastPublishDate")
    private LocalDateTime LastPublishDate;

    public int getPageId() { return PageId; }
    public void setPageId(int pageId) { PageId = pageId; }
    public int getPageDirectoryId() { return PageDirectoryId; }
    public void setPageDirectoryId(int pageDirectoryId) { PageDirectoryId = pageDirectoryId; }
    public Integer getLocaleId() { return LocaleId; }
    public void setLocaleId(Integer localeId) { LocaleId = localeId; }
    public String getUrlPath() { return UrlPath; }
    public void setUrlPath(String urlPath) { UrlPath = urlPath; }
    public int getPageTypeId() { return PageTypeId; }
    public void setPageTypeId(int pageTypeId) { PageTypeId = pageTypeId; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime createDate) { CreateDate = createDate; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int creatorId) { CreatorId = creatorId; }
    public String getCustomEntityDefinitionCode() { return CustomEntityDefinitionCode; }
    public void setCustomEntityDefinitionCode(String customEntityDefinitionCode) { CustomEntityDefinitionCode = customEntityDefinitionCode; }
    public String getPublishStatusCode() { return PublishStatusCode; }
    public void setPublishStatusCode(String publishStatusCode) { PublishStatusCode = publishStatusCode; }
    public LocalDateTime getPublishDate() { return PublishDate; }
    public void setPublishDate(LocalDateTime publishDate) { PublishDate = publishDate; }
    public int getAccessRuleViolationActionId() { return AccessRuleViolationActionId; }
    public void setAccessRuleViolationActionId(int accessRuleViolationActionId) { AccessRuleViolationActionId = accessRuleViolationActionId; }
    public String getUserAreaCodeForSignInRedirect() { return UserAreaCodeForSignInRedirect; }
    public void setUserAreaCodeForSignInRedirect(String userAreaCodeForSignInRedirect) { UserAreaCodeForSignInRedirect = userAreaCodeForSignInRedirect; }
    public LocalDateTime getLastPublishDate() { return LastPublishDate; }
    public void setLastPublishDate(LocalDateTime lastPublishDate) { LastPublishDate = lastPublishDate; }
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
@IdClass(PageTag.Id.class)
public class PageTag {
    @Id
    @Column(name = "PageId")
    private int PageId;

    @Id
    @Column(name = "TagId")
    private int TagId;

    @Column(name = "CreateDate")
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId")
    private int CreatorId;

    public int getPageId() { return PageId; }
    public void setPageId(int pageId) { PageId = pageId; }
    public int getTagId() { return TagId; }
    public void setTagId(int tagId) { TagId = tagId; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime createDate) { CreateDate = createDate; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int creatorId) { CreatorId = creatorId; }

    public static class Id implements Serializable {
        public int PageId;
        public int TagId;
        public Id() {}
        public Id(int pageId, int tagId) { PageId = pageId; TagId = tagId; }
        @Override public boolean equals(Object o) {
            if (this == o) return true;
            if (!(o instanceof Id other)) return false;
            return PageId == other.PageId && TagId == other.TagId;
        }
        @Override public int hashCode() { return Objects.hash(PageId, TagId); }
    }
}
```

FILE: PageGroup.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.time.LocalDateTime;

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

    @Column(name = "CreateDate")
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId")
    private int CreatorId;

    public int getPageGroupId() { return PageGroupId; }
    public void setPageGroupId(int pageGroupId) { PageGroupId = pageGroupId; }
    public String getGroupName() { return GroupName; }
    public void setGroupName(String groupName) { GroupName = groupName; }
    public Integer getParentGroupId() { return ParentGroupId; }
    public void setParentGroupId(Integer parentGroupId) { ParentGroupId = parentGroupId; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime createDate) { CreateDate = createDate; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int creatorId) { CreatorId = creatorId; }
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
@IdClass(PageGroupItem.Id.class)
public class PageGroupItem {
    @Id
    @Column(name = "PageId")
    private int PageId;

    @Id
    @Column(name = "PageGroupId")
    private int PageGroupId;

    @Column(name = "Ordering")
    private int Ordering;

    @Column(name = "CreatorId")
    private int CreatorId;

    @Column(name = "CreateDate")
    private LocalDateTime CreateDate;

    public int getPageId() { return PageId; }
    public void setPageId(int pageId) { PageId = pageId; }
    public int getPageGroupId() { return PageGroupId; }
    public void setPageGroupId(int pageGroupId) { PageGroupId = pageGroupId; }
    public int getOrdering() { return Ordering; }
    public void setOrdering(int ordering) { Ordering = ordering; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int creatorId) { CreatorId = creatorId; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime createDate) { CreateDate = createDate; }

    public static class Id implements Serializable {
        public int PageId;
        public int PageGroupId;
        public Id() {}
        public Id(int pageId, int pageGroupId) { PageId = pageId; PageGroupId = pageGroupId; }
        @Override public boolean equals(Object o) {
            if (this == o) return true;
            if (!(o instanceof Id other)) return false;
            return PageId == other.PageId && PageGroupId == other.PageGroupId;
        }
        @Override public int hashCode() { return Objects.hash(PageId, PageGroupId); }
    }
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
    private int PageAccessRuleId;

    @Column(name = "PageId")
    private int PageId;

    @Column(name = "UserAreaCode")
    private String UserAreaCode;

    @Column(name = "RoleId")
    private Integer RoleId;

    @Column(name = "CreatorId")
    private int CreatorId;

    @Column(name = "CreateDate")
    private LocalDateTime CreateDate;

    public int getPageAccessRuleId() { return PageAccessRuleId; }
    public void setPageAccessRuleId(int pageAccessRuleId) { PageAccessRuleId = pageAccessRuleId; }
    public int getPageId() { return PageId; }
    public void setPageId(int pageId) { PageId = pageId; }
    public String getUserAreaCode() { return UserAreaCode; }
    public void setUserAreaCode(String userAreaCode) { UserAreaCode = userAreaCode; }
    public Integer getRoleId() { return RoleId; }
    public void setRoleId(Integer roleId) { RoleId = roleId; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int creatorId) { CreatorId = creatorId; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime createDate) { CreateDate = createDate; }
}
```

FILE: PageVersion.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@Table(name = "PageVersion", schema = "{{schema}}")
public class PageVersion {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageVersionId")
    private int PageVersionId;

    @Column(name = "PageId")
    private int PageId;

    @Column(name = "PageTemplateId")
    private int PageTemplateId;

    @Column(name = "Title")
    private String Title;

    @Column(name = "MetaDescription")
    private String MetaDescription;

    @Column(name = "WorkFlowStatusId")
    private int WorkFlowStatusId;

    @Column(name = "CreateDate")
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId")
    private int CreatorId;

    @Column(name = "ExcludeFromSitemap")
    private boolean ExcludeFromSitemap;

    @Column(name = "OpenGraphTitle")
    private String OpenGraphTitle;

    @Column(name = "OpenGraphDescription")
    private String OpenGraphDescription;

    @Column(name = "OpenGraphImageId")
    private Integer OpenGraphImageId;

    @Column(name = "DisplayVersion")
    private int DisplayVersion;

    public int getPageVersionId() { return PageVersionId; }
    public void setPageVersionId(int pageVersionId) { PageVersionId = pageVersionId; }
    public int getPageId() { return PageId; }
    public void setPageId(int pageId) { PageId = pageId; }
    public int getPageTemplateId() { return PageTemplateId; }
    public void setPageTemplateId(int pageTemplateId) { PageTemplateId = pageTemplateId; }
    public String getTitle() { return Title; }
    public void setTitle(String title) { Title = title; }
    public String getMetaDescription() { return MetaDescription; }
    public void setMetaDescription(String metaDescription) { MetaDescription = metaDescription; }
    public int getWorkFlowStatusId() { return WorkFlowStatusId; }
    public void setWorkFlowStatusId(int workFlowStatusId) { WorkFlowStatusId = workFlowStatusId; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime createDate) { CreateDate = createDate; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int creatorId) { CreatorId = creatorId; }
    public boolean isExcludeFromSitemap() { return ExcludeFromSitemap; }
    public void setExcludeFromSitemap(boolean excludeFromSitemap) { ExcludeFromSitemap = excludeFromSitemap; }
    public String getOpenGraphTitle() { return OpenGraphTitle; }
    public void setOpenGraphTitle(String openGraphTitle) { OpenGraphTitle = openGraphTitle; }
    public String getOpenGraphDescription() { return OpenGraphDescription; }
    public void setOpenGraphDescription(String openGraphDescription) { OpenGraphDescription = openGraphDescription; }
    public Integer getOpenGraphImageId() { return OpenGraphImageId; }
    public void setOpenGraphImageId(Integer openGraphImageId) { OpenGraphImageId = openGraphImageId; }
    public int getDisplayVersion() { return DisplayVersion; }
    public void setDisplayVersion(int displayVersion) { DisplayVersion = displayVersion; }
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
    private int PageVersionBlockId;

    @Column(name = "PageVersionId")
    private int PageVersionId;

    @Column(name = "PageTemplateRegionId")
    private int PageTemplateRegionId;

    @Column(name = "PageBlockTypeId")
    private int PageBlockTypeId;

    @Column(name = "SerializedData")
    private String SerializedData;

    @Column(name = "Ordering")
    private int Ordering;

    @Column(name = "CreateDate")
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId")
    private int CreatorId;

    @Column(name = "UpdateDate")
    private LocalDateTime UpdateDate;

    @Column(name = "PageBlockTypeTemplateId")
    private Integer PageBlockTypeTemplateId;

    public int getPageVersionBlockId() { return PageVersionBlockId; }
    public void setPageVersionBlockId(int pageVersionBlockId) { PageVersionBlockId = pageVersionBlockId; }
    public int getPageVersionId() { return PageVersionId; }
    public void setPageVersionId(int pageVersionId) { PageVersionId = pageVersionId; }
    public int getPageTemplateRegionId() { return PageTemplateRegionId; }
    public void setPageTemplateRegionId(int pageTemplateRegionId) { PageTemplateRegionId = pageTemplateRegionId; }
    public int getPageBlockTypeId() { return PageBlockTypeId; }
    public void setPageBlockTypeId(int pageBlockTypeId) { PageBlockTypeId = pageBlockTypeId; }
    public String getSerializedData() { return SerializedData; }
    public void setSerializedData(String serializedData) { SerializedData = serializedData; }
    public int getOrdering() { return Ordering; }
    public void setOrdering(int ordering) { Ordering = ordering; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime createDate) { CreateDate = createDate; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int creatorId) { CreatorId = creatorId; }
    public LocalDateTime getUpdateDate() { return UpdateDate; }
    public void setUpdateDate(LocalDateTime updateDate) { UpdateDate = updateDate; }
    public Integer getPageBlockTypeTemplateId() { return PageBlockTypeTemplateId; }
    public void setPageBlockTypeTemplateId(Integer pageBlockTypeTemplateId) { PageBlockTypeTemplateId = pageBlockTypeTemplateId; }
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
@IdClass(PagePublishStatusQuery.Id.class)
public class PagePublishStatusQuery {
    @Id
    @Column(name = "PageId")
    private int PageId;

    @Id
    @Column(name = "PublishStatusQueryId")
    private short PublishStatusQueryId;

    @Column(name = "PageVersionId")
    private int PageVersionId;

    public int getPageId() { return PageId; }
    public void setPageId(int pageId) { PageId = pageId; }
    public short getPublishStatusQueryId() { return PublishStatusQueryId; }
    public void setPublishStatusQueryId(short publishStatusQueryId) { PublishStatusQueryId = publishStatusQueryId; }
    public int getPageVersionId() { return PageVersionId; }
    public void setPageVersionId(int pageVersionId) { PageVersionId = pageVersionId; }

    public static class Id implements Serializable {
        public int PageId;
        public short PublishStatusQueryId;
        public Id() {}
        public Id(int pageId, short publishStatusQueryId) {
            PageId = pageId;
            PublishStatusQueryId = publishStatusQueryId;
        }
        @Override public boolean equals(Object o) {
            if (this == o) return true;
            if (!(o instanceof Id other)) return false;
            return PageId == other.PageId && PublishStatusQueryId == other.PublishStatusQueryId;
        }
        @Override public int hashCode() { return Objects.hash(PageId, PublishStatusQueryId); }
    }
}
```

FILE: Permission.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;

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

    public int getPermissionId() { return PermissionId; }
    public void setPermissionId(int permissionId) { PermissionId = permissionId; }
    public String getEntityDefinitionCode() { return EntityDefinitionCode; }
    public void setEntityDefinitionCode(String entityDefinitionCode) { EntityDefinitionCode = entityDefinitionCode; }
    public String getPermissionCode() { return PermissionCode; }
    public void setPermissionCode(String permissionCode) { PermissionCode = permissionCode; }
}
```

FILE: Role.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;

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

    public int getRoleId() { return RoleId; }
    public void setRoleId(int roleId) { RoleId = roleId; }
    public String getTitle() { return Title; }
    public void setTitle(String title) { Title = title; }
    public String getRoleCode() { return RoleCode; }
    public void setRoleCode(String roleCode) { RoleCode = roleCode; }
    public String getUserAreaCode() { return UserAreaCode; }
    public void setUserAreaCode(String userAreaCode) { UserAreaCode = userAreaCode; }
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
@IdClass(RolePermission.Id.class)
public class RolePermission {
    @Id
    @Column(name = "RoleId")
    private int RoleId;

    @Id
    @Column(name = "PermissionId")
    private int PermissionId;

    public int getRoleId() { return RoleId; }
    public void setRoleId(int roleId) { RoleId = roleId; }
    public int getPermissionId() { return PermissionId; }
    public void setPermissionId(int permissionId) { PermissionId = permissionId; }

    public static class Id implements Serializable {
        public int RoleId;
        public int PermissionId;
        public Id() {}
        public Id(int roleId, int permissionId) { RoleId = roleId; PermissionId = permissionId; }
        @Override public boolean equals(Object o) {
            if (this == o) return true;
            if (!(o instanceof Id other)) return false;
            return RoleId == other.RoleId && PermissionId == other.PermissionId;
        }
        @Override public int hashCode() { return Objects.hash(RoleId, PermissionId); }
    }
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
    private int TagId;

    @Column(name = "TagText")
    private String TagText;

    @Column(name = "CreateDate")
    private LocalDateTime CreateDate;

    public int getTagId() { return TagId; }
    public void setTagId(int tagId) { TagId = tagId; }
    public String getTagText() { return TagText; }
    public void setTagText(String tagText) { TagText = tagText; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime createDate) { CreateDate = createDate; }
}
```

FILE: User.java | JavaEntity
```java
package Cofoundry.Domain.Data;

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

    @Column(name = "Email")
    private String Email;

    @Column(name = "Username")
    private String Username;

    @Column(name = "Password")
    private String Password;

    @Column(name = "CreateDate")
    private LocalDateTime CreateDate;

    @Column(name = "LastPasswordChangeDate")
    private LocalDateTime LastPasswordChangeDate;

    @Column(name = "PreviousSignInDate")
    private LocalDateTime PreviousSignInDate;

    @Column(name = "LastSignInDate")
    private LocalDateTime LastSignInDate;

    @Column(name = "RequirePasswordChange")
    private boolean RequirePasswordChange;

    @Column(name = "CreatorId")
    private Integer CreatorId;

    @Column(name = "RoleId")
    private int RoleId;

    @Column(name = "UserAreaCode")
    private String UserAreaCode;

    @Column(name = "PasswordHashVersion")
    private Integer PasswordHashVersion;

    @Column(name = "IsSystemAccount")
    private boolean IsSystemAccount;

    @Column(name = "EmailDomainId")
    private Integer EmailDomainId;

    @Column(name = "UniqueEmail")
    private String UniqueEmail;

    @Column(name = "UniqueUsername")
    private String UniqueUsername;

    @Column(name = "SecurityStamp")
    private String SecurityStamp;

    @Column(name = "AccountVerifiedDate")
    private LocalDateTime AccountVerifiedDate;

    @Column(name = "DeletedDate")
    private LocalDateTime DeletedDate;

    @Column(name = "DeactivatedDate")
    private LocalDateTime DeactivatedDate;

    @Column(name = "DisplayName")
    private String DisplayName;

    public int getUserId() { return UserId; }
    public void setUserId(int userId) { UserId = userId; }
    public String getFirstName() { return FirstName; }
    public void setFirstName(String firstName) { FirstName = firstName; }
    public String getLastName() { return LastName; }
    public void setLastName(String lastName) { LastName = lastName; }
    public String getEmail() { return Email; }
    public void setEmail(String email) { Email = email; }
    public String getUsername() { return Username; }
    public void setUsername(String username) { Username = username; }
    public String getPassword() { return Password; }
    public void setPassword(String password) { Password = password; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime createDate) { CreateDate = createDate; }
    public LocalDateTime getLastPasswordChangeDate() { return LastPasswordChangeDate; }
    public void setLastPasswordChangeDate(LocalDateTime lastPasswordChangeDate) { LastPasswordChangeDate = lastPasswordChangeDate; }
    public LocalDateTime getPreviousSignInDate() { return PreviousSignInDate; }
    public void setPreviousSignInDate(LocalDateTime previousSignInDate) { PreviousSignInDate = previousSignInDate; }
    public LocalDateTime getLastSignInDate() { return LastSignInDate; }
    public void setLastSignInDate(LocalDateTime lastSignInDate) { LastSignInDate = lastSignInDate; }
    public boolean isRequirePasswordChange() { return RequirePasswordChange; }
    public void setRequirePasswordChange(boolean requirePasswordChange) { RequirePasswordChange = requirePasswordChange; }
    public Integer getCreatorId() { return CreatorId; }
    public void setCreatorId(Integer creatorId) { CreatorId = creatorId; }
    public int getRoleId() { return RoleId; }
    public void setRoleId(int roleId) { RoleId = roleId; }
    public String getUserAreaCode() { return UserAreaCode; }
    public void setUserAreaCode(String userAreaCode) { UserAreaCode = userAreaCode; }
    public Integer getPasswordHashVersion() { return PasswordHashVersion; }
    public void setPasswordHashVersion(Integer passwordHashVersion) { PasswordHashVersion = passwordHashVersion; }
    public boolean isIsSystemAccount() { return IsSystemAccount; }
    public void setIsSystemAccount(boolean isSystemAccount) { IsSystemAccount = isSystemAccount; }
    public Integer getEmailDomainId() { return EmailDomainId; }
    public void setEmailDomainId(Integer emailDomainId) { EmailDomainId = emailDomainId; }
    public String getUniqueEmail() { return UniqueEmail; }
    public void setUniqueEmail(String uniqueEmail) { UniqueEmail = uniqueEmail; }
    public String getUniqueUsername() { return UniqueUsername; }
    public void setUniqueUsername(String uniqueUsername) { UniqueUsername = uniqueUsername; }
    public String getSecurityStamp() { return SecurityStamp; }
    public void setSecurityStamp(String securityStamp) { SecurityStamp = securityStamp; }
    public LocalDateTime getAccountVerifiedDate() { return AccountVerifiedDate; }
    public void setAccountVerifiedDate(LocalDateTime accountVerifiedDate) { AccountVerifiedDate = accountVerifiedDate; }
    public LocalDateTime getDeletedDate() { return DeletedDate; }
    public void setDeletedDate(LocalDateTime deletedDate) { DeletedDate = deletedDate; }
    public LocalDateTime getDeactivatedDate() { return DeactivatedDate; }
    public void setDeactivatedDate(LocalDateTime deactivatedDate) { DeactivatedDate = deactivatedDate; }
    public String getDisplayName() { return DisplayName; }
    public void setDisplayName(String displayName) { DisplayName = displayName; }
}
```

FILE: UserArea.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;

@Entity
@Table(name = "UserArea", schema = "{{schema}}")
public class UserArea {
    @Id
    @Column(name = "UserAreaCode")
    private String UserAreaCode;

    @Column(name = "Name")
    private String Name;

    public String getUserAreaCode() { return UserAreaCode; }
    public void setUserAreaCode(String userAreaCode) { UserAreaCode = userAreaCode; }
    public String getName() { return Name; }
    public void setName(String name) { Name = name; }
}
```

FILE: AuthenticateUserCredentialsQueryHandler_GetUserAsync.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AuthenticateUserCredentialsQueryHandler_GetUserAsync {
    public static TypedQuery<User> AuthenticateUserCredentialsQueryHandler_GetUserAsync(
        EntityManager em, String userAreaCode, String uniqueUsername) {
        String jpql = "SELECT u FROM User u WHERE u.UserAreaCode = :userAreaCode AND u.IsSystemAccount = false AND u.DeletedDate IS NULL AND u.DeactivatedDate IS NULL AND u.UniqueUsername = :uniqueUsername";
        TypedQuery<User> query = em.createQuery(jpql, User.class);
        query.setParameter("userAreaCode", userAreaCode);
        query.setParameter("uniqueUsername", uniqueUsername);
        return query;
    }
}
```

FILE: AuthenticateUserCredentialsQueryHandler_GetUserAsync.jpql | JpqlQuery
```sql
SELECT u FROM User u WHERE u.UserAreaCode = :userAreaCode AND u.IsSystemAccount = false AND u.DeletedDate IS NULL AND u.DeactivatedDate IS NULL AND u.UniqueUsername = :uniqueUsername
```

FILE: GetAllActiveLocalesQueryHandler_GetAllLocales.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllActiveLocalesQueryHandler_GetAllLocales {
    public static TypedQuery<Locale> GetAllActiveLocalesQueryHandler_GetAllLocales(EntityManager em) {
        String jpql = "SELECT l FROM Locale l WHERE l.IsActive = true ORDER BY l.LocaleName";
        return em.createQuery(jpql, Locale.class);
    }
}
```

FILE: GetAllActiveLocalesQueryHandler_GetAllLocales.jpql | JpqlQuery
```sql
SELECT l FROM Locale l WHERE l.IsActive = true ORDER BY l.LocaleName
```

FILE: GetAllPageBlockTypeSummariesQueryHandler_Query.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllPageBlockTypeSummariesQueryHandler_Query {
    public static TypedQuery<PageBlockType> GetAllPageBlockTypeSummariesQueryHandler_Query(EntityManager em) {
        String jpql = "SELECT p FROM PageBlockType p WHERE p.IsArchived = false ORDER BY p.Name";
        return em.createQuery(jpql, PageBlockType.class);
    }
}
```

FILE: GetAllPageBlockTypeSummariesQueryHandler_Query.jpql | JpqlQuery
```sql
SELECT p FROM PageBlockType p WHERE p.IsArchived = false ORDER BY p.Name
```

FILE: GetAllPageDirectoryRoutesQueryHandler_ExecuteAsync.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllPageDirectoryRoutesQueryHandler_ExecuteAsync {
    public static TypedQuery<PageDirectory> GetAllPageDirectoryRoutesQueryHandler_ExecuteAsync(EntityManager em) {
        String jpql = "SELECT d FROM PageDirectory d";
        return em.createQuery(jpql, PageDirectory.class);
    }
}
```

FILE: GetAllPageDirectoryRoutesQueryHandler_ExecuteAsync.jpql | JpqlQuery
```sql
SELECT d FROM PageDirectory d
```

FILE: GetAllPageGroupMicroSummariesQueryHandler_ExecuteAsync.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetAllPageGroupMicroSummariesQueryHandler_ExecuteAsync {
    public static Query GetAllPageGroupMicroSummariesQueryHandler_ExecuteAsync(EntityManager em) {
        String jpql = "SELECT g.GroupName, g.PageGroupId, g.ParentGroupId FROM PageGroup g ORDER BY g.GroupName";
        return em.createQuery(jpql);
    }
}
```

FILE: GetAllPageGroupMicroSummariesQueryHandler_ExecuteAsync.jpql | JpqlQuery
```sql
SELECT g.GroupName, g.PageGroupId, g.ParentGroupId FROM PageGroup g ORDER BY g.GroupName
```

FILE: GetAllPageGroupSummariesQueryHandler_ExecuteAsync.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetAllPageGroupSummariesQueryHandler_ExecuteAsync {
    public static Query GetAllPageGroupSummariesQueryHandler_ExecuteAsync(EntityManager em) {
        String sql = """
            SELECT g.*, c.*, (SELECT COUNT(*) FROM [{{schema}}].[PageGroupItem] i WHERE i.PageGroupId = g.PageGroupId) AS NumPages
            FROM [{{schema}}].[PageGroup] g
            INNER JOIN [{{schema}}].[User] c ON c.UserId = g.CreatorId
            ORDER BY g.GroupName
            """;
        return em.createNativeQuery(sql);
    }
}
```

FILE: GetAllPageGroupSummariesQueryHandler_ExecuteAsync.jpql | JpqlQuery
```sql
SELECT g, c, (SELECT COUNT(i) FROM PageGroupItem i WHERE i.PageGroupId = g.PageGroupId) FROM PageGroup g, User c WHERE g.CreatorId = c.UserId ORDER BY g.GroupName
```

FILE: GetAllPageGroupSummariesQueryHandler_ExecuteAsync.sql | SqlQuery
```sql
SELECT g.*, c.*, (SELECT COUNT(*) FROM [{{schema}}].[PageGroupItem] i WHERE i.PageGroupId = g.PageGroupId) AS NumPages
FROM [{{schema}}].[PageGroup] g
INNER JOIN [{{schema}}].[User] c ON c.UserId = g.CreatorId
ORDER BY g.GroupName
```

FILE: GetAllPageTemplateMicroSummariesQueryHandler_ExecuteAsync.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllPageTemplateMicroSummariesQueryHandler_ExecuteAsync {
    public static TypedQuery<PageTemplate> GetAllPageTemplateMicroSummariesQueryHandler_ExecuteAsync(EntityManager em) {
        String jpql = "SELECT p FROM PageTemplate p WHERE p.IsArchived = false ORDER BY p.FileName";
        return em.createQuery(jpql, PageTemplate.class);
    }
}
```

FILE: GetAllPageTemplateMicroSummariesQueryHandler_ExecuteAsync.jpql | JpqlQuery
```sql
SELECT p FROM PageTemplate p WHERE p.IsArchived = false ORDER BY p.FileName
```

FILE: GetPageAccessRuleSetDetailsByPageIdQueryHandler_ExecuteAsync.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageAccessRuleSetDetailsByPageIdQueryHandler_ExecuteAsync {
    public static TypedQuery<Page> GetPageAccessRuleSetDetailsByPageIdQueryHandler_ExecuteAsync(
        EntityManager em, int pageId) {
        String jpql = "SELECT p FROM Page p WHERE p.PageId = :pageId";
        TypedQuery<Page> query = em.createQuery(jpql, Page.class);
        query.setParameter("pageId", pageId);
        return query;
    }
}
```

FILE: GetPageAccessRuleSetDetailsByPageIdQueryHandler_ExecuteAsync.jpql | JpqlQuery
```sql
SELECT p FROM Page p WHERE p.PageId = :pageId
```

FILE: GetPageAccessRuleSetDetailsByPageIdQueryHandler_MapInheritedRules.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageAccessRuleSetDetailsByPageIdQueryHandler_MapInheritedRules {
    public static TypedQuery<PageDirectoryClosure> GetPageAccessRuleSetDetailsByPageIdQueryHandler_MapInheritedRules(
        EntityManager em, int pageDirectoryId) {
        String jpql = "SELECT d FROM PageDirectoryClosure d WHERE d.DescendantPageDirectoryId = :pageDirectoryId AND EXISTS (SELECT r FROM PageDirectoryAccessRule r WHERE r.PageDirectoryId = d.AncestorPageDirectoryId) ORDER BY d.Distance DESC";
        TypedQuery<PageDirectoryClosure> query = em.createQuery(jpql, PageDirectoryClosure.class);
        query.setParameter("pageDirectoryId", pageDirectoryId);
        return query;
    }
}
```

FILE: GetPageAccessRuleSetDetailsByPageIdQueryHandler_MapInheritedRules.jpql | JpqlQuery
```sql
SELECT d FROM PageDirectoryClosure d WHERE d.DescendantPageDirectoryId = :pageDirectoryId AND EXISTS (SELECT r FROM PageDirectoryAccessRule r WHERE r.PageDirectoryId = d.AncestorPageDirectoryId) ORDER BY d.Distance DESC
```

FILE: GetPageDetailsByIdQueryHandler_GetPageVersionByIdAsync.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageDetailsByIdQueryHandler_GetPageVersionByIdAsync {
    public static TypedQuery<PageVersion> GetPageDetailsByIdQueryHandler_GetPageVersionByIdAsync(
        EntityManager em, int id) {
        String jpql = "SELECT v FROM PageVersion v, PageTemplate t WHERE v.PageTemplateId = t.PageTemplateId AND t.IsArchived = false AND v.PageId = :id ORDER BY CASE WHEN v.WorkFlowStatusId = 1 THEN 1 ELSE 0 END DESC, CASE WHEN v.WorkFlowStatusId = 2 THEN 1 ELSE 0 END DESC, v.CreateDate DESC";
        TypedQuery<PageVersion> query = em.createQuery(jpql, PageVersion.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: GetPageDetailsByIdQueryHandler_GetPageVersionByIdAsync.jpql | JpqlQuery
```sql
SELECT v FROM PageVersion v, PageTemplate t WHERE v.PageTemplateId = t.PageTemplateId AND t.IsArchived = false AND v.PageId = :id ORDER BY CASE WHEN v.WorkFlowStatusId = 1 THEN 1 ELSE 0 END DESC, CASE WHEN v.WorkFlowStatusId = 2 THEN 1 ELSE 0 END DESC, v.CreateDate DESC
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler_ExecuteAsync.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler_ExecuteAsync {
    public static TypedQuery<PageDirectory> GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler_ExecuteAsync(
        EntityManager em, int pageDirectoryId) {
        String jpql = "SELECT d FROM PageDirectory d WHERE d.PageDirectoryId = :pageDirectoryId";
        TypedQuery<PageDirectory> query = em.createQuery(jpql, PageDirectory.class);
        query.setParameter("pageDirectoryId", pageDirectoryId);
        return query;
    }
}
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler_ExecuteAsync.jpql | JpqlQuery
```sql
SELECT d FROM PageDirectory d WHERE d.PageDirectoryId = :pageDirectoryId
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler_MapInheritedRules.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler_MapInheritedRules {
    public static TypedQuery<PageDirectoryClosure> GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler_MapInheritedRules(
        EntityManager em, int pageDirectoryId) {
        String jpql = "SELECT d FROM PageDirectoryClosure d WHERE d.DescendantPageDirectoryId = :pageDirectoryId AND d.AncestorPageDirectoryId <> d.DescendantPageDirectoryId AND EXISTS (SELECT r FROM PageDirectoryAccessRule r WHERE r.PageDirectoryId = d.AncestorPageDirectoryId) ORDER BY d.Distance DESC";
        TypedQuery<PageDirectoryClosure> query = em.createQuery(jpql, PageDirectoryClosure.class);
        query.setParameter("pageDirectoryId", pageDirectoryId);
        return query;
    }
}
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler_MapInheritedRules.jpql | JpqlQuery
```sql
SELECT d FROM PageDirectoryClosure d WHERE d.DescendantPageDirectoryId = :pageDirectoryId AND d.AncestorPageDirectoryId <> d.DescendantPageDirectoryId AND EXISTS (SELECT r FROM PageDirectoryAccessRule r WHERE r.PageDirectoryId = d.AncestorPageDirectoryId) ORDER BY d.Distance DESC
```

FILE: GetPageDirectoryEntityMicroSummariesByIdRangeQueryHandler_ExecuteAsync.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;
import java.util.Collection;

public class GetPageDirectoryEntityMicroSummariesByIdRangeQueryHandler_ExecuteAsync {
    public static Query GetPageDirectoryEntityMicroSummariesByIdRangeQueryHandler_ExecuteAsync(
        EntityManager em, Collection<Integer> pageDirectoryIds) {
        String jpql = "SELECT d.PageDirectoryId, COALESCE(d.Name, d.UrlPath) FROM PageDirectory d WHERE d.PageDirectoryId IN :pageDirectoryIds";
        Query query = em.createQuery(jpql);
        query.setParameter("pageDirectoryIds", pageDirectoryIds);
        return query;
    }
}
```

FILE: GetPageDirectoryEntityMicroSummariesByIdRangeQueryHandler_ExecuteAsync.jpql | JpqlQuery
```sql
SELECT d.PageDirectoryId, COALESCE(d.Name, d.UrlPath) FROM PageDirectory d WHERE d.PageDirectoryId IN :pageDirectoryIds
```

FILE: GetPageDirectoryTreeQueryHandler_ExecuteAsync.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageDirectoryTreeQueryHandler_ExecuteAsync {
    public static Query GetPageDirectoryTreeQueryHandler_ExecuteAsync(EntityManager em) {
        String sql = """
            SELECT d.*, c.*, (SELECT COUNT(*) FROM [{{schema}}].[Page] p WHERE p.PageDirectoryId = d.PageDirectoryId) AS NumPages
            FROM [{{schema}}].[PageDirectory] d
            INNER JOIN [{{schema}}].[User] c ON c.UserId = d.CreatorId
            """;
        return em.createNativeQuery(sql);
    }
}
```

FILE: GetPageDirectoryTreeQueryHandler_ExecuteAsync.jpql | JpqlQuery
```sql
SELECT d, c, (SELECT COUNT(p) FROM Page p WHERE p.PageDirectoryId = d.PageDirectoryId) FROM PageDirectory d, User c WHERE d.CreatorId = c.UserId
```

FILE: GetPageDirectoryTreeQueryHandler_ExecuteAsync.sql | SqlQuery
```sql
SELECT d.*, c.*, (SELECT COUNT(*) FROM [{{schema}}].[Page] p WHERE p.PageDirectoryId = d.PageDirectoryId) AS NumPages
FROM [{{schema}}].[PageDirectory] d
INNER JOIN [{{schema}}].[User] c ON c.UserId = d.CreatorId
```

FILE: GetPageRegionDetailsByPageVersionIdQueryHandler_GetPageVersionBlocksAsync.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageRegionDetailsByPageVersionIdQueryHandler_GetPageVersionBlocksAsync {
    public static TypedQuery<PageVersionBlock> GetPageRegionDetailsByPageVersionIdQueryHandler_GetPageVersionBlocksAsync(
        EntityManager em, int pageVersionId) {
        String jpql = "SELECT b FROM PageVersionBlock b, PageBlockType t WHERE b.PageBlockTypeId = t.PageBlockTypeId AND t.IsArchived = false AND b.PageVersionId = :pageVersionId";
        TypedQuery<PageVersionBlock> query = em.createQuery(jpql, PageVersionBlock.class);
        query.setParameter("pageVersionId", pageVersionId);
        return query;
    }
}
```

FILE: GetPageRegionDetailsByPageVersionIdQueryHandler_GetPageVersionBlocksAsync.jpql | JpqlQuery
```sql
SELECT b FROM PageVersionBlock b, PageBlockType t WHERE b.PageBlockTypeId = t.PageBlockTypeId AND t.IsArchived = false AND b.PageVersionId = :pageVersionId
```

FILE: GetPageRenderDetailsByIdQueryHandler_QueryPageAsync.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageRenderDetailsByIdQueryHandler_QueryPageAsync {
    public static TypedQuery<PageVersion> GetPageRenderDetailsByIdQueryHandler_QueryPageAsync(
        EntityManager em, int pageId, int pageVersionId) {
        String jpql = "SELECT v FROM PageVersion v, PageTemplate t WHERE v.PageTemplateId = t.PageTemplateId AND t.IsArchived = false AND v.PageId = :pageId AND v.PageVersionId = :pageVersionId";
        TypedQuery<PageVersion> query = em.createQuery(jpql, PageVersion.class);
        query.setParameter("pageId", pageId);
        query.setParameter("pageVersionId", pageVersionId);
        return query;
    }
}
```

FILE: GetPageRenderDetailsByIdQueryHandler_QueryPageAsync.jpql | JpqlQuery
```sql
SELECT v FROM PageVersion v, PageTemplate t WHERE v.PageTemplateId = t.PageTemplateId AND t.IsArchived = false AND v.PageId = :pageId AND v.PageVersionId = :pageVersionId
```

FILE: GetPageRenderDetailsByIdQueryHandler_GetPageBlocksAsync.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageRenderDetailsByIdQueryHandler_GetPageBlocksAsync {
    public static TypedQuery<PageVersionBlock> GetPageRenderDetailsByIdQueryHandler_GetPageBlocksAsync(
        EntityManager em, int pageVersionId) {
        String jpql = "SELECT b FROM PageVersionBlock b, PageBlockType t WHERE b.PageBlockTypeId = t.PageBlockTypeId AND t.IsArchived = false AND b.PageVersionId = :pageVersionId";
        TypedQuery<PageVersionBlock> query = em.createQuery(jpql, PageVersionBlock.class);
        query.setParameter("pageVersionId", pageVersionId);
        return query;
    }
}
```

FILE: GetPageRenderDetailsByIdQueryHandler_GetPageBlocksAsync.jpql | JpqlQuery
```sql
SELECT b FROM PageVersionBlock b, PageBlockType t WHERE b.PageBlockTypeId = t.PageBlockTypeId AND t.IsArchived = false AND b.PageVersionId = :pageVersionId
```

FILE: GetPageRenderDetailsByIdRangeQueryHandler_GetPageBlocksAsync.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
import java.util.Collection;

public class GetPageRenderDetailsByIdRangeQueryHandler_GetPageBlocksAsync {
    public static TypedQuery<PageVersionBlock> GetPageRenderDetailsByIdRangeQueryHandler_GetPageBlocksAsync(
        EntityManager em, Collection<Integer> versionIds) {
        String jpql = "SELECT b FROM PageVersionBlock b, PageBlockType t WHERE b.PageBlockTypeId = t.PageBlockTypeId AND t.IsArchived = false AND b.PageVersionId IN :versionIds";
        TypedQuery<PageVersionBlock> query = em.createQuery(jpql, PageVersionBlock.class);
        query.setParameter("versionIds", versionIds);
        return query;
    }
}
```

FILE: GetPageRenderDetailsByIdRangeQueryHandler_GetPageBlocksAsync.jpql | JpqlQuery
```sql
SELECT b FROM PageVersionBlock b, PageBlockType t WHERE b.PageBlockTypeId = t.PageBlockTypeId AND t.IsArchived = false AND b.PageVersionId IN :versionIds
```

FILE: GetPageRenderSummaryByIdQueryHandler_QueryPageAsync.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageRenderSummaryByIdQueryHandler_QueryPageAsync {
    public static TypedQuery<PageVersion> GetPageRenderSummaryByIdQueryHandler_QueryPageAsync(
        EntityManager em, int pageId, int pageVersionId) {
        String jpql = "SELECT v FROM PageVersion v, PageTemplate t WHERE v.PageTemplateId = t.PageTemplateId AND t.IsArchived = false AND v.PageId = :pageId AND v.PageVersionId = :pageVersionId";
        TypedQuery<PageVersion> query = em.createQuery(jpql, PageVersion.class);
        query.setParameter("pageId", pageId);
        query.setParameter("pageVersionId", pageVersionId);
        return query;
    }
}
```

FILE: GetPageRenderSummaryByIdQueryHandler_QueryPageAsync.jpql | JpqlQuery
```sql
SELECT v FROM PageVersion v, PageTemplate t WHERE v.PageTemplateId = t.PageTemplateId AND t.IsArchived = false AND v.PageId = :pageId AND v.PageVersionId = :pageVersionId
```

FILE: GetPageRouteLookupQueryHandler_GetPagesAsync.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageRouteLookupQueryHandler_GetPagesAsync {
    public static TypedQuery<Page> GetPageRouteLookupQueryHandler_GetPagesAsync(EntityManager em) {
        String jpql = "SELECT p FROM Page p";
        return em.createQuery(jpql, Page.class);
    }
}
```

FILE: GetPageRouteLookupQueryHandler_GetPagesAsync.jpql | JpqlQuery
```sql
SELECT p FROM Page p
```

FILE: GetPageRouteLookupQueryHandler_GetPageVersionsAsync.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageRouteLookupQueryHandler_GetPageVersionsAsync {
    public static Query GetPageRouteLookupQueryHandler_GetPageVersionsAsync(EntityManager em) {
        String jpql = "SELECT v.PageId, v.PageVersionId, v.Title, v.WorkFlowStatusId, v.CreateDate, v.ExcludeFromSitemap, v.PageTemplateId FROM PageVersion v, PageTemplate t WHERE v.PageTemplateId = t.PageTemplateId AND t.IsArchived = false";
        return em.createQuery(jpql);
    }
}
```

FILE: GetPageRouteLookupQueryHandler_GetPageVersionsAsync.jpql | JpqlQuery
```sql
SELECT v.PageId, v.PageVersionId, v.Title, v.WorkFlowStatusId, v.CreateDate, v.ExcludeFromSitemap, v.PageTemplateId FROM PageVersion v, PageTemplate t WHERE v.PageTemplateId = t.PageTemplateId AND t.IsArchived = false
```

FILE: GetPageRouteLookupQueryHandler_GetPageTemplatesAsync.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageRouteLookupQueryHandler_GetPageTemplatesAsync {
    public static Query GetPageRouteLookupQueryHandler_GetPageTemplatesAsync(EntityManager em) {
        String sql = """
            SELECT t.PageTemplateId,
                   CASE WHEN EXISTS (SELECT 1 FROM [{{schema}}].[PageTemplateRegion] r WHERE r.PageTemplateId = t.PageTemplateId AND r.IsCustomEntityRegion = 0) THEN 1 ELSE 0 END AS HasPageRegions,
                   CASE WHEN EXISTS (SELECT 1 FROM [{{schema}}].[PageTemplateRegion] r WHERE r.PageTemplateId = t.PageTemplateId AND r.IsCustomEntityRegion = 1) THEN 1 ELSE 0 END AS HasCustomEntityRegions
            FROM [{{schema}}].[PageTemplate] t
            WHERE t.IsArchived = 0
            """;
        return em.createNativeQuery(sql);
    }
}
```

FILE: GetPageRouteLookupQueryHandler_GetPageTemplatesAsync.jpql | JpqlQuery
```sql
SELECT t.PageTemplateId, CASE WHEN (SELECT COUNT(r) FROM PageTemplateRegion r WHERE r.PageTemplateId = t.PageTemplateId AND r.IsCustomEntityRegion = false) > 0 THEN true ELSE false END, CASE WHEN (SELECT COUNT(r) FROM PageTemplateRegion r WHERE r.PageTemplateId = t.PageTemplateId AND r.IsCustomEntityRegion = true) > 0 THEN true ELSE false END FROM PageTemplate t WHERE t.IsArchived = false
```

FILE: GetPageRouteLookupQueryHandler_GetPageTemplatesAsync.sql | SqlQuery
```sql
SELECT t.PageTemplateId,
       CASE WHEN EXISTS (SELECT 1 FROM [{{schema}}].[PageTemplateRegion] r WHERE r.PageTemplateId = t.PageTemplateId AND r.IsCustomEntityRegion = 0) THEN 1 ELSE 0 END AS HasPageRegions,
       CASE WHEN EXISTS (SELECT 1 FROM [{{schema}}].[PageTemplateRegion] r WHERE r.PageTemplateId = t.PageTemplateId AND r.IsCustomEntityRegion = 1) THEN 1 ELSE 0 END AS HasCustomEntityRegions
FROM [{{schema}}].[PageTemplate] t
WHERE t.IsArchived = 0
```

FILE: GetPageRouteLookupQueryHandler_GetAccessRulesAsync.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageRouteLookupQueryHandler_GetAccessRulesAsync {
    public static TypedQuery<PageAccessRule> GetPageRouteLookupQueryHandler_GetAccessRulesAsync(EntityManager em) {
        String jpql = "SELECT r FROM PageAccessRule r ORDER BY r.UserAreaCode, r.RoleId";
        return em.createQuery(jpql, PageAccessRule.class);
    }
}
```

FILE: GetPageRouteLookupQueryHandler_GetAccessRulesAsync.jpql | JpqlQuery
```sql
SELECT r FROM PageAccessRule r ORDER BY r.UserAreaCode, r.RoleId
```

FILE: GetPageSummariesByIdRangeQueryHandler_QueryPages.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
import java.util.Collection;

public class GetPageSummariesByIdRangeQueryHandler_QueryPages {
    public static TypedQuery<Page> GetPageSummariesByIdRangeQueryHandler_QueryPages(
        EntityManager em, Collection<Integer> pageIds) {
        String jpql = "SELECT p FROM Page p, PagePublishStatusQuery q, PageVersion v, PageTemplate t WHERE q.PageId = p.PageId AND q.PageVersionId = v.PageVersionId AND v.PageTemplateId = t.PageTemplateId AND q.PublishStatusQueryId = 1 AND t.IsArchived = false AND q.PageId IN :pageIds";
        TypedQuery<Page> query = em.createQuery(jpql, Page.class);
        query.setParameter("pageIds", pageIds);
        return query;
    }
}
```

FILE: GetPageSummariesByIdRangeQueryHandler_QueryPages.jpql | JpqlQuery
```sql
SELECT p FROM Page p, PagePublishStatusQuery q, PageVersion v, PageTemplate t WHERE q.PageId = p.PageId AND q.PageVersionId = v.PageVersionId AND v.PageTemplateId = t.PageTemplateId AND q.PublishStatusQueryId = 1 AND t.IsArchived = false AND q.PageId IN :pageIds
```

FILE: GetPageTemplateDetailsByIdQueryHandler_ExecuteAsync.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageTemplateDetailsByIdQueryHandler_ExecuteAsync {
    public static TypedQuery<PageTemplate> GetPageTemplateDetailsByIdQueryHandler_ExecuteAsync(
        EntityManager em, int pageTemplateId) {
        String jpql = "SELECT t FROM PageTemplate t WHERE t.PageTemplateId = :pageTemplateId";
        TypedQuery<PageTemplate> query = em.createQuery(jpql, PageTemplate.class);
        query.setParameter("pageTemplateId", pageTemplateId);
        return query;
    }
}
```

FILE: GetPageTemplateDetailsByIdQueryHandler_ExecuteAsync.jpql | JpqlQuery
```sql
SELECT t FROM PageTemplate t WHERE t.PageTemplateId = :pageTemplateId
```

FILE: GetPageVersionBlockEntityMicroSummariesByIdRangeQueryHandler_ExecuteAsync.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;
import java.util.Collection;

public class GetPageVersionBlockEntityMicroSummariesByIdRangeQueryHandler_ExecuteAsync {
    public static Query GetPageVersionBlockEntityMicroSummariesByIdRangeQueryHandler_ExecuteAsync(
        EntityManager em, Collection<Integer> pageVersionBlockIds) {
        String sql = """
            SELECT b.PageVersionBlockId,
                   v.PageId,
                   v.Title,
                   CASE WHEN NOT EXISTS (SELECT 1 FROM [{{schema}}].[PagePublishStatusQuery] q WHERE q.PageVersionId = v.PageVersionId) THEN 1 ELSE 0 END AS IsPreviousVersion
            FROM [{{schema}}].[PageVersionBlock] b
            INNER JOIN [{{schema}}].[PageVersion] v ON v.PageVersionId = b.PageVersionId
            INNER JOIN [{{schema}}].[PageBlockType] t ON t.PageBlockTypeId = b.PageBlockTypeId
            WHERE t.IsArchived = 0 AND b.PageVersionBlockId IN :pageVersionBlockIds
            """;
        Query query = em.createNativeQuery(sql);
        query.setParameter("pageVersionBlockIds", pageVersionBlockIds);
        return query;
    }
}
```

FILE: GetPageVersionBlockEntityMicroSummariesByIdRangeQueryHandler_ExecuteAsync.jpql | JpqlQuery
```sql
SELECT b.PageVersionBlockId, v.PageId, v.Title, CASE WHEN (SELECT COUNT(q) FROM PagePublishStatusQuery q WHERE q.PageVersionId = v.PageVersionId) = 0 THEN true ELSE false END FROM PageVersionBlock b, PageVersion v, PageBlockType t WHERE b.PageVersionId = v.PageVersionId AND b.PageBlockTypeId = t.PageBlockTypeId AND t.IsArchived = false AND b.PageVersionBlockId IN :pageVersionBlockIds
```

FILE: GetPageVersionBlockEntityMicroSummariesByIdRangeQueryHandler_ExecuteAsync.sql | SqlQuery
```sql
SELECT b.PageVersionBlockId,
       v.PageId,
       v.Title,
       CASE WHEN NOT EXISTS (SELECT 1 FROM [{{schema}}].[PagePublishStatusQuery] q WHERE q.PageVersionId = v.PageVersionId) THEN 1 ELSE 0 END AS IsPreviousVersion
FROM [{{schema}}].[PageVersionBlock] b
INNER JOIN [{{schema}}].[PageVersion] v ON v.PageVersionId = b.PageVersionId
INNER JOIN [{{schema}}].[PageBlockType] t ON t.PageBlockTypeId = b.PageBlockTypeId
WHERE t.IsArchived = 0 AND b.PageVersionBlockId IN :pageVersionBlockIds
```

FILE: GetPageVersionBlockRenderDetailsByIdQueryHandler_QueryBlock.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageVersionBlockRenderDetailsByIdQueryHandler_QueryBlock {
    public static TypedQuery<PageVersionBlock> GetPageVersionBlockRenderDetailsByIdQueryHandler_QueryBlock(
        EntityManager em, int pageVersionBlockId) {
        String jpql = "SELECT b FROM PageVersionBlock b, PageBlockType t WHERE b.PageBlockTypeId = t.PageBlockTypeId AND t.IsArchived = false AND b.PageVersionBlockId = :pageVersionBlockId";
        TypedQuery<PageVersionBlock> query = em.createQuery(jpql, PageVersionBlock.class);
        query.setParameter("pageVersionBlockId", pageVersionBlockId);
        return query;
    }
}
```

FILE: GetPageVersionBlockRenderDetailsByIdQueryHandler_QueryBlock.jpql | JpqlQuery
```sql
SELECT b FROM PageVersionBlock b, PageBlockType t WHERE b.PageBlockTypeId = t.PageBlockTypeId AND t.IsArchived = false AND b.PageVersionBlockId = :pageVersionBlockId
```

FILE: GetPageVersionBlockRenderDetailsByIdQueryHandler_GetOrderedBlockIds.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageVersionBlockRenderDetailsByIdQueryHandler_GetOrderedBlockIds {
    public static Query GetPageVersionBlockRenderDetailsByIdQueryHandler_GetOrderedBlockIds(
        EntityManager em, int pageVersionId, int pageTemplateRegionId) {
        String jpql = "SELECT b.PageVersionBlockId FROM PageVersionBlock b, PageBlockType t WHERE b.PageBlockTypeId = t.PageBlockTypeId AND t.IsArchived = false AND b.PageVersionId = :pageVersionId AND b.PageTemplateRegionId = :pageTemplateRegionId ORDER BY b.Ordering";
        Query query = em.createQuery(jpql);
        query.setParameter("pageVersionId", pageVersionId);
        query.setParameter("pageTemplateRegionId", pageTemplateRegionId);
        return query;
    }
}
```

FILE: GetPageVersionBlockRenderDetailsByIdQueryHandler_GetOrderedBlockIds.jpql | JpqlQuery
```sql
SELECT b.PageVersionBlockId FROM PageVersionBlock b, PageBlockType t WHERE b.PageBlockTypeId = t.PageBlockTypeId AND t.IsArchived = false AND b.PageVersionId = :pageVersionId AND b.PageTemplateRegionId = :pageTemplateRegionId ORDER BY b.Ordering
```

FILE: GetPageVersionEntityMicroSummariesByIdRangeQueryHandler_ExecuteAsync.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;
import java.util.Collection;

public class GetPageVersionEntityMicroSummariesByIdRangeQueryHandler_ExecuteAsync {
    public static Query GetPageVersionEntityMicroSummariesByIdRangeQueryHandler_ExecuteAsync(
        EntityManager em, Collection<Integer> pageVersionIds) {
        String sql = """
            SELECT v.PageVersionId,
                   v.PageId,
                   v.Title,
                   CASE WHEN NOT EXISTS (SELECT 1 FROM [{{schema}}].[PagePublishStatusQuery] q WHERE q.PageVersionId = v.PageVersionId) THEN 1 ELSE 0 END AS IsPreviousVersion
            FROM [{{schema}}].[PageVersion] v
            WHERE v.PageVersionId IN :pageVersionIds
            """;
        Query query = em.createNativeQuery(sql);
        query.setParameter("pageVersionIds", pageVersionIds);
        return query;
    }
}
```

FILE: GetPageVersionEntityMicroSummariesByIdRangeQueryHandler_ExecuteAsync.jpql | JpqlQuery
```sql
SELECT v.PageVersionId, v.PageId, v.Title, CASE WHEN (SELECT COUNT(q) FROM PagePublishStatusQuery q WHERE q.PageVersionId = v.PageVersionId) = 0 THEN true ELSE false END FROM PageVersion v WHERE v.PageVersionId IN :pageVersionIds
```

FILE: GetPageVersionEntityMicroSummariesByIdRangeQueryHandler_ExecuteAsync.sql | SqlQuery
```sql
SELECT v.PageVersionId,
       v.PageId,
       v.Title,
       CASE WHEN NOT EXISTS (SELECT 1 FROM [{{schema}}].[PagePublishStatusQuery] q WHERE q.PageVersionId = v.PageVersionId) THEN 1 ELSE 0 END AS IsPreviousVersion
FROM [{{schema}}].[PageVersion] v
WHERE v.PageVersionId IN :pageVersionIds
```

FILE: GetPageVersionSummariesByPageIdQueryHandler_Query.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageVersionSummariesByPageIdQueryHandler_Query {
    public static TypedQuery<PageVersion> GetPageVersionSummariesByPageIdQueryHandler_Query(
        EntityManager em, int id) {
        String jpql = "SELECT v FROM PageVersion v, PageTemplate t WHERE v.PageTemplateId = t.PageTemplateId AND t.IsArchived = false AND v.PageId = :id ORDER BY CASE WHEN v.WorkFlowStatusId = 1 THEN 1 ELSE 0 END DESC, v.CreateDate DESC";
        TypedQuery<PageVersion> query = em.createQuery(jpql, PageVersion.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: GetPageVersionSummariesByPageIdQueryHandler_Query.jpql | JpqlQuery
```sql
SELECT v FROM PageVersion v, PageTemplate t WHERE v.PageTemplateId = t.PageTemplateId AND t.IsArchived = false AND v.PageId = :id ORDER BY CASE WHEN v.WorkFlowStatusId = 1 THEN 1 ELSE 0 END DESC, v.CreateDate DESC
```

FILE: GetRoleDetailsByRoleCodeQueryHandler_GetRoleCodesAsync.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetRoleDetailsByRoleCodeQueryHandler_GetRoleCodesAsync {
    public static Query GetRoleDetailsByRoleCodeQueryHandler_GetRoleCodesAsync(EntityManager em) {
        String jpql = "SELECT r.RoleCode, r.RoleId FROM Role r WHERE r.RoleCode IS NOT NULL";
        return em.createQuery(jpql);
    }
}
```

FILE: GetRoleDetailsByRoleCodeQueryHandler_GetRoleCodesAsync.jpql | JpqlQuery
```sql
SELECT r.RoleCode, r.RoleId FROM Role r WHERE r.RoleCode IS NOT NULL
```

FILE: GetUpdateCurrentUserCommandByIdQueryHandler_ExecuteAsync.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetUpdateCurrentUserCommandByIdQueryHandler_ExecuteAsync {
    public static Query GetUpdateCurrentUserCommandByIdQueryHandler_ExecuteAsync(
        EntityManager em, int userId) {
        String jpql = "SELECT u.Email, u.FirstName, u.LastName FROM User u WHERE u.IsSystemAccount = false AND u.DeletedDate IS NULL AND u.DeactivatedDate IS NULL AND u.UserId = :userId";
        Query query = em.createQuery(jpql);
        query.setParameter("userId", userId);
        return query;
    }
}
```

FILE: GetUpdateCurrentUserCommandByIdQueryHandler_ExecuteAsync.jpql | JpqlQuery
```sql
SELECT u.Email, u.FirstName, u.LastName FROM User u WHERE u.IsSystemAccount = false AND u.DeletedDate IS NULL AND u.DeactivatedDate IS NULL AND u.UserId = :userId
```

FILE: GetUpdatePageAccessRuleSetCommandByIdQueryHandler_ExecuteAsync.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUpdatePageAccessRuleSetCommandByIdQueryHandler_ExecuteAsync {
    public static TypedQuery<Page> GetUpdatePageAccessRuleSetCommandByIdQueryHandler_ExecuteAsync(
        EntityManager em, int id) {
        String jpql = "SELECT p FROM Page p WHERE p.PageId = :id";
        TypedQuery<Page> query = em.createQuery(jpql, Page.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: GetUpdatePageAccessRuleSetCommandByIdQueryHandler_ExecuteAsync.jpql | JpqlQuery
```sql
SELECT p FROM Page p WHERE p.PageId = :id
```

FILE: GetUpdatePageCommandByIdQueryHandler_ExecuteAsync.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUpdatePageCommandByIdQueryHandler_ExecuteAsync {
    public static TypedQuery<Page> GetUpdatePageCommandByIdQueryHandler_ExecuteAsync(
        EntityManager em, int id) {
        String jpql = "SELECT p FROM Page p WHERE p.PageId = :id";
        TypedQuery<Page> query = em.createQuery(jpql, Page.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: GetUpdatePageCommandByIdQueryHandler_ExecuteAsync.jpql | JpqlQuery
```sql
SELECT p FROM Page p WHERE p.PageId = :id
```

FILE: GetUpdatePageDirectoryAccessRuleSetCommandByIdQueryHandler_ExecuteAsync.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUpdatePageDirectoryAccessRuleSetCommandByIdQueryHandler_ExecuteAsync {
    public static TypedQuery<PageDirectory> GetUpdatePageDirectoryAccessRuleSetCommandByIdQueryHandler_ExecuteAsync(
        EntityManager em, int id) {
        String jpql = "SELECT d FROM PageDirectory d WHERE d.PageDirectoryId = :id";
        TypedQuery<PageDirectory> query = em.createQuery(jpql, PageDirectory.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: GetUpdatePageDirectoryAccessRuleSetCommandByIdQueryHandler_ExecuteAsync.jpql | JpqlQuery
```sql
SELECT d FROM PageDirectory d WHERE d.PageDirectoryId = :id
```

FILE: GetUpdatePageDirectoryCommandByIdQueryHandler_ExecuteAsync.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUpdatePageDirectoryCommandByIdQueryHandler_ExecuteAsync {
    public static TypedQuery<PageDirectory> GetUpdatePageDirectoryCommandByIdQueryHandler_ExecuteAsync(
        EntityManager em, int id) {
        String jpql = "SELECT d FROM PageDirectory d WHERE d.PageDirectoryId = :id";
        TypedQuery<PageDirectory> query = em.createQuery(jpql, PageDirectory.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: GetUpdatePageDirectoryCommandByIdQueryHandler_ExecuteAsync.jpql | JpqlQuery
```sql
SELECT d FROM PageDirectory d WHERE d.PageDirectoryId = :id
```

FILE: GetUpdatePageDraftVersionCommandByIdQueryHandler_ExecuteAsync.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetUpdatePageDraftVersionCommandByIdQueryHandler_ExecuteAsync {
    public static Query GetUpdatePageDraftVersionCommandByIdQueryHandler_ExecuteAsync(
        EntityManager em, int id) {
        String jpql = "SELECT v.MetaDescription, v.OpenGraphDescription, v.OpenGraphImageId, v.OpenGraphTitle, v.PageId, CASE WHEN v.ExcludeFromSitemap = true THEN false ELSE true END, v.Title FROM PageVersion v, PageTemplate t WHERE v.PageTemplateId = t.PageTemplateId AND t.IsArchived = false AND v.PageId = :id AND v.WorkFlowStatusId = 1";
        Query query = em.createQuery(jpql);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: GetUpdatePageDraftVersionCommandByIdQueryHandler_ExecuteAsync.jpql | JpqlQuery
```sql
SELECT v.MetaDescription, v.OpenGraphDescription, v.OpenGraphImageId, v.OpenGraphTitle, v.PageId, CASE WHEN v.ExcludeFromSitemap = true THEN false ELSE true END, v.Title FROM PageVersion v, PageTemplate t WHERE v.PageTemplateId = t.PageTemplateId AND t.IsArchived = false AND v.PageId = :id AND v.WorkFlowStatusId = 1
```

FILE: GetUpdatePageVersionBlockCommandByIdQueryHandler_ExecuteAsync.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetUpdatePageVersionBlockCommandByIdQueryHandler_ExecuteAsync {
    public static Query GetUpdatePageVersionBlockCommandByIdQueryHandler_ExecuteAsync(
        EntityManager em, int id) {
        String jpql = "SELECT b, t.FileName FROM PageVersionBlock b, PageBlockType t WHERE b.PageBlockTypeId = t.PageBlockTypeId AND b.PageVersionBlockId = :id";
        Query query = em.createQuery(jpql);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: GetUpdatePageVersionBlockCommandByIdQueryHandler_ExecuteAsync.jpql | JpqlQuery
```sql
SELECT b, t.FileName FROM PageVersionBlock b, PageBlockType t WHERE b.PageBlockTypeId = t.PageBlockTypeId AND b.PageVersionBlockId = :id
```

FILE: GetUpdateUserCommandByIdQueryHandler_ExecuteAsync.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUpdateUserCommandByIdQueryHandler_ExecuteAsync {
    public static TypedQuery<User> GetUpdateUserCommandByIdQueryHandler_ExecuteAsync(
        EntityManager em, int id) {
        String jpql = "SELECT u FROM User u WHERE u.DeletedDate IS NULL AND u.IsSystemAccount = false AND u.UserId = :id";
        TypedQuery<User> query = em.createQuery(jpql, User.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: GetUpdateUserCommandByIdQueryHandler_ExecuteAsync.jpql | JpqlQuery
```sql
SELECT u FROM User u WHERE u.DeletedDate IS NULL AND u.IsSystemAccount = false AND u.UserId = :id
```

FILE: GetUserDetailsByIdQueryHandler_ExecuteAsync.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserDetailsByIdQueryHandler_ExecuteAsync {
    public static TypedQuery<User> GetUserDetailsByIdQueryHandler_ExecuteAsync(
        EntityManager em, int userId) {
        String jpql = "SELECT u FROM User u WHERE u.UserId = :userId";
        TypedQuery<User> query = em.createQuery(jpql, User.class);
        query.setParameter("userId", userId);
        return query;
    }
}
```

FILE: GetUserDetailsByIdQueryHandler_ExecuteAsync.jpql | JpqlQuery
```sql
SELECT u FROM User u WHERE u.UserId = :userId
```

FILE: GetUserMicroSummaryByEmailQueryHandler_ExecuteAsync.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserMicroSummaryByEmailQueryHandler_ExecuteAsync {
    public static TypedQuery<User> GetUserMicroSummaryByEmailQueryHandler_ExecuteAsync(
        EntityManager em, String userAreaCode, String email) {
        String jpql = "SELECT u FROM User u WHERE u.UserAreaCode = :userAreaCode AND u.Email = :email";
        TypedQuery<User> query = em.createQuery(jpql, User.class);
        query.setParameter("userAreaCode", userAreaCode);
        query.setParameter("email", email);
        return query;
    }
}
```

FILE: GetUserMicroSummaryByEmailQueryHandler_ExecuteAsync.jpql | JpqlQuery
```sql
SELECT u FROM User u WHERE u.UserAreaCode = :userAreaCode AND u.Email = :email
```

FILE: GetUserMicroSummaryByIdQueryHandler_Query.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserMicroSummaryByIdQueryHandler_Query {
    public static TypedQuery<User> GetUserMicroSummaryByIdQueryHandler_Query(
        EntityManager em, int userId) {
        String jpql = "SELECT u FROM User u WHERE u.UserId = :userId";
        TypedQuery<User> query = em.createQuery(jpql, User.class);
        query.setParameter("userId", userId);
        return query;
    }
}
```

FILE: GetUserMicroSummaryByIdQueryHandler_Query.jpql | JpqlQuery
```sql
SELECT u FROM User u WHERE u.UserId = :userId
```

FILE: GetUserMicroSummaryByUsernameQueryHandler_ExecuteAsync.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserMicroSummaryByUsernameQueryHandler_ExecuteAsync {
    public static TypedQuery<User> GetUserMicroSummaryByUsernameQueryHandler_ExecuteAsync(
        EntityManager em, String userAreaCode, String uniqueUsername) {
        String jpql = "SELECT u FROM User u WHERE u.UserAreaCode = :userAreaCode AND u.UniqueUsername = :uniqueUsername";
        TypedQuery<User> query = em.createQuery(jpql, User.class);
        query.setParameter("userAreaCode", userAreaCode);
        query.setParameter("uniqueUsername", uniqueUsername);
        return query;
    }
}
```

FILE: GetUserMicroSummaryByUsernameQueryHandler_ExecuteAsync.jpql | JpqlQuery
```sql
SELECT u FROM User u WHERE u.UserAreaCode = :userAreaCode AND u.UniqueUsername = :uniqueUsername
```

FILE: GetUserSummaryByIdQueryHandler_ExecuteAsync.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserSummaryByIdQueryHandler_ExecuteAsync {
    public static TypedQuery<User> GetUserSummaryByIdQueryHandler_ExecuteAsync(
        EntityManager em, int userId) {
        String jpql = "SELECT u FROM User u WHERE u.UserId = :userId";
        TypedQuery<User> query = em.createQuery(jpql, User.class);
        query.setParameter("userId", userId);
        return query;
    }
}
```

FILE: GetUserSummaryByIdQueryHandler_ExecuteAsync.jpql | JpqlQuery
```sql
SELECT u FROM User u WHERE u.UserId = :userId
```

FILE: ValidateUserAccountVerificationByEmailQueryHandler_RunAdditionalValidationAsync.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class ValidateUserAccountVerificationByEmailQueryHandler_RunAdditionalValidationAsync {
    public static Query ValidateUserAccountVerificationByEmailQueryHandler_RunAdditionalValidationAsync(
        EntityManager em, int userId) {
        String jpql = "SELECT u.Email FROM User u WHERE u.UserId = :userId";
        Query query = em.createQuery(jpql);
        query.setParameter("userId", userId);
        return query;
    }
}
```

FILE: ValidateUserAccountVerificationByEmailQueryHandler_RunAdditionalValidationAsync.jpql | JpqlQuery
```sql
SELECT u.Email FROM User u WHERE u.UserId = :userId
```

REPORT:
```json
{
  "model": "OpenAI GPT-5.2",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The input namespace Cofoundry.Domain.Data was used as the common package for all entity and query classes.",
    "Only executable, uncommented database-access expressions in the input were translated; commented-out or omitted expressions and non-database repository calls were not invented.",
    "Navigation properties and Include/ThenInclude calls were omitted from entity mappings because their row-selection effect was preserved by querying the corresponding foreign-key tables explicitly; non-database DTO constants were omitted from projections.",
    "Captured scalar query values such as query.PageId, query.UserId, query.PageIds and local variables were exposed as method parameters.",
    "Cofoundry enum numeric values were assumed as WorkFlowStatus.Draft = 1, WorkFlowStatus.Published = 2, and PublishStatusQuery.Latest = 1; these values are used in JPQL predicates and ordering.",
    "Complex projections that require correlated counts, EXISTS checks or outer-preserving counts were implemented as native SQL Server queries, with the SQL statement also supplied as a SqlQuery file and an equivalent JPQL representation supplied as the JpqlQuery file.",
    "The reserved table name User is quoted in the entity mapping and bracketed in native SQL.",
    "No relationship mappings were added to entities; cross-entity JPQL queries use explicit joins in the FROM/WHERE clauses.",
    "Composite primary keys use nested public static Id classes referenced by @IdClass."
  ]
}
```