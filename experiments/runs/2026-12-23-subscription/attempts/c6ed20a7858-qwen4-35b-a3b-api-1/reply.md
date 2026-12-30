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

/**
 * A domain used as part of an email address i.e. the part after the '@'.
 */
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

/**
 * Represents an image file that has been uploaded to the CMS.
 */
@Entity
@Table(name = "ImageAsset", schema = "{{schema}}")
public class ImageAsset {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "ImageAssetId")
    private Integer ImageAssetId;

    @Column(name = "FileName", nullable = false, length = 130)
    private String FileName;

    @Column(name = "FileNameOnDisk", nullable = false, length = 50)
    private String FileNameOnDisk;

    @Column(name = "FileExtension", nullable = false, length = 30)
    private String FileExtension;

    @Column(name = "VerificationToken", nullable = false, length = 6)
    private String VerificationToken;

    @Column(name = "WidthInPixels", nullable = false)
    private Integer WidthInPixels;

    @Column(name = "HeightInPixels", nullable = false)
    private Integer HeightInPixels;

    @Column(name = "ImageCropAnchorLocationId")
    private Integer DefaultAnchorLocation;

    @Column(name = "Title", nullable = false, length = 130)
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

    @ManyToOne
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;

    @ManyToOne
    @JoinColumn(name = "UpdaterId", insertable = false, updatable = false)
    private User Updater;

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

    public String getFileNameOnDisk() {
        return FileNameOnDisk;
    }

    public void setFileNameOnDisk(String value) {
        FileNameOnDisk = value;
    }

    public String getFileExtension() {
        return FileExtension;
    }

    public void setFileExtension(String value) {
        FileExtension = value;
    }

    public String getVerificationToken() {
        return VerificationToken;
    }

    public void setVerificationToken(String value) {
        VerificationToken = value;
    }

    public Integer getWidthInPixels() {
        return WidthInPixels;
    }

    public void setWidthInPixels(Integer value) {
        WidthInPixels = value;
    }

    public Integer getHeightInPixels() {
        return HeightInPixels;
    }

    public void setHeightInPixels(Integer value) {
        HeightInPixels = value;
    }

    public Integer getDefaultAnchorLocation() {
        return DefaultAnchorLocation;
    }

    public void setDefaultAnchorLocation(Integer value) {
        DefaultAnchorLocation = value;
    }

    public String getTitle() {
        return Title;
    }

    public void setTitle(String value) {
        Title = value;
    }

    public Long getFileSizeInBytes() {
        return FileSizeInBytes;
    }

    public void setFileSizeInBytes(Long value) {
        FileSizeInBytes = value;
    }

    public LocalDateTime getFileUpdateDate() {
        return FileUpdateDate;
    }

    public void setFileUpdateDate(LocalDateTime value) {
        FileUpdateDate = value;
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

    public Integer getUpdaterId() {
        return UpdaterId;
    }

    public void setUpdaterId(Integer value) {
        UpdaterId = value;
    }

    public User getCreator() {
        return Creator;
    }

    public void setCreator(User value) {
        Creator = value;
    }

    public User getUpdater() {
        return Updater;
    }

    public void setUpdater(User value) {
        Updater = value;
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
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;
import java.time.LocalDateTime;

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

    public ImageAssetGroup getParentImageAssetGroup() {
        return ParentImageAssetGroup;
    }

    public void setParentImageAssetGroup(ImageAssetGroup value) {
        ParentImageAssetGroup = value;
    }

    public User getCreator() {
        return Creator;
    }

    public void setCreator(User value) {
        Creator = value;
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
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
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

    public Integer getOrdering() {
        return Ordering;
    }

    public void setOrdering(Integer value) {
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

    public ImageAsset getImageAsset() {
        return ImageAsset;
    }

    public void setImageAsset(ImageAsset value) {
        ImageAsset = value;
    }

    public ImageAssetGroup getImageAssetGroup() {
        return ImageAssetGroup;
    }

    public void setImageAssetGroup(ImageAssetGroup value) {
        ImageAssetGroup = value;
    }

    public User getCreator() {
        return Creator;
    }

    public void setCreator(User value) {
        Creator = value;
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

FILE: ImageAssetTag.java | JavaEntity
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

    @ManyToOne
    @JoinColumn(name = "ImageAssetId", insertable = false, updatable = false)
    private ImageAsset ImageAsset;

    @ManyToOne
    @JoinColumn(name = "TagId", insertable = false, updatable = false)
    private Tag Tag;

    @ManyToOne
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;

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

    public ImageAsset getImageAsset() {
        return ImageAsset;
    }

    public void setImageAsset(ImageAsset value) {
        ImageAsset = value;
    }

    public Tag getTag() {
        return Tag;
    }

    public void setTag(Tag value) {
        Tag = value;
    }

    public User getCreator() {
        return Creator;
    }

    public void setCreator(User value) {
        Creator = value;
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

FILE: Locale.java | JavaEntity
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
    private boolean IsActive;

    @ManyToOne
    @JoinColumn(name = "ParentLocaleId", insertable = false, updatable = false)
    private Locale ParentLocale;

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

    public Locale getParentLocale() {
        return ParentLocale;
    }

    public void setParentLocale(Locale value) {
        ParentLocale = value;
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
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;
import java.time.LocalDateTime;

/**
 * Pages represent the dynamically navigable pages of your website.
 */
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

    @Column(name = "CustomEntityDefinitionCode", length = 6)
    private String CustomEntityDefinitionCode;

    @Column(name = "PublishStatusCode", nullable = false, length = 1)
    private String PublishStatusCode;

    @Column(name = "PublishDate")
    private LocalDateTime PublishDate;

    @Column(name = "LastPublishDate")
    private LocalDateTime LastPublishDate;

    @Column(name = "AccessRuleViolationActionId", nullable = false)
    private Integer AccessRuleViolationActionId;

    @Column(name = "UserAreaCodeForSignInRedirect", length = 3)
    private String UserAreaCodeForSignInRedirect;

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
    @JoinColumn(name = "UserAreaCodeForSignInRedirect", insertable = false, updatable = false)
    private UserArea UserAreaForSignInRedirect;

    @ManyToOne
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;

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

    public Integer getPageTypeId() {
        return PageTypeId;
    }

    public void setPageTypeId(Integer value) {
        PageTypeId = value;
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

    public LocalDateTime getLastPublishDate() {
        return LastPublishDate;
    }

    public void setLastPublishDate(LocalDateTime value) {
        LastPublishDate = value;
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

    public PageDirectory getPageDirectory() {
        return PageDirectory;
    }

    public void setPageDirectory(PageDirectory value) {
        PageDirectory = value;
    }

    public Locale getLocale() {
        return Locale;
    }

    public void setLocale(Locale value) {
        Locale = value;
    }

    public UserArea getUserAreaForSignInRedirect() {
        return UserAreaForSignInRedirect;
    }

    public void setUserAreaForSignInRedirect(UserArea value) {
        UserAreaForSignInRedirect = value;
    }

    public User getCreator() {
        return Creator;
    }

    public void setCreator(User value) {
        Creator = value;
    }

    public int getId() {
        return PageId;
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
    private Integer PageId;

    @Column(name = "UserAreaCode", nullable = false, length = 3)
    private String UserAreaCode;

    @Column(name = "RoleId")
    private Integer RoleId;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId", nullable = false)
    private Integer CreatorId;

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

    public Page getPage() {
        return Page;
    }

    public void setPage(Page value) {
        Page = value;
    }

    public UserArea getUserArea() {
        return UserArea;
    }

    public void setUserArea(UserArea value) {
        UserArea = value;
    }

    public Role getRole() {
        return Role;
    }

    public void setRole(Role value) {
        Role = value;
    }

    public User getCreator() {
        return Creator;
    }

    public void setCreator(User value) {
        Creator = value;
    }

    public int getId() {
        return PageAccessRuleId;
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

/**
 * Page block types represent a type of content that can be inserted into a
 * content region of a page.
 */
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

    @Column(name = "IsArchived", nullable = false)
    private boolean IsArchived;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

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

    public boolean isIsArchived() {
        return IsArchived;
    }

    public void setIsArchived(boolean value) {
        IsArchived = value;
    }

    public LocalDateTime getCreateDate() {
        return CreateDate;
    }

    public void setCreateDate(LocalDateTime value) {
        CreateDate = value;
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
    private Integer PageBlockTypeId;

    @Column(name = "Name", nullable = false, length = 50)
    private String Name;

    @Column(name = "Description")
    private String Description;

    @Column(name = "FileName", nullable = false, length = 50)
    private String FileName;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @ManyToOne
    @JoinColumn(name = "PageBlockTypeId", insertable = false, updatable = false)
    private PageBlockType PageBlockType;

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

    public PageBlockType getPageBlockType() {
        return PageBlockType;
    }

    public void setPageBlockType(PageBlockType value) {
        PageBlockType = value;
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
import jakarta.persistence.Table;
import java.time.LocalDateTime;

/**
 * Represents a folder in the dynamic web page heirarchy.
 */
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

    @Column(name = "AccessRuleViolationActionId")
    private Integer AccessRuleViolationActionId;

    @Column(name = "UserAreaCodeForSignInRedirect", length = 3)
    private String UserAreaCodeForSignInRedirect;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId", nullable = false)
    private Integer CreatorId;

    @ManyToOne
    @JoinColumn(name = "ParentPageDirectoryId", insertable = false, updatable = false)
    private PageDirectory ParentPageDirectory;

    @ManyToOne
    @JoinColumn(name = "UserAreaCodeForSignInRedirect", insertable = false, updatable = false)
    private UserArea UserAreaForSignInRedirect;

    @ManyToOne
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;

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

    public PageDirectory getParentPageDirectory() {
        return ParentPageDirectory;
    }

    public void setParentPageDirectory(PageDirectory value) {
        ParentPageDirectory = value;
    }

    public UserArea getUserAreaForSignInRedirect() {
        return UserAreaForSignInRedirect;
    }

    public void setUserAreaForSignInRedirect(UserArea value) {
        UserAreaForSignInRedirect = value;
    }

    public User getCreator() {
        return Creator;
    }

    public void setCreator(User value) {
        Creator = value;
    }

    public int getId() {
        return PageDirectoryId;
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

    public PageDirectory getPageDirectory() {
        return PageDirectory;
    }

    public void setPageDirectory(PageDirectory value) {
        PageDirectory = value;
    }

    public UserArea getUserArea() {
        return UserArea;
    }

    public void setUserArea(UserArea value) {
        UserArea = value;
    }

    public Role getRole() {
        return Role;
    }

    public void setRole(Role value) {
        Role = value;
    }

    public User getCreator() {
        return Creator;
    }

    public void setCreator(User value) {
        Creator = value;
    }

    public int getId() {
        return PageDirectoryAccessRuleId;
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
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;
import java.io.Serializable;
import java.util.Objects;

/**
 * A "closure table" for the page directory heirarchy structure.
 */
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

    @ManyToOne
    @JoinColumn(name = "AncestorPageDirectoryId", insertable = false, updatable = false)
    private PageDirectory AncestorPageDirectory;

    @ManyToOne
    @JoinColumn(name = "DescendantPageDirectoryId", insertable = false, updatable = false)
    private PageDirectory DescendantPageDirectory;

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

    public Integer getDistance() {
        return Distance;
    }

    public void setDistance(Integer value) {
        Distance = value;
    }

    public PageDirectory getAncestorPageDirectory() {
        return AncestorPageDirectory;
    }

    public void setAncestorPageDirectory(PageDirectory value) {
        AncestorPageDirectory = value;
    }

    public PageDirectory getDescendantPageDirectory() {
        return DescendantPageDirectory;
    }

    public void setDescendantPageDirectory(PageDirectory value) {
        DescendantPageDirectory = value;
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

    public PageDirectory getPageDirectory() {
        return PageDirectory;
    }

    public void setPageDirectory(PageDirectory value) {
        PageDirectory = value;
    }

    public Locale getLocale() {
        return Locale;
    }

    public void setLocale(Locale value) {
        Locale = value;
    }

    public User getCreator() {
        return Creator;
    }

    public void setCreator(User value) {
        Creator = value;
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
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;

/**
 * Information about the full directory path and it's position in the
 * directory heirachy.
 */
@Entity
@Table(name = "PageDirectoryPath", schema = "{{schema}}")
public class PageDirectoryPath {

    @Id
    @Column(name = "PageDirectoryId")
    private Integer PageDirectoryId;

    @Column(name = "Depth", nullable = false)
    private Integer Depth;

    @Column(name = "FullUrlPath", nullable = false)
    private String FullUrlPath;

    @ManyToOne
    @JoinColumn(name = "PageDirectoryId", insertable = false, updatable = false)
    private PageDirectory PageDirectory;

    public Integer getPageDirectoryId() {
        return PageDirectoryId;
    }

    public void setPageDirectoryId(Integer value) {
        PageDirectoryId = value;
    }

    public Integer getDepth() {
        return Depth;
    }

    public void setDepth(Integer value) {
        Depth = value;
    }

    public String getFullUrlPath() {
        return FullUrlPath;
    }

    public void setFullUrlPath(String value) {
        FullUrlPath = value;
    }

    public PageDirectory getPageDirectory() {
        return PageDirectory;
    }

    public void setPageDirectory(PageDirectory value) {
        PageDirectory = value;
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
import jakarta.persistence.Table;
import java.time.LocalDateTime;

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

    public PageGroup getParentPageGroup() {
        return ParentPageGroup;
    }

    public void setParentPageGroup(PageGroup value) {
        ParentPageGroup = value;
    }

    public User getCreator() {
        return Creator;
    }

    public void setCreator(User value) {
        Creator = value;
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

    @Id
    @Column(name = "PageGroupId")
    private Integer PageGroupId;

    @Column(name = "Ordering", nullable = false)
    private Integer Ordering;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId", nullable = false)
    private Integer CreatorId;

    @ManyToOne
    @JoinColumn(name = "PageId", insertable = false, updatable = false)
    private Page Page;

    @ManyToOne
    @JoinColumn(name = "PageGroupId", insertable = false, updatable = false)
    private PageGroup PageGroup;

    @ManyToOne
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;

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

    public Integer getOrdering() {
        return Ordering;
    }

    public void setOrdering(Integer value) {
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

    public Page getPage() {
        return Page;
    }

    public void setPage(Page value) {
        Page = value;
    }

    public PageGroup getPageGroup() {
        return PageGroup;
    }

    public void setPageGroup(PageGroup value) {
        PageGroup = value;
    }

    public User getCreator() {
        return Creator;
    }

    public void setCreator(User value) {
        Creator = value;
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

/**
 * Lookup cache used for quickly finding the correct version for a
 * specific publish status query.
 */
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

    @ManyToOne
    @JoinColumn(name = "PageId", insertable = false, updatable = false)
    private Page Page;

    @ManyToOne
    @JoinColumn(name = "PageVersionId", insertable = false, updatable = false)
    private PageVersion PageVersion;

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

    public Page getPage() {
        return Page;
    }

    public void setPage(Page value) {
        Page = value;
    }

    public PageVersion getPageVersion() {
        return PageVersion;
    }

    public void setPageVersion(PageVersion value) {
        PageVersion = value;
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

    @Id
    @Column(name = "TagId")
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

    public Page getPage() {
        return Page;
    }

    public void setPage(Page value) {
        Page = value;
    }

    public Tag getTag() {
        return Tag;
    }

    public void setTag(Tag value) {
        Tag = value;
    }

    public User getCreator() {
        return Creator;
    }

    public void setCreator(User value) {
        Creator = value;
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

/**
 * A Page Template represents a physical view template file.
 */
@Entity
@Table(name = "PageTemplate", schema = "{{schema}}")
public class PageTemplate {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageTemplateId")
    private Integer PageTemplateId;

    @Column(name = "PageTypeId", nullable = false)
    private Integer PageTypeId;

    @Column(name = "FileName", nullable = false, length = 100)
    private String FileName;

    @Column(name = "FullPath", nullable = false, length = 400)
    private String FullPath;

    @Column(name = "Name", nullable = false, length = 100)
    private String Name;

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

    public Integer getPageTemplateId() {
        return PageTemplateId;
    }

    public void setPageTemplateId(Integer value) {
        PageTemplateId = value;
    }

    public Integer getPageTypeId() {
        return PageTypeId;
    }

    public void setPageTypeId(Integer value) {
        PageTypeId = value;
    }

    public String getFileName() {
        return FileName;
    }

    public void setFileName(String value) {
        FileName = value;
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

    public String getDescription() {
        return Description;
    }

    public void setDescription(String value) {
        Description = value;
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

    public boolean isIsArchived() {
        return IsArchived;
    }

    public void setIsArchived(boolean value) {
        IsArchived = value;
    }

    public LocalDateTime getCreateDate() {
        return CreateDate;
    }

    public void setCreateDate(LocalDateTime value) {
        CreateDate = value;
    }

    public LocalDateTime getUpdateDate() {
        return UpdateDate;
    }

    public void setUpdateDate(LocalDateTime value) {
        UpdateDate = value;
    }

    public boolean isIsCustomEntityTemplate() {
        return CustomEntityDefinitionCode != null
            && !CustomEntityDefinitionCode.trim().isEmpty();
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
    private Integer PageTemplateId;

    @Column(name = "Name", nullable = false, length = 50)
    private String Name;

    @Column(name = "IsCustomEntityRegion", nullable = false)
    private boolean IsCustomEntityRegion;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "UpdateDate", nullable = false)
    private LocalDateTime UpdateDate;

    @ManyToOne
    @JoinColumn(name = "PageTemplateId", insertable = false, updatable = false)
    private PageTemplate PageTemplate;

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

    public boolean isIsCustomEntityRegion() {
        return IsCustomEntityRegion;
    }

    public void setIsCustomEntityRegion(boolean value) {
        IsCustomEntityRegion = value;
    }

    public LocalDateTime getCreateDate() {
        return CreateDate;
    }

    public void setCreateDate(LocalDateTime value) {
        CreateDate = value;
    }

    public LocalDateTime getUpdateDate() {
        return UpdateDate;
    }

    public void setUpdateDate(LocalDateTime value) {
        UpdateDate = value;
    }

    public PageTemplate getPageTemplate() {
        return PageTemplate;
    }

    public void setPageTemplate(PageTemplate value) {
        PageTemplate = value;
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
import jakarta.persistence.Table;
import java.time.LocalDateTime;

/**
 * Pages are a versioned entity and therefore have many page version records.
 */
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

    @Column(name = "DisplayVersion", nullable = false)
    private Integer DisplayVersion;

    @Column(name = "Title", nullable = false, length = 300)
    private String Title;

    @Column(name = "MetaDescription", nullable = false, length = 300)
    private String MetaDescription;

    @Column(name = "WorkFlowStatusId", nullable = false)
    private Integer WorkFlowStatusId;

    @Column(name = "ExcludeFromSitemap", nullable = false)
    private boolean ExcludeFromSitemap;

    @Column(name = "OpenGraphTitle", length = 300)
    private String OpenGraphTitle;

    @Column(name = "OpenGraphDescription")
    private String OpenGraphDescription;

    @Column(name = "OpenGraphImageId")
    private Integer OpenGraphImageId;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId", nullable = false)
    private Integer CreatorId;

    @ManyToOne
    @JoinColumn(name = "PageId", insertable = false, updatable = false)
    private Page Page;

    @ManyToOne
    @JoinColumn(name = "PageTemplateId", insertable = false, updatable = false)
    private PageTemplate PageTemplate;

    @ManyToOne
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;

    @ManyToOne
    @JoinColumn(name = "OpenGraphImageId", insertable = false, updatable = false)
    private ImageAsset OpenGraphImageAsset;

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

    public Integer getDisplayVersion() {
        return DisplayVersion;
    }

    public void setDisplayVersion(Integer value) {
        DisplayVersion = value;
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

    public Integer getWorkFlowStatusId() {
        return WorkFlowStatusId;
    }

    public void setWorkFlowStatusId(Integer value) {
        WorkFlowStatusId = value;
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

    public Page getPage() {
        return Page;
    }

    public void setPage(Page value) {
        Page = value;
    }

    public PageTemplate getPageTemplate() {
        return PageTemplate;
    }

    public void setPageTemplate(PageTemplate value) {
        PageTemplate = value;
    }

    public User getCreator() {
        return Creator;
    }

    public void setCreator(User value) {
        Creator = value;
    }

    public ImageAsset getOpenGraphImageAsset() {
        return OpenGraphImageAsset;
    }

    public void setOpenGraphImageAsset(ImageAsset value) {
        OpenGraphImageAsset = value;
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
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;
import java.time.LocalDateTime;

/**
 * Page block data for a specific page version.
 */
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

    @Column(name = "PageBlockTypeTemplateId")
    private Integer PageBlockTypeTemplateId;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId", nullable = false)
    private Integer CreatorId;

    @Column(name = "UpdateDate", nullable = false)
    private LocalDateTime UpdateDate;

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

    public Integer getOrdering() {
        return Ordering;
    }

    public void setOrdering(Integer value) {
        Ordering = value;
    }

    public Integer getPageBlockTypeTemplateId() {
        return PageBlockTypeTemplateId;
    }

    public void setPageBlockTypeTemplateId(Integer value) {
        PageBlockTypeTemplateId = value;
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

    public PageVersion getPageVersion() {
        return PageVersion;
    }

    public void setPageVersion(PageVersion value) {
        PageVersion = value;
    }

    public PageTemplateRegion getPageTemplateRegion() {
        return PageTemplateRegion;
    }

    public void setPageTemplateRegion(PageTemplateRegion value) {
        PageTemplateRegion = value;
    }

    public PageBlockType getPageBlockType() {
        return PageBlockType;
    }

    public void setPageBlockType(PageBlockType value) {
        PageBlockType = value;
    }

    public PageBlockTypeTemplate getPageBlockTypeTemplate() {
        return PageBlockTypeTemplate;
    }

    public void setPageBlockTypeTemplate(PageBlockTypeTemplate value) {
        PageBlockTypeTemplate = value;
    }

    public User getCreator() {
        return Creator;
    }

    public void setCreator(User value) {
        Creator = value;
    }

    public int getVersionBlockId() {
        return PageVersionBlockId;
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

/**
 * A permission represents an type action a user can be permitted to perform.
 */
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

    public String getUniqueCode() {
        String code = EntityDefinitionCode + PermissionCode;
        if (code == null) {
            return null;
        }
        return code.toUpperCase(java.util.Locale.ROOT);
    }

    public String getRequiredUniqueCode() {
        String code = getUniqueCode();
        if (code == null || code.isEmpty()) {
            throw new IllegalStateException(
                "Unique code for permission with id " + PermissionId + " is expected to have a value");
        }
        return code;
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
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;

/**
 * Roles are an assignable collection of permissions.
 */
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

    public UserArea getUserArea() {
        return UserArea;
    }

    public void setUserArea(UserArea value) {
        UserArea = value;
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
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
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

    @ManyToOne
    @JoinColumn(name = "RoleId", insertable = false, updatable = false)
    private Role Role;

    @ManyToOne
    @JoinColumn(name = "PermissionId", insertable = false, updatable = false)
    private Permission Permission;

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

    public Role getRole() {
        return Role;
    }

    public void setRole(Role value) {
        Role = value;
    }

    public Permission getPermission() {
        return Permission;
    }

    public void setPermission(Permission value) {
        Permission = value;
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

/**
 * Represents a user in the Cofoundry custom identity system.
 */
@Entity
@Table(name = "User", schema = "{{schema}}")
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
    private boolean RequirePasswordChange;

    @Column(name = "RoleId", nullable = false)
    private Integer RoleId;

    @Column(name = "UserAreaCode", nullable = false, length = 3)
    private String UserAreaCode;

    @Column(name = "IsSystemAccount")
    private boolean IsSystemAccount;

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
    @JoinColumn(name = "UserAreaCode", insertable = false, updatable = false)
    private UserArea UserArea;

    @ManyToOne
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;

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

    public String getDisplayName() {
        return DisplayName;
    }

    public void setDisplayName(String value) {
        DisplayName = value;
    }

    public String getEmail() {
        return Email;
    }

    public void setEmail(String value) {
        Email = value;
    }

    public String getUniqueEmail() {
        return UniqueEmail;
    }

    public void setUniqueEmail(String value) {
        UniqueEmail = value;
    }

    public String getUsername() {
        return Username;
    }

    public void setUsername(String value) {
        Username = value;
    }

    public String getUniqueUsername() {
        return UniqueUsername;
    }

    public void setUniqueUsername(String value) {
        UniqueUsername = value;
    }

    public Integer getEmailDomainId() {
        return EmailDomainId;
    }

    public void setEmailDomainId(Integer value) {
        EmailDomainId = value;
    }

    public String getPassword() {
        return Password;
    }

    public void setPassword(String value) {
        Password = value;
    }

    public Integer getPasswordHashVersion() {
        return PasswordHashVersion;
    }

    public void setPasswordHashVersion(Integer value) {
        PasswordHashVersion = value;
    }

    public String getSecurityStamp() {
        return SecurityStamp;
    }

    public void setSecurityStamp(String value) {
        SecurityStamp = value;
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

    public LocalDateTime getLastPasswordChangeDate() {
        return LastPasswordChangeDate;
    }

    public void setLastPasswordChangeDate(LocalDateTime value) {
        LastPasswordChangeDate = value;
    }

    public LocalDateTime getLastSignInDate() {
        return LastSignInDate;
    }

    public void setLastSignInDate(LocalDateTime value) {
        LastSignInDate = value;
    }

    public LocalDateTime getPreviousSignInDate() {
        return PreviousSignInDate;
    }

    public void setPreviousSignInDate(LocalDateTime value) {
        PreviousSignInDate = value;
    }

    public boolean isRequirePasswordChange() {
        return RequirePasswordChange;
    }

    public void setRequirePasswordChange(boolean value) {
        RequirePasswordChange = value;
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

    public boolean isIsSystemAccount() {
        return IsSystemAccount;
    }

    public void setIsSystemAccount(boolean value) {
        IsSystemAccount = value;
    }

    public LocalDateTime getAccountVerifiedDate() {
        return AccountVerifiedDate;
    }

    public void setAccountVerifiedDate(LocalDateTime value) {
        AccountVerifiedDate = value;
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

    public EmailDomain getEmailDomain() {
        return EmailDomain;
    }

    public void setEmailDomain(EmailDomain value) {
        EmailDomain = value;
    }

    public Role getRole() {
        return Role;
    }

    public void setRole(Role value) {
        Role = value;
    }

    public UserArea getUserArea() {
        return UserArea;
    }

    public void setUserArea(UserArea value) {
        UserArea = value;
    }

    public User getCreator() {
        return Creator;
    }

    public void setCreator(User value) {
        Creator = value;
    }

    public boolean isEnabled() {
        return DeletedDate == null && DeactivatedDate == null;
    }

    public boolean canSignIn() {
        return !IsSystemAccount && DeletedDate == null && DeactivatedDate == null;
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

/**
 * Users can be partitioned into different 'User Areas'.
 */
@Entity
@Table(name = "UserArea", schema = "{{schema}}")
public class UserArea {

    @Id
    @Column(name = "UserAreaCode", nullable = false, length = 3)
    private String UserAreaCode;

    @Column(name = "Name", nullable = false, length = 20)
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

FILE: AuthenticateUserCredentialsQueryHandler.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class AuthenticateUserCredentialsQueryHandler {

    public static TypedQuery<User> getUser(EntityManager em, String userAreaCode, String uniqueUsername) {
        return em.createQuery(
                "select u from User u "
                + "where u.UserAreaCode = :userAreaCode "
                + "and u.IsSystemAccount = false "
                + "and u.DeletedDate is null "
                + "and u.DeactivatedDate is null "
                + "and u.UniqueUsername = :uniqueUsername",
                User.class);
    }
}
```

FILE: GetUser.jpql | JpqlQuery
```jpql
select u from User u where u.UserAreaCode = :userAreaCode and u.IsSystemAccount = false and u.DeletedDate is null and u.DeactivatedDate is null and u.UniqueUsername = :uniqueUsername
```

FILE: GetAllActiveLocalesQueryHandler.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetAllActiveLocalesQueryHandler {

    public static TypedQuery<Locale> getAllLocales(EntityManager em) {
        return em.createQuery(
                "select l from Locale l where l.IsActive = true order by l.LocaleName",
                Locale.class);
    }
}
```

FILE: GetAllLocales.jpql | JpqlQuery
```jpql
select l from Locale l where l.IsActive = true order by l.LocaleName
```

FILE: GetAllPageBlockTypeSummariesQueryHandler.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetAllPageBlockTypeSummariesQueryHandler {

    public static TypedQuery<PageBlockType> getAllPageBlockTypes(EntityManager em) {
        return em.createQuery(
                "select t from PageBlockType t where t.IsArchived = false order by t.Name",
                PageBlockType.class);
    }
}
```

FILE: GetAllPageBlockTypes.jpql | JpqlQuery
```jpql
select t from PageBlockType t where t.IsArchived = false order by t.Name
```

FILE: GetAllPageDirectoryRoutesQueryHandler.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetAllPageDirectoryRoutesQueryHandler {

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

FILE: GetAllPageGroupMicroSummariesQueryHandler.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class GetAllPageGroupMicroSummariesQueryHandler {

    public static Query getAllPageGroupMicroSummaries(EntityManager em) {
        return em.createQuery(
                "select g.PageGroupId as PageGroupId, g.GroupName as Name, g.ParentGroupId as ParentGroupId "
                + "from PageGroup g "
                + "order by g.GroupName");
    }
}
```

FILE: GetAllPageGroupMicroSummaries.jpql | JpqlQuery
```jpql
select g.PageGroupId as PageGroupId, g.GroupName as Name, g.ParentGroupId as ParentGroupId from PageGroup g order by g.GroupName
```

FILE: GetAllPageGroupSummariesQueryHandler.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class GetAllPageGroupSummariesQueryHandler {

    public static Query getAllPageGroupSummaries(EntityManager em) {
        return em.createQuery(
                "select g.PageGroupId as PageGroupId, g.GroupName as Name, g.ParentGroupId as ParentGroupId, "
                + "(select count(i) from PageGroupItem i where i.PageGroupId = g.PageGroupId) as NumPages "
                + "from PageGroup g "
                + "order by g.GroupName");
    }
}
```

FILE: GetAllPageGroupSummaries.jpql | JpqlQuery
```jpql
select g.PageGroupId as PageGroupId, g.GroupName as Name, g.ParentGroupId as ParentGroupId, (select count(i) from PageGroupItem i where i.PageGroupId = g.PageGroupId) as NumPages from PageGroup g order by g.GroupName
```

FILE: GetAllPageTemplateMicroSummariesQueryHandler.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetAllPageTemplateMicroSummariesQueryHandler {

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

FILE: GetPageAccessRuleSetDetailsByPageIdQueryHandler.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetPageAccessRuleSetDetailsByPageIdQueryHandler {

    public static TypedQuery<Page> getPageById(EntityManager em, Integer pageId) {
        return em.createQuery(
                "select p from Page p where p.PageId = :pageId",
                Page.class);
    }

    public static TypedQuery<PageDirectoryClosure> getInheritedAccessRuleDirectories(
            EntityManager em, Integer pageDirectoryId) {
        return em.createQuery(
                "select c from PageDirectoryClosure c "
                + "where c.DescendantPageDirectoryId = :pageDirectoryId "
                + "and exists (select r.PageDirectoryId from PageDirectoryAccessRule r "
                + "where r.PageDirectoryId = c.AncestorPageDirectoryId) "
                + "order by c.Distance desc",
                PageDirectoryClosure.class);
    }
}
```

FILE: GetPageById.jpql | JpqlQuery
```jpql
select p from Page p where p.PageId = :pageId
```

FILE: GetInheritedAccessRuleDirectories.jpql | JpqlQuery
```jpql
select c from PageDirectoryClosure c where c.DescendantPageDirectoryId = :pageDirectoryId and exists (select r.PageDirectoryId from PageDirectoryAccessRule r where r.PageDirectoryId = c.AncestorPageDirectoryId) order by c.Distance desc
```

FILE: GetPageDetailsByIdQueryHandler.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetPageDetailsByIdQueryHandler {

    public static TypedQuery<PageVersion> getPageVersionById(EntityManager em, Integer id) {
        return em.createQuery(
                "select v from PageVersion v "
                + "where v.PageTemplate.IsArchived = false "
                + "and v.PageId = :id "
                + "order by (case when v.WorkFlowStatusId = 0 then 1 else 0 end) desc, "
                + "(case when v.WorkFlowStatusId = 1 then 1 else 0 end) desc, "
                + "v.CreateDate desc",
                PageVersion.class);
    }
}
```

FILE: GetPageVersionById.jpql | JpqlQuery
```jpql
select v from PageVersion v where v.PageTemplate.IsArchived = false and v.PageId = :id order by (case when v.WorkFlowStatusId = 0 then 1 else 0 end) desc, (case when v.WorkFlowStatusId = 1 then 1 else 0 end) desc, v.CreateDate desc
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler {

    public static TypedQuery<PageDirectory> getDirectoryById(EntityManager em, Integer pageDirectoryId) {
        return em.createQuery(
                "select d from PageDirectory d where d.PageDirectoryId = :pageDirectoryId",
                PageDirectory.class);
    }

    public static TypedQuery<PageDirectoryClosure> getInheritedAccessRuleDirectories(
            EntityManager em, Integer pageDirectoryId) {
        return em.createQuery(
                "select c from PageDirectoryClosure c "
                + "where c.DescendantPageDirectoryId = :pageDirectoryId "
                + "and c.AncestorPageDirectoryId <> c.DescendantPageDirectoryId "
                + "and exists (select r.PageDirectoryId from PageDirectoryAccessRule r "
                + "where r.PageDirectoryId = c.AncestorPageDirectoryId) "
                + "order by c.Distance desc",
                PageDirectoryClosure.class);
    }
}
```

FILE: GetDirectoryById.jpql | JpqlQuery
```jpql
select d from PageDirectory d where d.PageDirectoryId = :pageDirectoryId
```

FILE: GetDirectoryInheritedAccessRuleDirectories.jpql | JpqlQuery
```jpql
select c from PageDirectoryClosure c where c.DescendantPageDirectoryId = :pageDirectoryId and c.AncestorPageDirectoryId <> c.DescendantPageDirectoryId and exists (select r.PageDirectoryId from PageDirectoryAccessRule r where r.PageDirectoryId = c.AncestorPageDirectoryId) order by c.Distance desc
```

FILE: GetPageDirectoryEntityMicroSummariesByIdRangeQueryHandler.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;
import java.util.List;

public final class GetPageDirectoryEntityMicroSummariesByIdRangeQueryHandler {

    public static Query getPageDirectoryMicroSummaries(EntityManager em, List<Integer> pageDirectoryIds) {
        return em.createQuery(
                "select d.PageDirectoryId as RootEntityId, coalesce(d.Name, d.UrlPath) as RootEntityTitle "
                + "from PageDirectory d "
                + "where d.PageDirectoryId in :pageDirectoryIds");
    }
}
```

FILE: GetPageDirectoryMicroSummaries.jpql | JpqlQuery
```jpql
select d.PageDirectoryId as RootEntityId, coalesce(d.Name, d.UrlPath) as RootEntityTitle from PageDirectory d where d.PageDirectoryId in :pageDirectoryIds
```

FILE: GetPageDirectoryTreeQueryHandler.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class GetPageDirectoryTreeQueryHandler {

    public static Query getPageDirectoryTree(EntityManager em) {
        return em.createQuery(
                "select d as PageDirectory, d.Creator as Creator, "
                + "(select count(p) from Page p where p.PageDirectoryId = d.PageDirectoryId) as NumPages "
                + "from PageDirectory d");
    }
}
```

FILE: GetPageDirectoryTree.jpql | JpqlQuery
```jpql
select d as PageDirectory, d.Creator as Creator, (select count(p) from Page p where p.PageDirectoryId = d.PageDirectoryId) as NumPages from PageDirectory d
```

FILE: GetPageRegionDetailsByPageVersionIdQueryHandler.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetPageRegionDetailsByPageVersionIdQueryHandler {

    public static TypedQuery<PageVersionBlock> getPageVersionBlocks(EntityManager em, Integer pageVersionId) {
        return em.createQuery(
                "select b from PageVersionBlock b "
                + "where b.PageBlockType.IsArchived = false "
                + "and b.PageVersionId = :pageVersionId",
                PageVersionBlock.class);
    }
}
```

FILE: GetPageVersionBlocks.jpql | JpqlQuery
```jpql
select b from PageVersionBlock b where b.PageBlockType.IsArchived = false and b.PageVersionId = :pageVersionId
```

FILE: GetPageRenderDetailsByIdQueryHandler.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetPageRenderDetailsByIdQueryHandler {

    public static TypedQuery<PageVersion> getPageVersionById(
            EntityManager em, Integer pageId, Integer pageVersionId) {
        return em.createQuery(
                "select v from PageVersion v "
                + "where v.PageTemplate.IsArchived = false "
                + "and v.PageId = :pageId "
                + "and v.PageVersionId = :pageVersionId",
                PageVersion.class);
    }

    public static TypedQuery<PageVersionBlock> getPageBlocks(EntityManager em, Integer pageVersionId) {
        return em.createQuery(
                "select b from PageVersionBlock b "
                + "where b.PageBlockType.IsArchived = false "
                + "and b.PageVersionId = :pageVersionId",
                PageVersionBlock.class);
    }
}
```

FILE: GetRenderPageVersionById.jpql | JpqlQuery
```jpql
select v from PageVersion v where v.PageTemplate.IsArchived = false and v.PageId = :pageId and v.PageVersionId = :pageVersionId
```

FILE: GetRenderPageBlocks.jpql | JpqlQuery
```jpql
select b from PageVersionBlock b where b.PageBlockType.IsArchived = false and b.PageVersionId = :pageVersionId
```

FILE: GetPageRenderDetailsByIdRangeQueryHandler.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
import java.util.List;

public final class GetPageRenderDetailsByIdRangeQueryHandler {

    public static TypedQuery<PageVersionBlock> getPageBlocks(
            EntityManager em, List<Integer> pageVersionIds) {
        return em.createQuery(
                "select b from PageVersionBlock b "
                + "where b.PageBlockType.IsArchived = false "
                + "and b.PageVersionId in :pageVersionIds",
                PageVersionBlock.class);
    }
}
```

FILE: GetRangePageBlocks.jpql | JpqlQuery
```jpql
select b from PageVersionBlock b where b.PageBlockType.IsArchived = false and b.PageVersionId in :pageVersionIds
```

FILE: GetPageRenderSummaryByIdQueryHandler.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetPageRenderSummaryByIdQueryHandler {

    public static TypedQuery<PageVersion> getPageVersionById(
            EntityManager em, Integer pageId, Integer pageVersionId) {
        return em.createQuery(
                "select v from PageVersion v "
                + "where v.PageTemplate.IsArchived = false "
                + "and v.PageId = :pageId "
                + "and v.PageVersionId = :pageVersionId",
                PageVersion.class);
    }
}
```

FILE: GetSummaryPageVersionById.jpql | JpqlQuery
```jpql
select v from PageVersion v where v.PageTemplate.IsArchived = false and v.PageId = :pageId and v.PageVersionId = :pageVersionId
```

FILE: GetPageRouteLookupQueryHandler.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;
import jakarta.persistence.TypedQuery;

public final class GetPageRouteLookupQueryHandler {

    public static TypedQuery<Page> getAllPages(EntityManager em) {
        return em.createQuery(
                "select p from Page p",
                Page.class);
    }

    public static Query getPageVersions(EntityManager em) {
        return em.createQuery(
                "select v.PageId as PageId, v.PageVersionId as PageVersionId, v.Title as Title, "
                + "v.WorkFlowStatusId as WorkFlowStatusId, v.CreateDate as CreateDate, "
                + "v.ExcludeFromSitemap as ExcludeFromSitemap, v.PageTemplateId as PageTemplateId "
                + "from PageVersion v "
                + "where v.PageTemplate.IsArchived = false");
    }

    public static Query getPageTemplates(EntityManager em) {
        return em.createQuery(
                "select t.PageTemplateId as PageTemplateId, "
                + "case when (select count(r) from PageTemplateRegion r "
                + "where r.PageTemplateId = t.PageTemplateId and r.IsCustomEntityRegion = false) > 0 "
                + "then true else false end as HasPageRegions, "
                + "case when (select count(r) from PageTemplateRegion r "
                + "where r.PageTemplateId = t.PageTemplateId and r.IsCustomEntityRegion = true) > 0 "
                + "then true else false end as HasCustomEntityRegions "
                + "from PageTemplate t "
                + "where t.IsArchived = false");
    }

    public static TypedQuery<PageAccessRule> getAccessRules(EntityManager em) {
        return em.createQuery(
                "select r from PageAccessRule r order by r.UserAreaCode, r.RoleId",
                PageAccessRule.class);
    }
}
```

FILE: GetAllPages.jpql | JpqlQuery
```jpql
select p from Page p
```

FILE: GetRoutePageVersions.jpql | JpqlQuery
```jpql
select v.PageId as PageId, v.PageVersionId as PageVersionId, v.Title as Title, v.WorkFlowStatusId as WorkFlowStatusId, v.CreateDate as CreateDate, v.ExcludeFromSitemap as ExcludeFromSitemap, v.PageTemplateId as PageTemplateId from PageVersion v where v.PageTemplate.IsArchived = false
```

FILE: GetRoutePageTemplates.jpql | JpqlQuery
```jpql
select t.PageTemplateId as PageTemplateId, case when (select count(r) from PageTemplateRegion r where r.PageTemplateId = t.PageTemplateId and r.IsCustomEntityRegion = false) > 0 then true else false end as HasPageRegions, case when (select count(r) from PageTemplateRegion r where r.PageTemplateId = t.PageTemplateId and r.IsCustomEntityRegion = true) > 0 then true else false end as HasCustomEntityRegions from PageTemplate t where t.IsArchived = false
```

FILE: GetRouteAccessRules.jpql | JpqlQuery
```jpql
select r from PageAccessRule r order by r.UserAreaCode, r.RoleId
```

FILE: GetPageSummariesByIdRangeQueryHandler.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
import java.util.List;

public final class GetPageSummariesByIdRangeQueryHandler {

    public static TypedQuery<Page> getPageSummaries(EntityManager em, List<Integer> pageIds) {
        return em.createQuery(
                "select p.Page from PagePublishStatusQuery p "
                + "where p.PublishStatusQueryId = 0 "
                + "and p.PageVersion.PageTemplate.IsArchived = false "
                + "and p.PageId in :pageIds",
                Page.class);
    }
}
```

FILE: GetPageSummaries.jpql | JpqlQuery
```jpql
select p.Page from PagePublishStatusQuery p where p.PublishStatusQueryId = 0 and p.PageVersion.PageTemplate.IsArchived = false and p.PageId in :pageIds
```

FILE: GetPageTemplateDetailsByIdQueryHandler.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetPageTemplateDetailsByIdQueryHandler {

    public static TypedQuery<PageTemplate> getPageTemplateById(EntityManager em, Integer pageTemplateId) {
        return em.createQuery(
                "select t from PageTemplate t where t.PageTemplateId = :pageTemplateId",
                PageTemplate.class);
    }
}
```

FILE: GetPageTemplateById.jpql | JpqlQuery
```jpql
select t from PageTemplate t where t.PageTemplateId = :pageTemplateId
```

FILE: GetPageVersionBlockEntityMicroSummariesByIdRangeQueryHandler.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;
import java.util.List;

public final class GetPageVersionBlockEntityMicroSummariesByIdRangeQueryHandler {

    public static Query getPageVersionBlockMicroSummaries(
            EntityManager em, List<Integer> pageVersionBlockIds) {
        return em.createQuery(
                "select b.PageVersionBlockId as ChildEntityId, "
                + "b.PageVersion.PageId as RootEntityId, "
                + "b.PageVersion.Title as RootEntityTitle, "
                + "case when (select count(q) from PagePublishStatusQuery q "
                + "where q.PageVersionId = b.PageVersion.PageVersionId) = 0 "
                + "then true else false end as IsPreviousVersion "
                + "from PageVersionBlock b "
                + "where b.PageBlockType.IsArchived = false "
                + "and b.PageVersionBlockId in :pageVersionBlockIds");
    }
}
```

FILE: GetPageVersionBlockMicroSummaries.jpql | JpqlQuery
```jpql
select b.PageVersionBlockId as ChildEntityId, b.PageVersion.PageId as RootEntityId, b.PageVersion.Title as RootEntityTitle, case when (select count(q) from PagePublishStatusQuery q where q.PageVersionId = b.PageVersion.PageVersionId) = 0 then true else false end as IsPreviousVersion from PageVersionBlock b where b.PageBlockType.IsArchived = false and b.PageVersionBlockId in :pageVersionBlockIds
```

FILE: GetPageVersionBlockRenderDetailsByIdQueryHandler.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;
import jakarta.persistence.TypedQuery;

public final class GetPageVersionBlockRenderDetailsByIdQueryHandler {

    public static Query getBlock(EntityManager em, Integer pageVersionBlockId) {
        return em.createQuery(
                "select b as PageBlock, b.PageBlockType.FileName as BlockTypeFileName "
                + "from PageVersionBlock b "
                + "where b.PageBlockType.IsArchived = false "
                + "and b.PageVersionBlockId = :pageVersionBlockId");
    }

    public static TypedQuery<Integer> getOrderedBlockIds(
            EntityManager em, Integer pageVersionId, Integer pageTemplateRegionId) {
        return em.createQuery(
                "select b.PageVersionBlockId from PageVersionBlock b "
                + "where b.PageBlockType.IsArchived = false "
                + "and b.PageVersionId = :pageVersionId "
                + "and b.PageTemplateRegionId = :pageTemplateRegionId "
                + "order by b.Ordering",
                Integer.class);
    }
}
```

FILE: GetBlock.jpql | JpqlQuery
```jpql
select b as PageBlock, b.PageBlockType.FileName as BlockTypeFileName from PageVersionBlock b where b.PageBlockType.IsArchived = false and b.PageVersionBlockId = :pageVersionBlockId
```

FILE: GetOrderedBlockIds.jpql | JpqlQuery
```jpql
select b.PageVersionBlockId from PageVersionBlock b where b.PageBlockType.IsArchived = false and b.PageVersionId = :pageVersionId and b.PageTemplateRegionId = :pageTemplateRegionId order by b.Ordering
```

FILE: GetPageVersionEntityMicroSummariesByIdRangeQueryHandler.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;
import java.util.List;

public final class GetPageVersionEntityMicroSummariesByIdRangeQueryHandler {

    public static Query getPageVersionMicroSummaries(EntityManager em, List<Integer> pageVersionIds) {
        return em.createQuery(
                "select v.PageVersionId as ChildEntityId, "
                + "v.PageId as RootEntityId, "
                + "v.Title as RootEntityTitle, "
                + "case when (select count(q) from PagePublishStatusQuery q "
                + "where q.PageVersionId = v.PageVersionId) = 0 "
                + "then true else false end as IsPreviousVersion "
                + "from PageVersion v "
                + "where v.PageVersionId in :pageVersionIds");
    }
}
```

FILE: GetPageVersionMicroSummaries.jpql | JpqlQuery
```jpql
select v.PageVersionId as ChildEntityId, v.PageId as RootEntityId, v.Title as RootEntityTitle, case when (select count(q) from PagePublishStatusQuery q where q.PageVersionId = v.PageVersionId) = 0 then true else false end as IsPreviousVersion from PageVersion v where v.PageVersionId in :pageVersionIds
```

FILE: GetPageVersionSummariesByPageIdQueryHandler.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetPageVersionSummariesByPageIdQueryHandler {

    public static TypedQuery<PageVersion> getPageVersionsByPageId(EntityManager em, Integer id) {
        return em.createQuery(
                "select v from PageVersion v "
                + "where v.PageTemplate.IsArchived = false "
                + "and v.PageId = :id "
                + "order by (case when v.WorkFlowStatusId = 0 then 1 else 0 end) desc, v.CreateDate desc",
                PageVersion.class);
    }
}
```

FILE: GetPageVersionsByPageId.jpql | JpqlQuery
```jpql
select v from PageVersion v where v.PageTemplate.IsArchived = false and v.PageId = :id order by (case when v.WorkFlowStatusId = 0 then 1 else 0 end) desc, v.CreateDate desc
```

FILE: GetRoleDetailsByRoleCodeQueryHandler.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class GetRoleDetailsByRoleCodeQueryHandler {

    public static Query getRoleCodes(EntityManager em) {
        return em.createQuery(
                "select r.RoleCode as RoleCode, r.RoleId as RoleId "
                + "from Role r "
                + "where r.RoleCode is not null");
    }
}
```

FILE: GetRoleCodes.jpql | JpqlQuery
```jpql
select r.RoleCode as RoleCode, r.RoleId as RoleId from Role r where r.RoleCode is not null
```

FILE: GetUpdateCurrentUserCommandByIdQueryHandler.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class GetUpdateCurrentUserCommandByIdQueryHandler {

    public static Query getUpdateCurrentUserCommand(EntityManager em, Integer userId) {
        return em.createQuery(
                "select u.Email as Email, u.FirstName as FirstName, u.LastName as LastName "
                + "from User u "
                + "where u.IsSystemAccount = false "
                + "and u.DeletedDate is null "
                + "and u.DeactivatedDate is null "
                + "and u.UserId = :userId");
    }
}
```

FILE: GetUpdateCurrentUserCommand.jpql | JpqlQuery
```jpql
select u.Email as Email, u.FirstName as FirstName, u.LastName as LastName from User u where u.IsSystemAccount = false and u.DeletedDate is null and u.DeactivatedDate is null and u.UserId = :userId
```

FILE: GetUpdatePageAccessRuleSetCommandByIdQueryHandler.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetUpdatePageAccessRuleSetCommandByIdQueryHandler {

    public static TypedQuery<Page> getPageById(EntityManager em, Integer id) {
        return em.createQuery(
                "select p from Page p where p.PageId = :id",
                Page.class);
    }
}
```

FILE: GetUpdatePageAccessRuleSetPageById.jpql | JpqlQuery
```jpql
select p from Page p where p.PageId = :id
```

FILE: GetUpdatePageCommandByIdQueryHandler.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetUpdatePageCommandByIdQueryHandler {

    public static TypedQuery<Page> getPageById(EntityManager em, Integer id) {
        return em.createQuery(
                "select p from Page p where p.PageId = :id",
                Page.class);
    }
}
```

FILE: GetUpdatePageCommandPageById.jpql | JpqlQuery
```jpql
select p from Page p where p.PageId = :id
```

FILE: GetUpdatePageDirectoryAccessRuleSetCommandByIdQueryHandler.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetUpdatePageDirectoryAccessRuleSetCommandByIdQueryHandler {

    public static TypedQuery<PageDirectory> getPageDirectoryById(EntityManager em, Integer id) {
        return em.createQuery(
                "select d from PageDirectory d where d.PageDirectoryId = :id",
                PageDirectory.class);
    }
}
```

FILE: GetUpdatePageDirectoryAccessRuleSetDirectoryById.jpql | JpqlQuery
```jpql
select d from PageDirectory d where d.PageDirectoryId = :id
```

FILE: GetUpdatePageDirectoryCommandByIdQueryHandler.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetUpdatePageDirectoryCommandByIdQueryHandler {

    public static TypedQuery<PageDirectory> getPageDirectoryById(EntityManager em, Integer id) {
        return em.createQuery(
                "select d from PageDirectory d where d.PageDirectoryId = :id",
                PageDirectory.class);
    }
}
```

FILE: GetUpdatePageDirectoryCommandDirectoryById.jpql | JpqlQuery
```jpql
select d from PageDirectory d where d.PageDirectoryId = :id
```

FILE: GetUpdatePageDraftVersionCommandByIdQueryHandler.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class GetUpdatePageDraftVersionCommandByIdQueryHandler {

    public static Query getUpdatePageDraftVersionCommand(EntityManager em, Integer id) {
        return em.createQuery(
                "select v.MetaDescription as MetaDescription, "
                + "v.OpenGraphDescription as OpenGraphDescription, "
                + "v.OpenGraphImageId as OpenGraphImageId, "
                + "v.OpenGraphTitle as OpenGraphTitle, "
                + "v.PageId as PageId, "
                + "v.ExcludeFromSitemap as ExcludeFromSitemap, "
                + "v.Title as Title "
                + "from PageVersion v "
                + "where v.PageTemplate.IsArchived = false "
                + "and v.PageId = :id "
                + "and v.WorkFlowStatusId = 0");
    }
}
```

FILE: GetUpdatePageDraftVersionCommand.jpql | JpqlQuery
```jpql
select v.MetaDescription as MetaDescription, v.OpenGraphDescription as OpenGraphDescription, v.OpenGraphImageId as OpenGraphImageId, v.OpenGraphTitle as OpenGraphTitle, v.PageId as PageId, v.ExcludeFromSitemap as ExcludeFromSitemap, v.Title as Title from PageVersion v where v.PageTemplate.IsArchived = false and v.PageId = :id and v.WorkFlowStatusId = 0
```

FILE: GetUpdatePageVersionBlockCommandByIdQueryHandler.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class GetUpdatePageVersionBlockCommandByIdQueryHandler {

    public static Query getUpdatePageVersionBlockCommand(EntityManager em, Integer id) {
        return em.createQuery(
                "select b as PageBlock, b.PageBlockType.FileName as BlockTypeFileName "
                + "from PageVersionBlock b "
                + "where b.PageVersionBlockId = :id");
    }
}
```

FILE: GetUpdatePageVersionBlockCommand.jpql | JpqlQuery
```jpql
select b as PageBlock, b.PageBlockType.FileName as BlockTypeFileName from PageVersionBlock b where b.PageVersionBlockId = :id
```

FILE: GetUpdateUserCommandByIdQueryHandler.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetUpdateUserCommandByIdQueryHandler {

    public static TypedQuery<User> getUserById(EntityManager em, Integer id) {
        return em.createQuery(
                "select u from User u "
                + "where u.DeletedDate is null "
                + "and u.IsSystemAccount = false "
                + "and u.UserId = :id",
                User.class);
    }
}
```

FILE: GetUpdateUserById.jpql | JpqlQuery
```jpql
select u from User u where u.DeletedDate is null and u.IsSystemAccount = false and u.UserId = :id
```

FILE: GetUserDetailsByIdQueryHandler.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetUserDetailsByIdQueryHandler {

    public static TypedQuery<User> getUserById(EntityManager em, Integer userId) {
        return em.createQuery(
                "select u from User u where u.UserId = :userId",
                User.class);
    }
}
```

FILE: GetUserDetailsById.jpql | JpqlQuery
```jpql
select u from User u where u.UserId = :userId
```

FILE: GetUserMicroSummaryByEmailQueryHandler.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetUserMicroSummaryByEmailQueryHandler {

    public static TypedQuery<User> getUserByUserAreaCodeAndEmail(
            EntityManager em, String userAreaCode, String email) {
        return em.createQuery(
                "select u from User u "
                + "where u.UserAreaCode = :userAreaCode "
                + "and u.Email = :email",
                User.class);
    }
}
```

FILE: GetUserByUserAreaCodeAndEmail.jpql | JpqlQuery
```jpql
select u from User u where u.UserAreaCode = :userAreaCode and u.Email = :email
```

FILE: GetUserMicroSummaryByIdQueryHandler.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetUserMicroSummaryByIdQueryHandler {

    public static TypedQuery<User> getUserById(EntityManager em, Integer userId) {
        return em.createQuery(
                "select u from User u where u.UserId = :userId",
                User.class);
    }
}
```

FILE: GetUserMicroSummaryById.jpql | JpqlQuery
```jpql
select u from User u where u.UserId = :userId
```

FILE: GetUserMicroSummaryByUsernameQueryHandler.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetUserMicroSummaryByUsernameQueryHandler {

    public static TypedQuery<User> getUserByUserAreaCodeAndUniqueUsername(
            EntityManager em, String userAreaCode, String uniqueUsername) {
        return em.createQuery(
                "select u from User u "
                + "where u.UserAreaCode = :userAreaCode "
                + "and u.UniqueUsername = :uniqueUsername",
                User.class);
    }
}
```

FILE: GetUserByUserAreaCodeAndUniqueUsername.jpql | JpqlQuery
```jpql
select u from User u where u.UserAreaCode = :userAreaCode and u.UniqueUsername = :uniqueUsername
```

FILE: GetUserSummaryByIdQueryHandler.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetUserSummaryByIdQueryHandler {

    public static TypedQuery<User> getUserById(EntityManager em, Integer userId) {
        return em.createQuery(
                "select u from User u where u.UserId = :userId",
                User.class);
    }
}
```

FILE: GetUserSummaryById.jpql | JpqlQuery
```jpql
select u from User u where u.UserId = :userId
```

FILE: ValidateUserAccountVerificationByEmailQueryHandler.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class ValidateUserAccountVerificationByEmailQueryHandler {

    public static Query getUserEmailById(EntityManager em, Integer userId) {
        return em.createQuery(
                "select u.Email as Email from User u where u.UserId = :userId");
    }
}
```

FILE: GetUserEmailById.jpql | JpqlQuery
```jpql
select u.Email as Email from User u where u.UserId = :userId
```

REPORT:

```json
{
  "model": "Claude Opus 4.5 (Anthropic)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Package: every class (entities and queries) is placed in the namespace of the input, 'Cofoundry.Domain.Data', following the rule that the package is the namespace of the input; the literal 'package Shop;' in the brief was read as the placeholder used when the input has no namespace. The handler classes of the input live in 'Cofoundry.Domain.Internal' and 'Cofoundry.Domain' but all query classes are in the entity package as the brief requires.",
    "CofoundryDbContext.cs and every *Map.cs (IEntityTypeConfiguration) file have no runtime counterpart in JPA: their content (table names, schema, keys, column lengths, relations, identity) is expressed as jakarta.persistence annotations on the entity classes. No separate file is emitted for them. DbConstants.CofoundrySchema is replaced by the literal {{schema}} on every @Table.",
    "The default schema of the input model (HasDefaultSchema) is applied explicitly as schema = \"{{schema}}\" on every entity.",
    "Only scalar columns and read-only @ManyToOne associations are mapped. Inverse @OneToMany collections (e.g. EmailDomain.Users, Page.PageVersions, PageDirectory.Pages, PageTemplate.PageTemplateRegions) map no columns and are not needed by any query, so they are omitted; collection sizes are expressed as correlated COUNT subselects in the queries instead. Every @ManyToOne reuses the foreign key column of the basic mapping with insertable = false, updatable = false.",
    "EF Core Include(...) does not change the set of root rows, so it is not translated into a fetch join; the navigations are left to the provider. Values that the source computes from a repository (EntityDefinitionName, EntityDefinitionCode, definition.Name) are not database values and are not in the JPQL.",
    "AsNoTracking() has no JPA equivalent and is not translated; the unit's shared cache is already NONE.",
    "Enum constants used inside the source queries had to be resolved to literals because they are not query parameters: WorkFlowStatus.Draft = 0, WorkFlowStatus.Published = 1 and PublishStatusQuery.Latest = 0. If the real enum values differ, only the ordering of GetPageDetailsById/GetPageVersionSummariesByPageId and the filter of GetPageSummariesByIdRange/GetUpdatePageDraftVersionCommand would be affected. These values could not be verified from the message and no external source was consulted.",
    "Query methods are named after the private query method of each handler (GetUserAsync -> getUser, Query -> getAllPageBlockTypes, etc.), keeping the class names of the handler files. Where one handler issues more than one database query (e.g. GetPageRouteLookupQueryHandler, GetPageAccessRuleSetDetailsByPageIdQueryHandler) the single class carries one static method per source query and each query has its own .jpql file.",
    "LINQ projections (new { ... }, new SomeQueryModel()) become scalar JPQL selects with aliases equal to the source member names, so they return jakarta.persistence.Query rather than TypedQuery. Values derived in memory from projected columns (ShowInSiteMap = !ExcludeFromSitemap, IsAccountVerified, IsPreviousVersion, HasPageRegions/HasCustomEntityRegions) are either projected as the underlying column or, where the source computed them, expressed with CASE so the projection keeps the same shape; the ordering/grouping done in memory after ToArrayAsync (OrderByLatest, GroupBy, ToDictionary, Distinct, the tag-text ordering in GetUpdatePageCommandByIdQueryHandler and GetPageDetailsByIdQueryHandler) stays in the calling code.",
    "Query code that is commented out in the source is not live code and is not translated: GetPageRegionDetailsByPageVersionIdQueryHandler.GetRegionsAsync (the method body only returns an undefined 'dbRegions'), GetPageRenderDetailsByIdRangeQueryHandler.GetPagesAsync, the else branch of GetPageRenderSummaryByIdQueryHandler.QueryPageAsync, the commented block in GetPageAccessRuleSetDetailsByPageIdQueryHandler.MapInheritedRules and GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler.MapInheritedRules, and the Templates lookup in GetPageVersionBlockRenderDetailsByIdQueryHandler.GetCustomTemplate.",
    "Only handlers containing database access produce files. Files in the input that hold no query or mapping (mappers, validators, permission classes, result/command models, IExecutionContext, UserAuthenticationHelper, caches, and the CofoundryDbContext itself) have no counterpart and no file is emitted.",
    "Type mapping: int -> Integer, bigint -> Long, smallint -> Short, bit -> boolean (primitive, as in the C# model), nvarchar(max) -> String without a length, binary(32) -> byte[] of length 32, datetime2(7) -> LocalDateTime, char(n) -> String with length n. Lengths and nullability are recorded from the DDL/mapping but do not affect the rows read.",
    "The table name 'User' is written unquoted in @Table, as are all other names; no identifier quoting was configured.",
    "JPQL uses the entity/attribute names exactly as the C# property names (e.g. PageDirectory.DefaultAnchorLocation is the C# name of the column ImageCropAnchorLocationId, PageGroup.ParentGroupId is the C# name of the column ParentPageGroupId)."
  ]
}
```