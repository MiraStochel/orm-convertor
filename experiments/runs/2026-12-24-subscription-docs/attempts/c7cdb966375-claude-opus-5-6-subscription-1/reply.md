FILE: Char3Converter.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.AttributeConverter;
import jakarta.persistence.Converter;

/** Restores the blank padding of char(3) columns, which EclipseLink trims when it reads them. */
@Converter
public class Char3Converter implements AttributeConverter<String, String> {

    private static final int LENGTH = 3;

    @Override
    public String convertToDatabaseColumn(String attribute) {
        return attribute;
    }

    @Override
    public String convertToEntityAttribute(String dbData) {
        if (dbData == null || dbData.length() >= LENGTH) {
            return dbData;
        }
        return dbData + " ".repeat(LENGTH - dbData.length());
    }
}
```

FILE: Char6Converter.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.AttributeConverter;
import jakarta.persistence.Converter;

/** Restores the blank padding of char(6) columns, which EclipseLink trims when it reads them. */
@Converter
public class Char6Converter implements AttributeConverter<String, String> {

    private static final int LENGTH = 6;

    @Override
    public String convertToDatabaseColumn(String attribute) {
        return attribute;
    }

    @Override
    public String convertToEntityAttribute(String dbData) {
        if (dbData == null || dbData.length() >= LENGTH) {
            return dbData;
        }
        return dbData + " ".repeat(LENGTH - dbData.length());
    }
}
```

FILE: EmailDomain.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "EmailDomain", schema = "{{schema}}")
public class EmailDomain {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "EmailDomainId", nullable = false)
    private int emailDomainId;

    @Column(name = "Name", nullable = false, length = 255)
    private String name = "";

    @Column(name = "NameHash", nullable = false, length = 32)
    private byte[] nameHash = new byte[0];

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime createDate;

    @OneToMany(mappedBy = "emailDomain", fetch = FetchType.LAZY)
    private List<User> users = new ArrayList<>();

    public int getEmailDomainId() { return emailDomainId; }
    public void setEmailDomainId(int emailDomainId) { this.emailDomainId = emailDomainId; }

    public String getName() { return name; }
    public void setName(String name) { this.name = name; }

    public byte[] getNameHash() { return nameHash; }
    public void setNameHash(byte[] nameHash) { this.nameHash = nameHash; }

    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }

    public List<User> getUsers() { return users; }
    public void setUsers(List<User> users) { this.users = users; }
}
```

FILE: ImageAsset.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "ImageAsset", schema = "{{schema}}")
public class ImageAsset {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "ImageAssetId", nullable = false)
    private int imageAssetId;

    @Column(name = "FileName", nullable = false, length = 130)
    private String fileName = "";

    @Column(name = "FileNameOnDisk", nullable = false, length = 50)
    private String fileNameOnDisk = "";

    @Column(name = "FileExtension", nullable = false, length = 30)
    private String fileExtension = "";

    @Convert(converter = Char6Converter.class)
    @Column(name = "VerificationToken", nullable = false, length = 6)
    private String verificationToken = "";

    @Column(name = "WidthInPixels", nullable = false)
    private int widthInPixels;

    @Column(name = "HeightInPixels", nullable = false)
    private int heightInPixels;

    @Column(name = "ImageCropAnchorLocationId")
    private Integer defaultAnchorLocation;

    @Column(name = "Title", nullable = false, length = 130)
    private String title = "";

    @Column(name = "FileSizeInBytes", nullable = false)
    private long fileSizeInBytes;

    @Column(name = "FileUpdateDate", nullable = false)
    private LocalDateTime fileUpdateDate;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime createDate;

    @Column(name = "CreatorId", nullable = false)
    private int creatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", referencedColumnName = "UserId", insertable = false, updatable = false)
    private User creator;

    @Column(name = "UpdateDate", nullable = false)
    private LocalDateTime updateDate;

    @Column(name = "UpdaterId", nullable = false)
    private int updaterId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "UpdaterId", referencedColumnName = "UserId", insertable = false, updatable = false)
    private User updater;

    @OneToMany(mappedBy = "imageAsset", fetch = FetchType.LAZY)
    private List<ImageAssetGroupItem> imageAssetGroupItems = new ArrayList<>();

    @OneToMany(mappedBy = "imageAsset", fetch = FetchType.LAZY)
    private List<ImageAssetTag> imageAssetTags = new ArrayList<>();

    public int getImageAssetId() { return imageAssetId; }
    public void setImageAssetId(int imageAssetId) { this.imageAssetId = imageAssetId; }

    public String getFileName() { return fileName; }
    public void setFileName(String fileName) { this.fileName = fileName; }

    public String getFileNameOnDisk() { return fileNameOnDisk; }
    public void setFileNameOnDisk(String fileNameOnDisk) { this.fileNameOnDisk = fileNameOnDisk; }

    public String getFileExtension() { return fileExtension; }
    public void setFileExtension(String fileExtension) { this.fileExtension = fileExtension; }

    public String getVerificationToken() { return verificationToken; }
    public void setVerificationToken(String verificationToken) { this.verificationToken = verificationToken; }

    public int getWidthInPixels() { return widthInPixels; }
    public void setWidthInPixels(int widthInPixels) { this.widthInPixels = widthInPixels; }

    public int getHeightInPixels() { return heightInPixels; }
    public void setHeightInPixels(int heightInPixels) { this.heightInPixels = heightInPixels; }

    public Integer getDefaultAnchorLocation() { return defaultAnchorLocation; }
    public void setDefaultAnchorLocation(Integer defaultAnchorLocation) { this.defaultAnchorLocation = defaultAnchorLocation; }

    public String getTitle() { return title; }
    public void setTitle(String title) { this.title = title; }

    public long getFileSizeInBytes() { return fileSizeInBytes; }
    public void setFileSizeInBytes(long fileSizeInBytes) { this.fileSizeInBytes = fileSizeInBytes; }

    public LocalDateTime getFileUpdateDate() { return fileUpdateDate; }
    public void setFileUpdateDate(LocalDateTime fileUpdateDate) { this.fileUpdateDate = fileUpdateDate; }

    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }

    public int getCreatorId() { return creatorId; }
    public void setCreatorId(int creatorId) { this.creatorId = creatorId; }

    public User getCreator() { return creator; }
    public void setCreator(User creator) { this.creator = creator; }

    public LocalDateTime getUpdateDate() { return updateDate; }
    public void setUpdateDate(LocalDateTime updateDate) { this.updateDate = updateDate; }

    public int getUpdaterId() { return updaterId; }
    public void setUpdaterId(int updaterId) { this.updaterId = updaterId; }

    public User getUpdater() { return updater; }
    public void setUpdater(User updater) { this.updater = updater; }

    public List<ImageAssetGroupItem> getImageAssetGroupItems() { return imageAssetGroupItems; }
    public void setImageAssetGroupItems(List<ImageAssetGroupItem> imageAssetGroupItems) { this.imageAssetGroupItems = imageAssetGroupItems; }

    public List<ImageAssetTag> getImageAssetTags() { return imageAssetTags; }
    public void setImageAssetTags(List<ImageAssetTag> imageAssetTags) { this.imageAssetTags = imageAssetTags; }
}
```

FILE: ImageAssetGroup.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "ImageAssetGroup", schema = "{{schema}}")
public class ImageAssetGroup {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "ImageAssetGroupId", nullable = false)
    private int imageAssetGroupId;

    @Column(name = "GroupName", nullable = false, length = 64)
    private String groupName = "";

    @Column(name = "ParentImageAssetGroupId")
    private Integer parentImageAssetGroupId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "ParentImageAssetGroupId", referencedColumnName = "ImageAssetGroupId", insertable = false, updatable = false)
    private ImageAssetGroup parentImageAssetGroup;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime createDate;

    @Column(name = "CreatorId", nullable = false)
    private int creatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", referencedColumnName = "UserId", insertable = false, updatable = false)
    private User creator;

    @OneToMany(mappedBy = "imageAssetGroup", fetch = FetchType.LAZY)
    private List<ImageAssetGroupItem> imageAssetGroupItems = new ArrayList<>();

    @OneToMany(mappedBy = "parentImageAssetGroup", fetch = FetchType.LAZY)
    private List<ImageAssetGroup> childImageAssetGroups = new ArrayList<>();

    public int getImageAssetGroupId() { return imageAssetGroupId; }
    public void setImageAssetGroupId(int imageAssetGroupId) { this.imageAssetGroupId = imageAssetGroupId; }

    public String getGroupName() { return groupName; }
    public void setGroupName(String groupName) { this.groupName = groupName; }

    public Integer getParentImageAssetGroupId() { return parentImageAssetGroupId; }
    public void setParentImageAssetGroupId(Integer parentImageAssetGroupId) { this.parentImageAssetGroupId = parentImageAssetGroupId; }

    public ImageAssetGroup getParentImageAssetGroup() { return parentImageAssetGroup; }
    public void setParentImageAssetGroup(ImageAssetGroup parentImageAssetGroup) { this.parentImageAssetGroup = parentImageAssetGroup; }

    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }

    public int getCreatorId() { return creatorId; }
    public void setCreatorId(int creatorId) { this.creatorId = creatorId; }

    public User getCreator() { return creator; }
    public void setCreator(User creator) { this.creator = creator; }

    public List<ImageAssetGroupItem> getImageAssetGroupItems() { return imageAssetGroupItems; }
    public void setImageAssetGroupItems(List<ImageAssetGroupItem> imageAssetGroupItems) { this.imageAssetGroupItems = imageAssetGroupItems; }

    public List<ImageAssetGroup> getChildImageAssetGroups() { return childImageAssetGroups; }
    public void setChildImageAssetGroups(List<ImageAssetGroup> childImageAssetGroups) { this.childImageAssetGroups = childImageAssetGroups; }
}
```

FILE: ImageAssetGroupItemId.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import java.io.Serializable;
import java.util.Objects;

public class ImageAssetGroupItemId implements Serializable {

    private static final long serialVersionUID = 1L;

    private int imageAssetId;
    private int imageAssetGroupId;

    public ImageAssetGroupItemId() {
    }

    public ImageAssetGroupItemId(int imageAssetId, int imageAssetGroupId) {
        this.imageAssetId = imageAssetId;
        this.imageAssetGroupId = imageAssetGroupId;
    }

    public int getImageAssetId() { return imageAssetId; }
    public void setImageAssetId(int imageAssetId) { this.imageAssetId = imageAssetId; }

    public int getImageAssetGroupId() { return imageAssetGroupId; }
    public void setImageAssetGroupId(int imageAssetGroupId) { this.imageAssetGroupId = imageAssetGroupId; }

    @Override
    public boolean equals(Object o) {
        return o instanceof ImageAssetGroupItemId other
            && imageAssetId == other.imageAssetId
            && imageAssetGroupId == other.imageAssetGroupId;
    }

    @Override
    public int hashCode() {
        return Objects.hash(imageAssetId, imageAssetGroupId);
    }
}
```

FILE: ImageAssetGroupItem.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@Table(name = "ImageAssetGroupItem", schema = "{{schema}}")
@IdClass(ImageAssetGroupItemId.class)
public class ImageAssetGroupItem {

    @Id
    @Column(name = "ImageAssetId", nullable = false)
    private int imageAssetId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "ImageAssetId", referencedColumnName = "ImageAssetId", insertable = false, updatable = false)
    private ImageAsset imageAsset;

    @Id
    @Column(name = "ImageAssetGroupId", nullable = false)
    private int imageAssetGroupId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "ImageAssetGroupId", referencedColumnName = "ImageAssetGroupId", insertable = false, updatable = false)
    private ImageAssetGroup imageAssetGroup;

    @Column(name = "Ordering", nullable = false)
    private int ordering;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime createDate;

    @Column(name = "CreatorId", nullable = false)
    private int creatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", referencedColumnName = "UserId", insertable = false, updatable = false)
    private User creator;

    public int getImageAssetId() { return imageAssetId; }
    public void setImageAssetId(int imageAssetId) { this.imageAssetId = imageAssetId; }

    public ImageAsset getImageAsset() { return imageAsset; }
    public void setImageAsset(ImageAsset imageAsset) { this.imageAsset = imageAsset; }

    public int getImageAssetGroupId() { return imageAssetGroupId; }
    public void setImageAssetGroupId(int imageAssetGroupId) { this.imageAssetGroupId = imageAssetGroupId; }

    public ImageAssetGroup getImageAssetGroup() { return imageAssetGroup; }
    public void setImageAssetGroup(ImageAssetGroup imageAssetGroup) { this.imageAssetGroup = imageAssetGroup; }

    public int getOrdering() { return ordering; }
    public void setOrdering(int ordering) { this.ordering = ordering; }

    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }

    public int getCreatorId() { return creatorId; }
    public void setCreatorId(int creatorId) { this.creatorId = creatorId; }

    public User getCreator() { return creator; }
    public void setCreator(User creator) { this.creator = creator; }
}
```

FILE: ImageAssetTagId.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import java.io.Serializable;
import java.util.Objects;

public class ImageAssetTagId implements Serializable {

    private static final long serialVersionUID = 1L;

    private int imageAssetId;
    private int tagId;

    public ImageAssetTagId() {
    }

    public ImageAssetTagId(int imageAssetId, int tagId) {
        this.imageAssetId = imageAssetId;
        this.tagId = tagId;
    }

    public int getImageAssetId() { return imageAssetId; }
    public void setImageAssetId(int imageAssetId) { this.imageAssetId = imageAssetId; }

    public int getTagId() { return tagId; }
    public void setTagId(int tagId) { this.tagId = tagId; }

    @Override
    public boolean equals(Object o) {
        return o instanceof ImageAssetTagId other
            && imageAssetId == other.imageAssetId
            && tagId == other.tagId;
    }

    @Override
    public int hashCode() {
        return Objects.hash(imageAssetId, tagId);
    }
}
```

FILE: ImageAssetTag.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@Table(name = "ImageAssetTag", schema = "{{schema}}")
@IdClass(ImageAssetTagId.class)
public class ImageAssetTag {

    @Id
    @Column(name = "ImageAssetId", nullable = false)
    private int imageAssetId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "ImageAssetId", referencedColumnName = "ImageAssetId", insertable = false, updatable = false)
    private ImageAsset imageAsset;

    @Id
    @Column(name = "TagId", nullable = false)
    private int tagId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "TagId", referencedColumnName = "TagId", insertable = false, updatable = false)
    private Tag tag;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime createDate;

    @Column(name = "CreatorId", nullable = false)
    private int creatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", referencedColumnName = "UserId", insertable = false, updatable = false)
    private User creator;

    public int getImageAssetId() { return imageAssetId; }
    public void setImageAssetId(int imageAssetId) { this.imageAssetId = imageAssetId; }

    public ImageAsset getImageAsset() { return imageAsset; }
    public void setImageAsset(ImageAsset imageAsset) { this.imageAsset = imageAsset; }

    public int getTagId() { return tagId; }
    public void setTagId(int tagId) { this.tagId = tagId; }

    public Tag getTag() { return tag; }
    public void setTag(Tag tag) { this.tag = tag; }

    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }

    public int getCreatorId() { return creatorId; }
    public void setCreatorId(int creatorId) { this.creatorId = creatorId; }

    public User getCreator() { return creator; }
    public void setCreator(User creator) { this.creator = creator; }
}
```

FILE: Locale.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "Locale", schema = "{{schema}}")
public class Locale {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "LocaleId", nullable = false)
    private int localeId;

    @Column(name = "ParentLocaleId")
    private Integer parentLocaleId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "ParentLocaleId", referencedColumnName = "LocaleId", insertable = false, updatable = false)
    private Locale parentLocale;

    @Column(name = "IETFLanguageTag", nullable = false, length = 16)
    private String IETFLanguageTag = "";

    @Column(name = "LocaleName", nullable = false, length = 64)
    private String localeName = "";

    @Column(name = "IsActive", nullable = false)
    private boolean isActive;

    @OneToMany(mappedBy = "parentLocale", fetch = FetchType.LAZY)
    private List<Locale> childLocales = new ArrayList<>();

    public int getLocaleId() { return localeId; }
    public void setLocaleId(int localeId) { this.localeId = localeId; }

    public Integer getParentLocaleId() { return parentLocaleId; }
    public void setParentLocaleId(Integer parentLocaleId) { this.parentLocaleId = parentLocaleId; }

    public Locale getParentLocale() { return parentLocale; }
    public void setParentLocale(Locale parentLocale) { this.parentLocale = parentLocale; }

    public String getIETFLanguageTag() { return IETFLanguageTag; }
    public void setIETFLanguageTag(String IETFLanguageTag) { this.IETFLanguageTag = IETFLanguageTag; }

    public String getLocaleName() { return localeName; }
    public void setLocaleName(String localeName) { this.localeName = localeName; }

    public boolean getIsActive() { return isActive; }
    public void setIsActive(boolean isActive) { this.isActive = isActive; }

    public List<Locale> getChildLocales() { return childLocales; }
    public void setChildLocales(List<Locale> childLocales) { this.childLocales = childLocales; }
}
```

FILE: Page.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "Page", schema = "{{schema}}")
public class Page {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageId", nullable = false)
    private int pageId;

    @Column(name = "PageDirectoryId", nullable = false)
    private int pageDirectoryId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageDirectoryId", referencedColumnName = "PageDirectoryId", insertable = false, updatable = false)
    private PageDirectory pageDirectory;

    @Column(name = "LocaleId")
    private Integer localeId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "LocaleId", referencedColumnName = "LocaleId", insertable = false, updatable = false)
    private Locale locale;

    @Column(name = "UrlPath", nullable = false, length = 200)
    private String urlPath = "";

    @Column(name = "PageTypeId", nullable = false)
    private int pageTypeId;

    @Convert(converter = Char6Converter.class)
    @Column(name = "CustomEntityDefinitionCode", length = 6)
    private String customEntityDefinitionCode;

    @Column(name = "PublishStatusCode", nullable = false, length = 1)
    private String publishStatusCode = "";

    @Column(name = "PublishDate")
    private LocalDateTime publishDate;

    @Column(name = "LastPublishDate")
    private LocalDateTime lastPublishDate;

    @Column(name = "AccessRuleViolationActionId", nullable = false)
    private int accessRuleViolationActionId;

    @Convert(converter = Char3Converter.class)
    @Column(name = "UserAreaCodeForSignInRedirect", length = 3)
    private String userAreaCodeForSignInRedirect;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "UserAreaCodeForSignInRedirect", referencedColumnName = "UserAreaCode", insertable = false, updatable = false)
    private UserArea userAreaForSignInRedirect;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime createDate;

    @Column(name = "CreatorId", nullable = false)
    private int creatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", referencedColumnName = "UserId", insertable = false, updatable = false)
    private User creator;

    @OneToMany(mappedBy = "page", fetch = FetchType.LAZY)
    private List<PageGroupItem> pageGroupItems = new ArrayList<>();

    @OneToMany(mappedBy = "page", fetch = FetchType.LAZY)
    private List<PageTag> pageTags = new ArrayList<>();

    @OneToMany(mappedBy = "page", fetch = FetchType.LAZY)
    private List<PageVersion> pageVersions = new ArrayList<>();

    @OneToMany(mappedBy = "page", fetch = FetchType.LAZY)
    private List<PagePublishStatusQuery> pagePublishStatusQueries = new ArrayList<>();

    @OneToMany(mappedBy = "page", fetch = FetchType.LAZY)
    private List<PageAccessRule> accessRules = new ArrayList<>();

    /** The primary key, as in GetId() of the source. */
    public int getId() { return pageId; }

    public int getPageId() { return pageId; }
    public void setPageId(int pageId) { this.pageId = pageId; }

    public int getPageDirectoryId() { return pageDirectoryId; }
    public void setPageDirectoryId(int pageDirectoryId) { this.pageDirectoryId = pageDirectoryId; }

    public PageDirectory getPageDirectory() { return pageDirectory; }
    public void setPageDirectory(PageDirectory pageDirectory) { this.pageDirectory = pageDirectory; }

    public Integer getLocaleId() { return localeId; }
    public void setLocaleId(Integer localeId) { this.localeId = localeId; }

    public Locale getLocale() { return locale; }
    public void setLocale(Locale locale) { this.locale = locale; }

    public String getUrlPath() { return urlPath; }
    public void setUrlPath(String urlPath) { this.urlPath = urlPath; }

    public int getPageTypeId() { return pageTypeId; }
    public void setPageTypeId(int pageTypeId) { this.pageTypeId = pageTypeId; }

    public String getCustomEntityDefinitionCode() { return customEntityDefinitionCode; }
    public void setCustomEntityDefinitionCode(String customEntityDefinitionCode) { this.customEntityDefinitionCode = customEntityDefinitionCode; }

    public String getPublishStatusCode() { return publishStatusCode; }
    public void setPublishStatusCode(String publishStatusCode) { this.publishStatusCode = publishStatusCode; }

    public LocalDateTime getPublishDate() { return publishDate; }
    public void setPublishDate(LocalDateTime publishDate) { this.publishDate = publishDate; }

    public LocalDateTime getLastPublishDate() { return lastPublishDate; }
    public void setLastPublishDate(LocalDateTime lastPublishDate) { this.lastPublishDate = lastPublishDate; }

    public int getAccessRuleViolationActionId() { return accessRuleViolationActionId; }
    public void setAccessRuleViolationActionId(int accessRuleViolationActionId) { this.accessRuleViolationActionId = accessRuleViolationActionId; }

    public String getUserAreaCodeForSignInRedirect() { return userAreaCodeForSignInRedirect; }
    public void setUserAreaCodeForSignInRedirect(String userAreaCodeForSignInRedirect) { this.userAreaCodeForSignInRedirect = userAreaCodeForSignInRedirect; }

    public UserArea getUserAreaForSignInRedirect() { return userAreaForSignInRedirect; }
    public void setUserAreaForSignInRedirect(UserArea userAreaForSignInRedirect) { this.userAreaForSignInRedirect = userAreaForSignInRedirect; }

    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }

    public int getCreatorId() { return creatorId; }
    public void setCreatorId(int creatorId) { this.creatorId = creatorId; }

    public User getCreator() { return creator; }
    public void setCreator(User creator) { this.creator = creator; }

    public List<PageGroupItem> getPageGroupItems() { return pageGroupItems; }
    public void setPageGroupItems(List<PageGroupItem> pageGroupItems) { this.pageGroupItems = pageGroupItems; }

    public List<PageTag> getPageTags() { return pageTags; }
    public void setPageTags(List<PageTag> pageTags) { this.pageTags = pageTags; }

    public List<PageVersion> getPageVersions() { return pageVersions; }
    public void setPageVersions(List<PageVersion> pageVersions) { this.pageVersions = pageVersions; }

    public List<PagePublishStatusQuery> getPagePublishStatusQueries() { return pagePublishStatusQueries; }
    public void setPagePublishStatusQueries(List<PagePublishStatusQuery> pagePublishStatusQueries) { this.pagePublishStatusQueries = pagePublishStatusQueries; }

    public List<PageAccessRule> getAccessRules() { return accessRules; }
    public void setAccessRules(List<PageAccessRule> accessRules) { this.accessRules = accessRules; }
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
    @Column(name = "PageAccessRuleId", nullable = false)
    private int pageAccessRuleId;

    @Column(name = "PageId", nullable = false)
    private int pageId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageId", referencedColumnName = "PageId", insertable = false, updatable = false)
    private Page page;

    @Convert(converter = Char3Converter.class)
    @Column(name = "UserAreaCode", nullable = false, length = 3)
    private String userAreaCode = "";

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "UserAreaCode", referencedColumnName = "UserAreaCode", insertable = false, updatable = false)
    private UserArea userArea;

    @Column(name = "RoleId")
    private Integer roleId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "RoleId", referencedColumnName = "RoleId", insertable = false, updatable = false)
    private Role role;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime createDate;

    @Column(name = "CreatorId", nullable = false)
    private int creatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", referencedColumnName = "UserId", insertable = false, updatable = false)
    private User creator;

    /** The primary key, as in GetId() of the source. */
    public int getId() { return pageAccessRuleId; }

    public int getPageAccessRuleId() { return pageAccessRuleId; }
    public void setPageAccessRuleId(int pageAccessRuleId) { this.pageAccessRuleId = pageAccessRuleId; }

    public int getPageId() { return pageId; }
    public void setPageId(int pageId) { this.pageId = pageId; }

    public Page getPage() { return page; }
    public void setPage(Page page) { this.page = page; }

    public String getUserAreaCode() { return userAreaCode; }
    public void setUserAreaCode(String userAreaCode) { this.userAreaCode = userAreaCode; }

    public UserArea getUserArea() { return userArea; }
    public void setUserArea(UserArea userArea) { this.userArea = userArea; }

    public Integer getRoleId() { return roleId; }
    public void setRoleId(Integer roleId) { this.roleId = roleId; }

    public Role getRole() { return role; }
    public void setRole(Role role) { this.role = role; }

    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }

    public int getCreatorId() { return creatorId; }
    public void setCreatorId(int creatorId) { this.creatorId = creatorId; }

    public User getCreator() { return creator; }
    public void setCreator(User creator) { this.creator = creator; }
}
```

FILE: PageBlockType.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "PageBlockType", schema = "{{schema}}")
public class PageBlockType {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageBlockTypeId", nullable = false)
    private int pageBlockTypeId;

    @Column(name = "Name", nullable = false, length = 50)
    private String name = "";

    @Column(name = "Description")
    private String description;

    @Column(name = "FileName", nullable = false, length = 50)
    private String fileName = "";

    @Column(name = "IsArchived", nullable = false)
    private boolean isArchived;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime createDate;

    @Column(name = "UpdateDate", nullable = false)
    private LocalDateTime updateDate;

    @OneToMany(mappedBy = "pageBlockType", fetch = FetchType.LAZY)
    private List<PageBlockTypeTemplate> pageBlockTemplates = new ArrayList<>();

    @OneToMany(mappedBy = "pageBlockType", fetch = FetchType.LAZY)
    private List<PageVersionBlock> pageVersionBlocks = new ArrayList<>();

    public int getPageBlockTypeId() { return pageBlockTypeId; }
    public void setPageBlockTypeId(int pageBlockTypeId) { this.pageBlockTypeId = pageBlockTypeId; }

    public String getName() { return name; }
    public void setName(String name) { this.name = name; }

    public String getDescription() { return description; }
    public void setDescription(String description) { this.description = description; }

    public String getFileName() { return fileName; }
    public void setFileName(String fileName) { this.fileName = fileName; }

    public boolean getIsArchived() { return isArchived; }
    public void setIsArchived(boolean isArchived) { this.isArchived = isArchived; }

    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }

    public LocalDateTime getUpdateDate() { return updateDate; }
    public void setUpdateDate(LocalDateTime updateDate) { this.updateDate = updateDate; }

    public List<PageBlockTypeTemplate> getPageBlockTemplates() { return pageBlockTemplates; }
    public void setPageBlockTemplates(List<PageBlockTypeTemplate> pageBlockTemplates) { this.pageBlockTemplates = pageBlockTemplates; }

    public List<PageVersionBlock> getPageVersionBlocks() { return pageVersionBlocks; }
    public void setPageVersionBlocks(List<PageVersionBlock> pageVersionBlocks) { this.pageVersionBlocks = pageVersionBlocks; }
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
    @Column(name = "PageBlockTypeTemplateId", nullable = false)
    private int pageBlockTypeTemplateId;

    @Column(name = "PageBlockTypeId", nullable = false)
    private int pageBlockTypeId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageBlockTypeId", referencedColumnName = "PageBlockTypeId", insertable = false, updatable = false)
    private PageBlockType pageBlockType;

    @Column(name = "Name", nullable = false, length = 50)
    private String name = "";

    @Column(name = "Description")
    private String description;

    @Column(name = "FileName", nullable = false, length = 50)
    private String fileName = "";

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime createDate;

    public int getPageBlockTypeTemplateId() { return pageBlockTypeTemplateId; }
    public void setPageBlockTypeTemplateId(int pageBlockTypeTemplateId) { this.pageBlockTypeTemplateId = pageBlockTypeTemplateId; }

    public int getPageBlockTypeId() { return pageBlockTypeId; }
    public void setPageBlockTypeId(int pageBlockTypeId) { this.pageBlockTypeId = pageBlockTypeId; }

    public PageBlockType getPageBlockType() { return pageBlockType; }
    public void setPageBlockType(PageBlockType pageBlockType) { this.pageBlockType = pageBlockType; }

    public String getName() { return name; }
    public void setName(String name) { this.name = name; }

    public String getDescription() { return description; }
    public void setDescription(String description) { this.description = description; }

    public String getFileName() { return fileName; }
    public void setFileName(String fileName) { this.fileName = fileName; }

    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
}
```

FILE: PageDirectory.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "PageDirectory", schema = "{{schema}}")
public class PageDirectory {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageDirectoryId", nullable = false)
    private int pageDirectoryId;

    @Column(name = "ParentPageDirectoryId")
    private Integer parentPageDirectoryId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "ParentPageDirectoryId", referencedColumnName = "PageDirectoryId", insertable = false, updatable = false)
    private PageDirectory parentPageDirectory;

    @Column(name = "Name", length = 200)
    private String name;

    @Column(name = "UrlPath", nullable = false, length = 200)
    private String urlPath = "";

    /** The column is nullable in the database, so the wrapper type is used. */
    @Column(name = "AccessRuleViolationActionId")
    private Integer accessRuleViolationActionId;

    @Convert(converter = Char3Converter.class)
    @Column(name = "UserAreaCodeForSignInRedirect", length = 3)
    private String userAreaCodeForSignInRedirect;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "UserAreaCodeForSignInRedirect", referencedColumnName = "UserAreaCode", insertable = false, updatable = false)
    private UserArea userAreaForSignInRedirect;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime createDate;

    @Column(name = "CreatorId", nullable = false)
    private int creatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", referencedColumnName = "UserId", insertable = false, updatable = false)
    private User creator;

    @OneToMany(mappedBy = "pageDirectory", fetch = FetchType.LAZY)
    private List<Page> pages = new ArrayList<>();

    @OneToMany(mappedBy = "parentPageDirectory", fetch = FetchType.LAZY)
    private List<PageDirectory> childPageDirectories = new ArrayList<>();

    @OneToMany(mappedBy = "pageDirectory", fetch = FetchType.LAZY)
    private List<PageDirectoryLocale> pageDirectoryLocales = new ArrayList<>();

    @OneToMany(mappedBy = "pageDirectory", fetch = FetchType.LAZY)
    private List<PageDirectoryAccessRule> accessRules = new ArrayList<>();

    @OneToMany(mappedBy = "descendantPageDirectory", fetch = FetchType.LAZY)
    private List<PageDirectoryClosure> ancestorPageDirectories = new ArrayList<>();

    @OneToMany(mappedBy = "ancestorPageDirectory", fetch = FetchType.LAZY)
    private List<PageDirectoryClosure> descendantPageDirectories = new ArrayList<>();

    @OneToOne(mappedBy = "pageDirectory", fetch = FetchType.LAZY)
    private PageDirectoryPath pageDirectoryPath;

    /** The primary key, as in GetId() of the source. */
    public int getId() { return pageDirectoryId; }

    public int getPageDirectoryId() { return pageDirectoryId; }
    public void setPageDirectoryId(int pageDirectoryId) { this.pageDirectoryId = pageDirectoryId; }

    public Integer getParentPageDirectoryId() { return parentPageDirectoryId; }
    public void setParentPageDirectoryId(Integer parentPageDirectoryId) { this.parentPageDirectoryId = parentPageDirectoryId; }

    public PageDirectory getParentPageDirectory() { return parentPageDirectory; }
    public void setParentPageDirectory(PageDirectory parentPageDirectory) { this.parentPageDirectory = parentPageDirectory; }

    public String getName() { return name; }
    public void setName(String name) { this.name = name; }

    public String getUrlPath() { return urlPath; }
    public void setUrlPath(String urlPath) { this.urlPath = urlPath; }

    public Integer getAccessRuleViolationActionId() { return accessRuleViolationActionId; }
    public void setAccessRuleViolationActionId(Integer accessRuleViolationActionId) { this.accessRuleViolationActionId = accessRuleViolationActionId; }

    public String getUserAreaCodeForSignInRedirect() { return userAreaCodeForSignInRedirect; }
    public void setUserAreaCodeForSignInRedirect(String userAreaCodeForSignInRedirect) { this.userAreaCodeForSignInRedirect = userAreaCodeForSignInRedirect; }

    public UserArea getUserAreaForSignInRedirect() { return userAreaForSignInRedirect; }
    public void setUserAreaForSignInRedirect(UserArea userAreaForSignInRedirect) { this.userAreaForSignInRedirect = userAreaForSignInRedirect; }

    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }

    public int getCreatorId() { return creatorId; }
    public void setCreatorId(int creatorId) { this.creatorId = creatorId; }

    public User getCreator() { return creator; }
    public void setCreator(User creator) { this.creator = creator; }

    public List<Page> getPages() { return pages; }
    public void setPages(List<Page> pages) { this.pages = pages; }

    public List<PageDirectory> getChildPageDirectories() { return childPageDirectories; }
    public void setChildPageDirectories(List<PageDirectory> childPageDirectories) { this.childPageDirectories = childPageDirectories; }

    public List<PageDirectoryLocale> getPageDirectoryLocales() { return pageDirectoryLocales; }
    public void setPageDirectoryLocales(List<PageDirectoryLocale> pageDirectoryLocales) { this.pageDirectoryLocales = pageDirectoryLocales; }

    public List<PageDirectoryAccessRule> getAccessRules() { return accessRules; }
    public void setAccessRules(List<PageDirectoryAccessRule> accessRules) { this.accessRules = accessRules; }

    public List<PageDirectoryClosure> getAncestorPageDirectories() { return ancestorPageDirectories; }
    public void setAncestorPageDirectories(List<PageDirectoryClosure> ancestorPageDirectories) { this.ancestorPageDirectories = ancestorPageDirectories; }

    public List<PageDirectoryClosure> getDescendantPageDirectories() { return descendantPageDirectories; }
    public void setDescendantPageDirectories(List<PageDirectoryClosure> descendantPageDirectories) { this.descendantPageDirectories = descendantPageDirectories; }

    public PageDirectoryPath getPageDirectoryPath() { return pageDirectoryPath; }
    public void setPageDirectoryPath(PageDirectoryPath pageDirectoryPath) { this.pageDirectoryPath = pageDirectoryPath; }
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
    @Column(name = "PageDirectoryAccessRuleId", nullable = false)
    private int pageDirectoryAccessRuleId;

    @Column(name = "PageDirectoryId", nullable = false)
    private int pageDirectoryId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageDirectoryId", referencedColumnName = "PageDirectoryId", insertable = false, updatable = false)
    private PageDirectory pageDirectory;

    @Convert(converter = Char3Converter.class)
    @Column(name = "UserAreaCode", nullable = false, length = 3)
    private String userAreaCode = "";

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "UserAreaCode", referencedColumnName = "UserAreaCode", insertable = false, updatable = false)
    private UserArea userArea;

    @Column(name = "RoleId")
    private Integer roleId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "RoleId", referencedColumnName = "RoleId", insertable = false, updatable = false)
    private Role role;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime createDate;

    @Column(name = "CreatorId", nullable = false)
    private int creatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", referencedColumnName = "UserId", insertable = false, updatable = false)
    private User creator;

    /** The primary key, as in GetId() of the source. */
    public int getId() { return pageDirectoryAccessRuleId; }

    public int getPageDirectoryAccessRuleId() { return pageDirectoryAccessRuleId; }
    public void setPageDirectoryAccessRuleId(int pageDirectoryAccessRuleId) { this.pageDirectoryAccessRuleId = pageDirectoryAccessRuleId; }

    public int getPageDirectoryId() { return pageDirectoryId; }
    public void setPageDirectoryId(int pageDirectoryId) { this.pageDirectoryId = pageDirectoryId; }

    public PageDirectory getPageDirectory() { return pageDirectory; }
    public void setPageDirectory(PageDirectory pageDirectory) { this.pageDirectory = pageDirectory; }

    public String getUserAreaCode() { return userAreaCode; }
    public void setUserAreaCode(String userAreaCode) { this.userAreaCode = userAreaCode; }

    public UserArea getUserArea() { return userArea; }
    public void setUserArea(UserArea userArea) { this.userArea = userArea; }

    public Integer getRoleId() { return roleId; }
    public void setRoleId(Integer roleId) { this.roleId = roleId; }

    public Role getRole() { return role; }
    public void setRole(Role role) { this.role = role; }

    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }

    public int getCreatorId() { return creatorId; }
    public void setCreatorId(int creatorId) { this.creatorId = creatorId; }

    public User getCreator() { return creator; }
    public void setCreator(User creator) { this.creator = creator; }
}
```

FILE: PageDirectoryClosureId.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import java.io.Serializable;
import java.util.Objects;

public class PageDirectoryClosureId implements Serializable {

    private static final long serialVersionUID = 1L;

    private int ancestorPageDirectoryId;
    private int descendantPageDirectoryId;

    public PageDirectoryClosureId() {
    }

    public PageDirectoryClosureId(int ancestorPageDirectoryId, int descendantPageDirectoryId) {
        this.ancestorPageDirectoryId = ancestorPageDirectoryId;
        this.descendantPageDirectoryId = descendantPageDirectoryId;
    }

    public int getAncestorPageDirectoryId() { return ancestorPageDirectoryId; }
    public void setAncestorPageDirectoryId(int ancestorPageDirectoryId) { this.ancestorPageDirectoryId = ancestorPageDirectoryId; }

    public int getDescendantPageDirectoryId() { return descendantPageDirectoryId; }
    public void setDescendantPageDirectoryId(int descendantPageDirectoryId) { this.descendantPageDirectoryId = descendantPageDirectoryId; }

    @Override
    public boolean equals(Object o) {
        return o instanceof PageDirectoryClosureId other
            && ancestorPageDirectoryId == other.ancestorPageDirectoryId
            && descendantPageDirectoryId == other.descendantPageDirectoryId;
    }

    @Override
    public int hashCode() {
        return Objects.hash(ancestorPageDirectoryId, descendantPageDirectoryId);
    }
}
```

FILE: PageDirectoryClosure.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;

@Entity
@Table(name = "PageDirectoryClosure", schema = "{{schema}}")
@IdClass(PageDirectoryClosureId.class)
public class PageDirectoryClosure {

    @Id
    @Column(name = "AncestorPageDirectoryId", nullable = false)
    private int ancestorPageDirectoryId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "AncestorPageDirectoryId", referencedColumnName = "PageDirectoryId", insertable = false, updatable = false)
    private PageDirectory ancestorPageDirectory;

    @Id
    @Column(name = "DescendantPageDirectoryId", nullable = false)
    private int descendantPageDirectoryId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "DescendantPageDirectoryId", referencedColumnName = "PageDirectoryId", insertable = false, updatable = false)
    private PageDirectory descendantPageDirectory;

    @Column(name = "Distance", nullable = false)
    private int distance;

    public int getAncestorPageDirectoryId() { return ancestorPageDirectoryId; }
    public void setAncestorPageDirectoryId(int ancestorPageDirectoryId) { this.ancestorPageDirectoryId = ancestorPageDirectoryId; }

    public PageDirectory getAncestorPageDirectory() { return ancestorPageDirectory; }
    public void setAncestorPageDirectory(PageDirectory ancestorPageDirectory) { this.ancestorPageDirectory = ancestorPageDirectory; }

    public int getDescendantPageDirectoryId() { return descendantPageDirectoryId; }
    public void setDescendantPageDirectoryId(int descendantPageDirectoryId) { this.descendantPageDirectoryId = descendantPageDirectoryId; }

    public PageDirectory getDescendantPageDirectory() { return descendantPageDirectory; }
    public void setDescendantPageDirectory(PageDirectory descendantPageDirectory) { this.descendantPageDirectory = descendantPageDirectory; }

    public int getDistance() { return distance; }
    public void setDistance(int distance) { this.distance = distance; }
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
    @Column(name = "PageDirectoryLocaleId", nullable = false)
    private int pageDirectoryLocaleId;

    @Column(name = "PageDirectoryId", nullable = false)
    private int pageDirectoryId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageDirectoryId", referencedColumnName = "PageDirectoryId", insertable = false, updatable = false)
    private PageDirectory pageDirectory;

    @Column(name = "LocaleId", nullable = false)
    private int localeId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "LocaleId", referencedColumnName = "LocaleId", insertable = false, updatable = false)
    private Locale locale;

    @Column(name = "UrlPath", nullable = false, length = 64)
    private String urlPath = "";

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime createDate;

    @Column(name = "CreatorId", nullable = false)
    private int creatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", referencedColumnName = "UserId", insertable = false, updatable = false)
    private User creator;

    public int getPageDirectoryLocaleId() { return pageDirectoryLocaleId; }
    public void setPageDirectoryLocaleId(int pageDirectoryLocaleId) { this.pageDirectoryLocaleId = pageDirectoryLocaleId; }

    public int getPageDirectoryId() { return pageDirectoryId; }
    public void setPageDirectoryId(int pageDirectoryId) { this.pageDirectoryId = pageDirectoryId; }

    public PageDirectory getPageDirectory() { return pageDirectory; }
    public void setPageDirectory(PageDirectory pageDirectory) { this.pageDirectory = pageDirectory; }

    public int getLocaleId() { return localeId; }
    public void setLocaleId(int localeId) { this.localeId = localeId; }

    public Locale getLocale() { return locale; }
    public void setLocale(Locale locale) { this.locale = locale; }

    public String getUrlPath() { return urlPath; }
    public void setUrlPath(String urlPath) { this.urlPath = urlPath; }

    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }

    public int getCreatorId() { return creatorId; }
    public void setCreatorId(int creatorId) { this.creatorId = creatorId; }

    public User getCreator() { return creator; }
    public void setCreator(User creator) { this.creator = creator; }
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
    private int pageDirectoryId;

    @OneToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageDirectoryId", referencedColumnName = "PageDirectoryId", insertable = false, updatable = false)
    private PageDirectory pageDirectory;

    @Column(name = "Depth", nullable = false)
    private int depth;

    @Column(name = "FullUrlPath", nullable = false)
    private String fullUrlPath = "";

    public int getPageDirectoryId() { return pageDirectoryId; }
    public void setPageDirectoryId(int pageDirectoryId) { this.pageDirectoryId = pageDirectoryId; }

    public PageDirectory getPageDirectory() { return pageDirectory; }
    public void setPageDirectory(PageDirectory pageDirectory) { this.pageDirectory = pageDirectory; }

    public int getDepth() { return depth; }
    public void setDepth(int depth) { this.depth = depth; }

    public String getFullUrlPath() { return fullUrlPath; }
    public void setFullUrlPath(String fullUrlPath) { this.fullUrlPath = fullUrlPath; }
}
```

FILE: PageGroup.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "PageGroup", schema = "{{schema}}")
public class PageGroup {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageGroupId", nullable = false)
    private int pageGroupId;

    @Column(name = "GroupName", nullable = false, length = 64)
    private String groupName = "";

    @Column(name = "ParentPageGroupId")
    private Integer parentGroupId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "ParentPageGroupId", referencedColumnName = "PageGroupId", insertable = false, updatable = false)
    private PageGroup parentPageGroup;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime createDate;

    @Column(name = "CreatorId", nullable = false)
    private int creatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", referencedColumnName = "UserId", insertable = false, updatable = false)
    private User creator;

    @OneToMany(mappedBy = "pageGroup", fetch = FetchType.LAZY)
    private List<PageGroupItem> pageGroupItems = new ArrayList<>();

    @OneToMany(mappedBy = "parentPageGroup", fetch = FetchType.LAZY)
    private List<PageGroup> childPageGroups = new ArrayList<>();

    public int getPageGroupId() { return pageGroupId; }
    public void setPageGroupId(int pageGroupId) { this.pageGroupId = pageGroupId; }

    public String getGroupName() { return groupName; }
    public void setGroupName(String groupName) { this.groupName = groupName; }

    public Integer getParentGroupId() { return parentGroupId; }
    public void setParentGroupId(Integer parentGroupId) { this.parentGroupId = parentGroupId; }

    public PageGroup getParentPageGroup() { return parentPageGroup; }
    public void setParentPageGroup(PageGroup parentPageGroup) { this.parentPageGroup = parentPageGroup; }

    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }

    public int getCreatorId() { return creatorId; }
    public void setCreatorId(int creatorId) { this.creatorId = creatorId; }

    public User getCreator() { return creator; }
    public void setCreator(User creator) { this.creator = creator; }

    public List<PageGroupItem> getPageGroupItems() { return pageGroupItems; }
    public void setPageGroupItems(List<PageGroupItem> pageGroupItems) { this.pageGroupItems = pageGroupItems; }

    public List<PageGroup> getChildPageGroups() { return childPageGroups; }
    public void setChildPageGroups(List<PageGroup> childPageGroups) { this.childPageGroups = childPageGroups; }
}
```

FILE: PageGroupItemId.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import java.io.Serializable;
import java.util.Objects;

public class PageGroupItemId implements Serializable {

    private static final long serialVersionUID = 1L;

    private int pageId;
    private int pageGroupId;

    public PageGroupItemId() {
    }

    public PageGroupItemId(int pageId, int pageGroupId) {
        this.pageId = pageId;
        this.pageGroupId = pageGroupId;
    }

    public int getPageId() { return pageId; }
    public void setPageId(int pageId) { this.pageId = pageId; }

    public int getPageGroupId() { return pageGroupId; }
    public void setPageGroupId(int pageGroupId) { this.pageGroupId = pageGroupId; }

    @Override
    public boolean equals(Object o) {
        return o instanceof PageGroupItemId other
            && pageId == other.pageId
            && pageGroupId == other.pageGroupId;
    }

    @Override
    public int hashCode() {
        return Objects.hash(pageId, pageGroupId);
    }
}
```

FILE: PageGroupItem.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@Table(name = "PageGroupItem", schema = "{{schema}}")
@IdClass(PageGroupItemId.class)
public class PageGroupItem {

    @Id
    @Column(name = "PageId", nullable = false)
    private int pageId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageId", referencedColumnName = "PageId", insertable = false, updatable = false)
    private Page page;

    @Id
    @Column(name = "PageGroupId", nullable = false)
    private int pageGroupId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageGroupId", referencedColumnName = "PageGroupId", insertable = false, updatable = false)
    private PageGroup pageGroup;

    @Column(name = "Ordering", nullable = false)
    private int ordering;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime createDate;

    @Column(name = "CreatorId", nullable = false)
    private int creatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", referencedColumnName = "UserId", insertable = false, updatable = false)
    private User creator;

    public int getPageId() { return pageId; }
    public void setPageId(int pageId) { this.pageId = pageId; }

    public Page getPage() { return page; }
    public void setPage(Page page) { this.page = page; }

    public int getPageGroupId() { return pageGroupId; }
    public void setPageGroupId(int pageGroupId) { this.pageGroupId = pageGroupId; }

    public PageGroup getPageGroup() { return pageGroup; }
    public void setPageGroup(PageGroup pageGroup) { this.pageGroup = pageGroup; }

    public int getOrdering() { return ordering; }
    public void setOrdering(int ordering) { this.ordering = ordering; }

    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }

    public int getCreatorId() { return creatorId; }
    public void setCreatorId(int creatorId) { this.creatorId = creatorId; }

    public User getCreator() { return creator; }
    public void setCreator(User creator) { this.creator = creator; }
}
```

FILE: PagePublishStatusQueryId.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import java.io.Serializable;
import java.util.Objects;

public class PagePublishStatusQueryId implements Serializable {

    private static final long serialVersionUID = 1L;

    private int pageId;
    private short publishStatusQueryId;

    public PagePublishStatusQueryId() {
    }

    public PagePublishStatusQueryId(int pageId, short publishStatusQueryId) {
        this.pageId = pageId;
        this.publishStatusQueryId = publishStatusQueryId;
    }

    public int getPageId() { return pageId; }
    public void setPageId(int pageId) { this.pageId = pageId; }

    public short getPublishStatusQueryId() { return publishStatusQueryId; }
    public void setPublishStatusQueryId(short publishStatusQueryId) { this.publishStatusQueryId = publishStatusQueryId; }

    @Override
    public boolean equals(Object o) {
        return o instanceof PagePublishStatusQueryId other
            && pageId == other.pageId
            && publishStatusQueryId == other.publishStatusQueryId;
    }

    @Override
    public int hashCode() {
        return Objects.hash(pageId, publishStatusQueryId);
    }
}
```

FILE: PagePublishStatusQuery.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import org.eclipse.persistence.annotations.IdValidation;
import org.eclipse.persistence.annotations.PrimaryKey;

/** Zero is a valid value of PublishStatusQueryId, so only null is refused as a key value. */
@Entity
@Table(name = "PagePublishStatusQuery", schema = "{{schema}}")
@IdClass(PagePublishStatusQueryId.class)
@PrimaryKey(validation = IdValidation.NULL)
public class PagePublishStatusQuery {

    @Id
    @Column(name = "PageId", nullable = false)
    private int pageId;

    @Id
    @Column(name = "PublishStatusQueryId", nullable = false)
    private short publishStatusQueryId;

    @Column(name = "PageVersionId", nullable = false)
    private int pageVersionId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageId", referencedColumnName = "PageId", insertable = false, updatable = false)
    private Page page;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageVersionId", referencedColumnName = "PageVersionId", insertable = false, updatable = false)
    private PageVersion pageVersion;

    public int getPageId() { return pageId; }
    public void setPageId(int pageId) { this.pageId = pageId; }

    public short getPublishStatusQueryId() { return publishStatusQueryId; }
    public void setPublishStatusQueryId(short publishStatusQueryId) { this.publishStatusQueryId = publishStatusQueryId; }

    public int getPageVersionId() { return pageVersionId; }
    public void setPageVersionId(int pageVersionId) { this.pageVersionId = pageVersionId; }

    public Page getPage() { return page; }
    public void setPage(Page page) { this.page = page; }

    public PageVersion getPageVersion() { return pageVersion; }
    public void setPageVersion(PageVersion pageVersion) { this.pageVersion = pageVersion; }
}
```

FILE: PageTagId.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import java.io.Serializable;
import java.util.Objects;

public class PageTagId implements Serializable {

    private static final long serialVersionUID = 1L;

    private int pageId;
    private int tagId;

    public PageTagId() {
    }

    public PageTagId(int pageId, int tagId) {
        this.pageId = pageId;
        this.tagId = tagId;
    }

    public int getPageId() { return pageId; }
    public void setPageId(int pageId) { this.pageId = pageId; }

    public int getTagId() { return tagId; }
    public void setTagId(int tagId) { this.tagId = tagId; }

    @Override
    public boolean equals(Object o) {
        return o instanceof PageTagId other
            && pageId == other.pageId
            && tagId == other.tagId;
    }

    @Override
    public int hashCode() {
        return Objects.hash(pageId, tagId);
    }
}
```

FILE: PageTag.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@Table(name = "PageTag", schema = "{{schema}}")
@IdClass(PageTagId.class)
public class PageTag {

    @Id
    @Column(name = "PageId", nullable = false)
    private int pageId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageId", referencedColumnName = "PageId", insertable = false, updatable = false)
    private Page page;

    @Id
    @Column(name = "TagId", nullable = false)
    private int tagId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "TagId", referencedColumnName = "TagId", insertable = false, updatable = false)
    private Tag tag;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime createDate;

    @Column(name = "CreatorId", nullable = false)
    private int creatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", referencedColumnName = "UserId", insertable = false, updatable = false)
    private User creator;

    public int getPageId() { return pageId; }
    public void setPageId(int pageId) { this.pageId = pageId; }

    public Page getPage() { return page; }
    public void setPage(Page page) { this.page = page; }

    public int getTagId() { return tagId; }
    public void setTagId(int tagId) { this.tagId = tagId; }

    public Tag getTag() { return tag; }
    public void setTag(Tag tag) { this.tag = tag; }

    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }

    public int getCreatorId() { return creatorId; }
    public void setCreatorId(int creatorId) { this.creatorId = creatorId; }

    public User getCreator() { return creator; }
    public void setCreator(User creator) { this.creator = creator; }
}
```

FILE: PageTemplate.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "PageTemplate", schema = "{{schema}}")
public class PageTemplate {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageTemplateId", nullable = false)
    private int pageTemplateId;

    @Column(name = "PageTypeId", nullable = false)
    private int pageTypeId;

    @Column(name = "FileName", nullable = false, length = 100)
    private String fileName = "";

    @Column(name = "FullPath", nullable = false, length = 400)
    private String fullPath = "";

    @Column(name = "Name", nullable = false, length = 100)
    private String name = "";

    @Column(name = "Description")
    private String description;

    @Convert(converter = Char6Converter.class)
    @Column(name = "CustomEntityDefinitionCode", length = 6)
    private String customEntityDefinitionCode;

    @Column(name = "CustomEntityModelType", length = 400)
    private String customEntityModelType;

    @Column(name = "IsArchived", nullable = false)
    private boolean isArchived;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime createDate;

    @Column(name = "UpdateDate", nullable = false)
    private LocalDateTime updateDate;

    @OneToMany(mappedBy = "pageTemplate", fetch = FetchType.LAZY)
    private List<PageTemplateRegion> pageTemplateRegions = new ArrayList<>();

    @OneToMany(mappedBy = "pageTemplate", fetch = FetchType.LAZY)
    private List<PageVersion> pageVersions = new ArrayList<>();

    /** Whether a custom entity definition code is set, as in IsCustomEntityTemplate() of the source. */
    public boolean isCustomEntityTemplate() {
        return customEntityDefinitionCode != null && !customEntityDefinitionCode.isBlank();
    }

    public int getPageTemplateId() { return pageTemplateId; }
    public void setPageTemplateId(int pageTemplateId) { this.pageTemplateId = pageTemplateId; }

    public int getPageTypeId() { return pageTypeId; }
    public void setPageTypeId(int pageTypeId) { this.pageTypeId = pageTypeId; }

    public String getFileName() { return fileName; }
    public void setFileName(String fileName) { this.fileName = fileName; }

    public String getFullPath() { return fullPath; }
    public void setFullPath(String fullPath) { this.fullPath = fullPath; }

    public String getName() { return name; }
    public void setName(String name) { this.name = name; }

    public String getDescription() { return description; }
    public void setDescription(String description) { this.description = description; }

    public String getCustomEntityDefinitionCode() { return customEntityDefinitionCode; }
    public void setCustomEntityDefinitionCode(String customEntityDefinitionCode) { this.customEntityDefinitionCode = customEntityDefinitionCode; }

    public String getCustomEntityModelType() { return customEntityModelType; }
    public void setCustomEntityModelType(String customEntityModelType) { this.customEntityModelType = customEntityModelType; }

    public boolean getIsArchived() { return isArchived; }
    public void setIsArchived(boolean isArchived) { this.isArchived = isArchived; }

    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }

    public LocalDateTime getUpdateDate() { return updateDate; }
    public void setUpdateDate(LocalDateTime updateDate) { this.updateDate = updateDate; }

    public List<PageTemplateRegion> getPageTemplateRegions() { return pageTemplateRegions; }
    public void setPageTemplateRegions(List<PageTemplateRegion> pageTemplateRegions) { this.pageTemplateRegions = pageTemplateRegions; }

    public List<PageVersion> getPageVersions() { return pageVersions; }
    public void setPageVersions(List<PageVersion> pageVersions) { this.pageVersions = pageVersions; }
}
```

FILE: PageTemplateRegion.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "PageTemplateRegion", schema = "{{schema}}")
public class PageTemplateRegion {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageTemplateRegionId", nullable = false)
    private int pageTemplateRegionId;

    @Column(name = "PageTemplateId", nullable = false)
    private int pageTemplateId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageTemplateId", referencedColumnName = "PageTemplateId", insertable = false, updatable = false)
    private PageTemplate pageTemplate;

    @Column(name = "Name", nullable = false, length = 50)
    private String name = "";

    @Column(name = "IsCustomEntityRegion", nullable = false)
    private boolean isCustomEntityRegion;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime createDate;

    @Column(name = "UpdateDate", nullable = false)
    private LocalDateTime updateDate;

    @OneToMany(mappedBy = "pageTemplateRegion", fetch = FetchType.LAZY)
    private List<PageVersionBlock> pageVersionBlocks = new ArrayList<>();

    public int getPageTemplateRegionId() { return pageTemplateRegionId; }
    public void setPageTemplateRegionId(int pageTemplateRegionId) { this.pageTemplateRegionId = pageTemplateRegionId; }

    public int getPageTemplateId() { return pageTemplateId; }
    public void setPageTemplateId(int pageTemplateId) { this.pageTemplateId = pageTemplateId; }

    public PageTemplate getPageTemplate() { return pageTemplate; }
    public void setPageTemplate(PageTemplate pageTemplate) { this.pageTemplate = pageTemplate; }

    public String getName() { return name; }
    public void setName(String name) { this.name = name; }

    public boolean getIsCustomEntityRegion() { return isCustomEntityRegion; }
    public void setIsCustomEntityRegion(boolean isCustomEntityRegion) { this.isCustomEntityRegion = isCustomEntityRegion; }

    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }

    public LocalDateTime getUpdateDate() { return updateDate; }
    public void setUpdateDate(LocalDateTime updateDate) { this.updateDate = updateDate; }

    public List<PageVersionBlock> getPageVersionBlocks() { return pageVersionBlocks; }
    public void setPageVersionBlocks(List<PageVersionBlock> pageVersionBlocks) { this.pageVersionBlocks = pageVersionBlocks; }
}
```

FILE: PageVersion.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "PageVersion", schema = "{{schema}}")
public class PageVersion {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageVersionId", nullable = false)
    private int pageVersionId;

    @Column(name = "PageId", nullable = false)
    private int pageId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageId", referencedColumnName = "PageId", insertable = false, updatable = false)
    private Page page;

    @Column(name = "PageTemplateId", nullable = false)
    private int pageTemplateId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageTemplateId", referencedColumnName = "PageTemplateId", insertable = false, updatable = false)
    private PageTemplate pageTemplate;

    @Column(name = "DisplayVersion", nullable = false)
    private int displayVersion;

    @Column(name = "Title", nullable = false, length = 300)
    private String title = "";

    @Column(name = "MetaDescription", length = 300)
    private String metaDescription;

    @Column(name = "WorkFlowStatusId", nullable = false)
    private int workFlowStatusId;

    @Column(name = "ExcludeFromSitemap", nullable = false)
    private boolean excludeFromSitemap;

    @Column(name = "OpenGraphTitle", length = 300)
    private String openGraphTitle;

    @Column(name = "OpenGraphDescription")
    private String openGraphDescription;

    @Column(name = "OpenGraphImageId")
    private Integer openGraphImageId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "OpenGraphImageId", referencedColumnName = "ImageAssetId", insertable = false, updatable = false)
    private ImageAsset openGraphImageAsset;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime createDate;

    @Column(name = "CreatorId", nullable = false)
    private int creatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", referencedColumnName = "UserId", insertable = false, updatable = false)
    private User creator;

    @OneToMany(mappedBy = "pageVersion", fetch = FetchType.LAZY)
    private List<PagePublishStatusQuery> pagePublishStatusQueries = new ArrayList<>();

    @OneToMany(mappedBy = "pageVersion", fetch = FetchType.LAZY)
    private List<PageVersionBlock> pageVersionBlocks = new ArrayList<>();

    public int getPageVersionId() { return pageVersionId; }
    public void setPageVersionId(int pageVersionId) { this.pageVersionId = pageVersionId; }

    public int getPageId() { return pageId; }
    public void setPageId(int pageId) { this.pageId = pageId; }

    public Page getPage() { return page; }
    public void setPage(Page page) { this.page = page; }

    public int getPageTemplateId() { return pageTemplateId; }
    public void setPageTemplateId(int pageTemplateId) { this.pageTemplateId = pageTemplateId; }

    public PageTemplate getPageTemplate() { return pageTemplate; }
    public void setPageTemplate(PageTemplate pageTemplate) { this.pageTemplate = pageTemplate; }

    public int getDisplayVersion() { return displayVersion; }
    public void setDisplayVersion(int displayVersion) { this.displayVersion = displayVersion; }

    public String getTitle() { return title; }
    public void setTitle(String title) { this.title = title; }

    public String getMetaDescription() { return metaDescription; }
    public void setMetaDescription(String metaDescription) { this.metaDescription = metaDescription; }

    public int getWorkFlowStatusId() { return workFlowStatusId; }
    public void setWorkFlowStatusId(int workFlowStatusId) { this.workFlowStatusId = workFlowStatusId; }

    public boolean getExcludeFromSitemap() { return excludeFromSitemap; }
    public void setExcludeFromSitemap(boolean excludeFromSitemap) { this.excludeFromSitemap = excludeFromSitemap; }

    public String getOpenGraphTitle() { return openGraphTitle; }
    public void setOpenGraphTitle(String openGraphTitle) { this.openGraphTitle = openGraphTitle; }

    public String getOpenGraphDescription() { return openGraphDescription; }
    public void setOpenGraphDescription(String openGraphDescription) { this.openGraphDescription = openGraphDescription; }

    public Integer getOpenGraphImageId() { return openGraphImageId; }
    public void setOpenGraphImageId(Integer openGraphImageId) { this.openGraphImageId = openGraphImageId; }

    public ImageAsset getOpenGraphImageAsset() { return openGraphImageAsset; }
    public void setOpenGraphImageAsset(ImageAsset openGraphImageAsset) { this.openGraphImageAsset = openGraphImageAsset; }

    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }

    public int getCreatorId() { return creatorId; }
    public void setCreatorId(int creatorId) { this.creatorId = creatorId; }

    public User getCreator() { return creator; }
    public void setCreator(User creator) { this.creator = creator; }

    public List<PagePublishStatusQuery> getPagePublishStatusQueries() { return pagePublishStatusQueries; }
    public void setPagePublishStatusQueries(List<PagePublishStatusQuery> pagePublishStatusQueries) { this.pagePublishStatusQueries = pagePublishStatusQueries; }

    public List<PageVersionBlock> getPageVersionBlocks() { return pageVersionBlocks; }
    public void setPageVersionBlocks(List<PageVersionBlock> pageVersionBlocks) { this.pageVersionBlocks = pageVersionBlocks; }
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
    @Column(name = "PageVersionBlockId", nullable = false)
    private int pageVersionBlockId;

    @Column(name = "PageVersionId", nullable = false)
    private int pageVersionId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageVersionId", referencedColumnName = "PageVersionId", insertable = false, updatable = false)
    private PageVersion pageVersion;

    @Column(name = "PageTemplateRegionId", nullable = false)
    private int pageTemplateRegionId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageTemplateRegionId", referencedColumnName = "PageTemplateRegionId", insertable = false, updatable = false)
    private PageTemplateRegion pageTemplateRegion;

    @Column(name = "PageBlockTypeId", nullable = false)
    private int pageBlockTypeId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageBlockTypeId", referencedColumnName = "PageBlockTypeId", insertable = false, updatable = false)
    private PageBlockType pageBlockType;

    @Column(name = "SerializedData", nullable = false)
    private String serializedData = "";

    @Column(name = "Ordering", nullable = false)
    private int ordering;

    @Column(name = "PageBlockTypeTemplateId")
    private Integer pageBlockTypeTemplateId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageBlockTypeTemplateId", referencedColumnName = "PageBlockTypeTemplateId", insertable = false, updatable = false)
    private PageBlockTypeTemplate pageBlockTypeTemplate;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime createDate;

    @Column(name = "CreatorId", nullable = false)
    private int creatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", referencedColumnName = "UserId", insertable = false, updatable = false)
    private User creator;

    @Column(name = "UpdateDate", nullable = false)
    private LocalDateTime updateDate;

    /** The primary key, as in GetVersionBlockId() of the source. */
    public int getVersionBlockId() { return pageVersionBlockId; }

    public int getPageVersionBlockId() { return pageVersionBlockId; }
    public void setPageVersionBlockId(int pageVersionBlockId) { this.pageVersionBlockId = pageVersionBlockId; }

    public int getPageVersionId() { return pageVersionId; }
    public void setPageVersionId(int pageVersionId) { this.pageVersionId = pageVersionId; }

    public PageVersion getPageVersion() { return pageVersion; }
    public void setPageVersion(PageVersion pageVersion) { this.pageVersion = pageVersion; }

    public int getPageTemplateRegionId() { return pageTemplateRegionId; }
    public void setPageTemplateRegionId(int pageTemplateRegionId) { this.pageTemplateRegionId = pageTemplateRegionId; }

    public PageTemplateRegion getPageTemplateRegion() { return pageTemplateRegion; }
    public void setPageTemplateRegion(PageTemplateRegion pageTemplateRegion) { this.pageTemplateRegion = pageTemplateRegion; }

    public int getPageBlockTypeId() { return pageBlockTypeId; }
    public void setPageBlockTypeId(int pageBlockTypeId) { this.pageBlockTypeId = pageBlockTypeId; }

    public PageBlockType getPageBlockType() { return pageBlockType; }
    public void setPageBlockType(PageBlockType pageBlockType) { this.pageBlockType = pageBlockType; }

    public String getSerializedData() { return serializedData; }
    public void setSerializedData(String serializedData) { this.serializedData = serializedData; }

    public int getOrdering() { return ordering; }
    public void setOrdering(int ordering) { this.ordering = ordering; }

    public Integer getPageBlockTypeTemplateId() { return pageBlockTypeTemplateId; }
    public void setPageBlockTypeTemplateId(Integer pageBlockTypeTemplateId) { this.pageBlockTypeTemplateId = pageBlockTypeTemplateId; }

    public PageBlockTypeTemplate getPageBlockTypeTemplate() { return pageBlockTypeTemplate; }
    public void setPageBlockTypeTemplate(PageBlockTypeTemplate pageBlockTypeTemplate) { this.pageBlockTypeTemplate = pageBlockTypeTemplate; }

    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }

    public int getCreatorId() { return creatorId; }
    public void setCreatorId(int creatorId) { this.creatorId = creatorId; }

    public User getCreator() { return creator; }
    public void setCreator(User creator) { this.creator = creator; }

    public LocalDateTime getUpdateDate() { return updateDate; }
    public void setUpdateDate(LocalDateTime updateDate) { this.updateDate = updateDate; }
}
```

FILE: Permission.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "Permission", schema = "{{schema}}")
public class Permission {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PermissionId", nullable = false)
    private int permissionId;

    @Convert(converter = Char6Converter.class)
    @Column(name = "EntityDefinitionCode", length = 6)
    private String entityDefinitionCode;

    @Convert(converter = Char6Converter.class)
    @Column(name = "PermissionCode", nullable = false, length = 6)
    private String permissionCode = "";

    @OneToMany(mappedBy = "permission", fetch = FetchType.LAZY)
    private List<RolePermission> rolePermissions = new ArrayList<>();

    /** Entity definition code and permission code combined, in upper case. */
    public String getUniqueCode() {
        String code = (entityDefinitionCode == null ? "" : entityDefinitionCode)
            + (permissionCode == null ? "" : permissionCode);
        return code.toUpperCase(java.util.Locale.ROOT);
    }

    /** The unique code, or an exception where it is empty. */
    public String getRequiredUniqueCode() {
        String code = getUniqueCode();
        if (code.isEmpty()) {
            throw new IllegalStateException("Unique code for permission with id " + permissionId + " is expected to have a value");
        }
        return code;
    }

    public int getPermissionId() { return permissionId; }
    public void setPermissionId(int permissionId) { this.permissionId = permissionId; }

    public String getEntityDefinitionCode() { return entityDefinitionCode; }
    public void setEntityDefinitionCode(String entityDefinitionCode) { this.entityDefinitionCode = entityDefinitionCode; }

    public String getPermissionCode() { return permissionCode; }
    public void setPermissionCode(String permissionCode) { this.permissionCode = permissionCode; }

    public List<RolePermission> getRolePermissions() { return rolePermissions; }
    public void setRolePermissions(List<RolePermission> rolePermissions) { this.rolePermissions = rolePermissions; }
}
```

FILE: Role.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "Role", schema = "{{schema}}")
public class Role {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "RoleId", nullable = false)
    private int roleId;

    @Column(name = "Title", nullable = false, length = 50)
    private String title = "";

    @Convert(converter = Char3Converter.class)
    @Column(name = "RoleCode", length = 3)
    private String roleCode;

    @Convert(converter = Char3Converter.class)
    @Column(name = "UserAreaCode", nullable = false, length = 3)
    private String userAreaCode = "";

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "UserAreaCode", referencedColumnName = "UserAreaCode", insertable = false, updatable = false)
    private UserArea userArea;

    @OneToMany(mappedBy = "role", fetch = FetchType.LAZY)
    private List<RolePermission> rolePermissions = new ArrayList<>();

    @OneToMany(mappedBy = "role", fetch = FetchType.LAZY)
    private List<PageAccessRule> pageAccessRules = new ArrayList<>();

    @OneToMany(mappedBy = "role", fetch = FetchType.LAZY)
    private List<PageDirectoryAccessRule> pageDirectoryAccessRules = new ArrayList<>();

    public int getRoleId() { return roleId; }
    public void setRoleId(int roleId) { this.roleId = roleId; }

    public String getTitle() { return title; }
    public void setTitle(String title) { this.title = title; }

    public String getRoleCode() { return roleCode; }
    public void setRoleCode(String roleCode) { this.roleCode = roleCode; }

    public String getUserAreaCode() { return userAreaCode; }
    public void setUserAreaCode(String userAreaCode) { this.userAreaCode = userAreaCode; }

    public UserArea getUserArea() { return userArea; }
    public void setUserArea(UserArea userArea) { this.userArea = userArea; }

    public List<RolePermission> getRolePermissions() { return rolePermissions; }
    public void setRolePermissions(List<RolePermission> rolePermissions) { this.rolePermissions = rolePermissions; }

    public List<PageAccessRule> getPageAccessRules() { return pageAccessRules; }
    public void setPageAccessRules(List<PageAccessRule> pageAccessRules) { this.pageAccessRules = pageAccessRules; }

    public List<PageDirectoryAccessRule> getPageDirectoryAccessRules() { return pageDirectoryAccessRules; }
    public void setPageDirectoryAccessRules(List<PageDirectoryAccessRule> pageDirectoryAccessRules) { this.pageDirectoryAccessRules = pageDirectoryAccessRules; }
}
```

FILE: RolePermissionId.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import java.io.Serializable;
import java.util.Objects;

public class RolePermissionId implements Serializable {

    private static final long serialVersionUID = 1L;

    private int roleId;
    private int permissionId;

    public RolePermissionId() {
    }

    public RolePermissionId(int roleId, int permissionId) {
        this.roleId = roleId;
        this.permissionId = permissionId;
    }

    public int getRoleId() { return roleId; }
    public void setRoleId(int roleId) { this.roleId = roleId; }

    public int getPermissionId() { return permissionId; }
    public void setPermissionId(int permissionId) { this.permissionId = permissionId; }

    @Override
    public boolean equals(Object o) {
        return o instanceof RolePermissionId other
            && roleId == other.roleId
            && permissionId == other.permissionId;
    }

    @Override
    public int hashCode() {
        return Objects.hash(roleId, permissionId);
    }
}
```

FILE: RolePermission.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;

@Entity
@Table(name = "RolePermission", schema = "{{schema}}")
@IdClass(RolePermissionId.class)
public class RolePermission {

    @Id
    @Column(name = "RoleId", nullable = false)
    private int roleId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "RoleId", referencedColumnName = "RoleId", insertable = false, updatable = false)
    private Role role;

    @Id
    @Column(name = "PermissionId", nullable = false)
    private int permissionId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PermissionId", referencedColumnName = "PermissionId", insertable = false, updatable = false)
    private Permission permission;

    public int getRoleId() { return roleId; }
    public void setRoleId(int roleId) { this.roleId = roleId; }

    public Role getRole() { return role; }
    public void setRole(Role role) { this.role = role; }

    public int getPermissionId() { return permissionId; }
    public void setPermissionId(int permissionId) { this.permissionId = permissionId; }

    public Permission getPermission() { return permission; }
    public void setPermission(Permission permission) { this.permission = permission; }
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
    @Column(name = "TagId", nullable = false)
    private int tagId;

    @Column(name = "TagText", nullable = false, length = 32)
    private String tagText = "";

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime createDate;

    public int getTagId() { return tagId; }
    public void setTagId(int tagId) { this.tagId = tagId; }

    public String getTagText() { return tagText; }
    public void setTagText(String tagText) { this.tagText = tagText; }

    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
}
```

FILE: User.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.time.LocalDateTime;

/** USER is a reserved word of T-SQL, so the table name is delimited. */
@Entity
@Table(name = "\"User\"", schema = "{{schema}}")
public class User {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "UserId", nullable = false)
    private int userId;

    @Column(name = "FirstName", length = 32)
    private String firstName;

    @Column(name = "LastName", length = 32)
    private String lastName;

    @Column(name = "DisplayName", length = 150)
    private String displayName;

    @Column(name = "Email", length = 150)
    private String email;

    @Column(name = "UniqueEmail", length = 150)
    private String uniqueEmail;

    @Column(name = "Username", nullable = false, length = 150)
    private String username = "";

    @Column(name = "UniqueUsername", nullable = false, length = 150)
    private String uniqueUsername = "";

    @Column(name = "EmailDomainId")
    private Integer emailDomainId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "EmailDomainId", referencedColumnName = "EmailDomainId", insertable = false, updatable = false)
    private EmailDomain emailDomain;

    @Column(name = "Password")
    private String password;

    @Column(name = "PasswordHashVersion")
    private Integer passwordHashVersion;

    @Column(name = "SecurityStamp", nullable = false)
    private String securityStamp = "";

    @Column(name = "DeletedDate")
    private LocalDateTime deletedDate;

    @Column(name = "DeactivatedDate")
    private LocalDateTime deactivatedDate;

    @Column(name = "LastPasswordChangeDate", nullable = false)
    private LocalDateTime lastPasswordChangeDate;

    @Column(name = "LastSignInDate")
    private LocalDateTime lastSignInDate;

    @Column(name = "PreviousSignInDate")
    private LocalDateTime previousSignInDate;

    @Column(name = "RequirePasswordChange", nullable = false)
    private boolean requirePasswordChange;

    @Column(name = "RoleId", nullable = false)
    private int roleId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "RoleId", referencedColumnName = "RoleId", insertable = false, updatable = false)
    private Role role;

    @Convert(converter = Char3Converter.class)
    @Column(name = "UserAreaCode", nullable = false, length = 3)
    private String userAreaCode = "";

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "UserAreaCode", referencedColumnName = "UserAreaCode", insertable = false, updatable = false)
    private UserArea userArea;

    /** The column is nullable in the database, so the wrapper type is used. */
    @Column(name = "IsSystemAccount")
    private Boolean isSystemAccount = Boolean.FALSE;

    @Column(name = "AccountVerifiedDate")
    private LocalDateTime accountVerifiedDate;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime createDate;

    @Column(name = "CreatorId")
    private Integer creatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", referencedColumnName = "UserId", insertable = false, updatable = false)
    private User creator;

    /** Whether the user is neither deleted nor deactivated, as in IsEnabled() of the source. */
    public boolean isEnabled() {
        return deletedDate == null && deactivatedDate == null;
    }

    /** Whether the user is enabled and not the system account, as in CanSignIn() of the source. */
    public boolean canSignIn() {
        return !Boolean.TRUE.equals(isSystemAccount) && deletedDate == null && deactivatedDate == null;
    }

    public int getUserId() { return userId; }
    public void setUserId(int userId) { this.userId = userId; }

    public String getFirstName() { return firstName; }
    public void setFirstName(String firstName) { this.firstName = firstName; }

    public String getLastName() { return lastName; }
    public void setLastName(String lastName) { this.lastName = lastName; }

    public String getDisplayName() { return displayName; }
    public void setDisplayName(String displayName) { this.displayName = displayName; }

    public String getEmail() { return email; }
    public void setEmail(String email) { this.email = email; }

    public String getUniqueEmail() { return uniqueEmail; }
    public void setUniqueEmail(String uniqueEmail) { this.uniqueEmail = uniqueEmail; }

    public String getUsername() { return username; }
    public void setUsername(String username) { this.username = username; }

    public String getUniqueUsername() { return uniqueUsername; }
    public void setUniqueUsername(String uniqueUsername) { this.uniqueUsername = uniqueUsername; }

    public Integer getEmailDomainId() { return emailDomainId; }
    public void setEmailDomainId(Integer emailDomainId) { this.emailDomainId = emailDomainId; }

    public EmailDomain getEmailDomain() { return emailDomain; }
    public void setEmailDomain(EmailDomain emailDomain) { this.emailDomain = emailDomain; }

    public String getPassword() { return password; }
    public void setPassword(String password) { this.password = password; }

    public Integer getPasswordHashVersion() { return passwordHashVersion; }
    public void setPasswordHashVersion(Integer passwordHashVersion) { this.passwordHashVersion = passwordHashVersion; }

    public String getSecurityStamp() { return securityStamp; }
    public void setSecurityStamp(String securityStamp) { this.securityStamp = securityStamp; }

    public LocalDateTime getDeletedDate() { return deletedDate; }
    public void setDeletedDate(LocalDateTime deletedDate) { this.deletedDate = deletedDate; }

    public LocalDateTime getDeactivatedDate() { return deactivatedDate; }
    public void setDeactivatedDate(LocalDateTime deactivatedDate) { this.deactivatedDate = deactivatedDate; }

    public LocalDateTime getLastPasswordChangeDate() { return lastPasswordChangeDate; }
    public void setLastPasswordChangeDate(LocalDateTime lastPasswordChangeDate) { this.lastPasswordChangeDate = lastPasswordChangeDate; }

    public LocalDateTime getLastSignInDate() { return lastSignInDate; }
    public void setLastSignInDate(LocalDateTime lastSignInDate) { this.lastSignInDate = lastSignInDate; }

    public LocalDateTime getPreviousSignInDate() { return previousSignInDate; }
    public void setPreviousSignInDate(LocalDateTime previousSignInDate) { this.previousSignInDate = previousSignInDate; }

    public boolean getRequirePasswordChange() { return requirePasswordChange; }
    public void setRequirePasswordChange(boolean requirePasswordChange) { this.requirePasswordChange = requirePasswordChange; }

    public int getRoleId() { return roleId; }
    public void setRoleId(int roleId) { this.roleId = roleId; }

    public Role getRole() { return role; }
    public void setRole(Role role) { this.role = role; }

    public String getUserAreaCode() { return userAreaCode; }
    public void setUserAreaCode(String userAreaCode) { this.userAreaCode = userAreaCode; }

    public UserArea getUserArea() { return userArea; }
    public void setUserArea(UserArea userArea) { this.userArea = userArea; }

    public Boolean getIsSystemAccount() { return isSystemAccount; }
    public void setIsSystemAccount(Boolean isSystemAccount) { this.isSystemAccount = isSystemAccount; }

    public LocalDateTime getAccountVerifiedDate() { return accountVerifiedDate; }
    public void setAccountVerifiedDate(LocalDateTime accountVerifiedDate) { this.accountVerifiedDate = accountVerifiedDate; }

    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }

    public Integer getCreatorId() { return creatorId; }
    public void setCreatorId(Integer creatorId) { this.creatorId = creatorId; }

    public User getCreator() { return creator; }
    public void setCreator(User creator) { this.creator = creator; }
}
```

FILE: UserArea.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "UserArea", schema = "{{schema}}")
public class UserArea {

    @Id
    @Column(name = "UserAreaCode", nullable = false, length = 3)
    private String userAreaCode = "";

    @Column(name = "Name", length = 20)
    private String name = "";

    @OneToMany(mappedBy = "userArea", fetch = FetchType.LAZY)
    private List<User> users = new ArrayList<>();

    @OneToMany(mappedBy = "userArea", fetch = FetchType.LAZY)
    private List<PageAccessRule> pageAccessRules = new ArrayList<>();

    @OneToMany(mappedBy = "userArea", fetch = FetchType.LAZY)
    private List<PageDirectoryAccessRule> pageDirectoryAccessRules = new ArrayList<>();

    public String getUserAreaCode() { return userAreaCode; }
    public void setUserAreaCode(String userAreaCode) { this.userAreaCode = userAreaCode; }

    public String getName() { return name; }
    public void setName(String name) { this.name = name; }

    public List<User> getUsers() { return users; }
    public void setUsers(List<User> users) { this.users = users; }

    public List<PageAccessRule> getPageAccessRules() { return pageAccessRules; }
    public void setPageAccessRules(List<PageAccessRule> pageAccessRules) { this.pageAccessRules = pageAccessRules; }

    public List<PageDirectoryAccessRule> getPageDirectoryAccessRules() { return pageDirectoryAccessRules; }
    public void setPageDirectoryAccessRules(List<PageDirectoryAccessRule> pageDirectoryAccessRules) { this.pageDirectoryAccessRules = pageDirectoryAccessRules; }
}
```

FILE: AuthenticateUserCredentials.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AuthenticateUserCredentials {

    public static TypedQuery<User> authenticateUserCredentials(EntityManager em, String userAreaCode, String uniqueUsername) {
        String jpql = """
            SELECT u
            FROM User u
            WHERE u.userAreaCode = :userAreaCode
              AND u.isSystemAccount = FALSE
              AND u.deletedDate IS NULL
              AND u.deactivatedDate IS NULL
              AND u.uniqueUsername = :uniqueUsername""";
        return em.createQuery(jpql, User.class)
            .setParameter("userAreaCode", userAreaCode)
            .setParameter("uniqueUsername", uniqueUsername)
            .setMaxResults(1);
    }
}
```

FILE: AuthenticateUserCredentials.jpql | JpqlQuery
```
SELECT u
FROM User u
WHERE u.userAreaCode = :userAreaCode
  AND u.isSystemAccount = FALSE
  AND u.deletedDate IS NULL
  AND u.deactivatedDate IS NULL
  AND u.uniqueUsername = :uniqueUsername
```

FILE: GetAllActiveLocales.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllActiveLocales {

    public static TypedQuery<Locale> getAllActiveLocales(EntityManager em) {
        String jpql = """
            SELECT l
            FROM Locale l
            WHERE l.isActive = TRUE
            ORDER BY l.localeName""";
        return em.createQuery(jpql, Locale.class);
    }
}
```

FILE: GetAllActiveLocales.jpql | JpqlQuery
```
SELECT l
FROM Locale l
WHERE l.isActive = TRUE
ORDER BY l.localeName
```

FILE: GetAllPageBlockTypeSummaries.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllPageBlockTypeSummaries {

    public static TypedQuery<PageBlockType> getAllPageBlockTypeSummaries(EntityManager em) {
        String jpql = """
            SELECT p
            FROM PageBlockType p
            WHERE p.isArchived = FALSE
            ORDER BY p.name""";
        return em.createQuery(jpql, PageBlockType.class)
            .setHint("eclipselink.batch", "p.pageBlockTemplates");
    }
}
```

FILE: GetAllPageBlockTypeSummaries.jpql | JpqlQuery
```
SELECT p
FROM PageBlockType p
WHERE p.isArchived = FALSE
ORDER BY p.name
```

FILE: GetAllPageDirectoryRoutes.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllPageDirectoryRoutes {

    public static TypedQuery<PageDirectory> getAllPageDirectoryRoutes(EntityManager em) {
        String jpql = """
            SELECT d
            FROM PageDirectory d""";
        return em.createQuery(jpql, PageDirectory.class)
            .setHint("eclipselink.batch", "d.accessRules")
            .setHint("eclipselink.batch", "d.pageDirectoryLocales");
    }
}
```

FILE: GetAllPageDirectoryRoutes.jpql | JpqlQuery
```
SELECT d
FROM PageDirectory d
```

FILE: GetAllPageGroupMicroSummaries.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetAllPageGroupMicroSummaries {

    /** Columns: Name, PageGroupId, ParentGroupId. */
    public static Query getAllPageGroupMicroSummaries(EntityManager em) {
        String jpql = """
            SELECT g.groupName, g.pageGroupId, g.parentGroupId
            FROM PageGroup g
            ORDER BY g.groupName""";
        return em.createQuery(jpql);
    }
}
```

FILE: GetAllPageGroupMicroSummaries.jpql | JpqlQuery
```
SELECT g.groupName, g.pageGroupId, g.parentGroupId
FROM PageGroup g
ORDER BY g.groupName
```

FILE: GetAllPageGroupSummaries.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetAllPageGroupSummaries {

    /** Columns: PageGroup, Creator, NumPages. */
    public static Query getAllPageGroupSummaries(EntityManager em) {
        String jpql = """
            SELECT g, c, (SELECT COUNT(i.pageId) FROM PageGroupItem i WHERE i.pageGroupId = g.pageGroupId)
            FROM PageGroup g
            JOIN g.creator c
            ORDER BY g.groupName""";
        return em.createQuery(jpql);
    }
}
```

FILE: GetAllPageGroupSummaries.jpql | JpqlQuery
```
SELECT g, c, (SELECT COUNT(i.pageId) FROM PageGroupItem i WHERE i.pageGroupId = g.pageGroupId)
FROM PageGroup g
JOIN g.creator c
ORDER BY g.groupName
```

FILE: GetAllPageTemplateMicroSummaries.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllPageTemplateMicroSummaries {

    public static TypedQuery<PageTemplate> getAllPageTemplateMicroSummaries(EntityManager em) {
        String jpql = """
            SELECT p
            FROM PageTemplate p
            WHERE p.isArchived = FALSE
            ORDER BY p.fileName""";
        return em.createQuery(jpql, PageTemplate.class);
    }
}
```

FILE: GetAllPageTemplateMicroSummaries.jpql | JpqlQuery
```
SELECT p
FROM PageTemplate p
WHERE p.isArchived = FALSE
ORDER BY p.fileName
```

FILE: GetPageAccessRuleSetDetailsByPageId.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageAccessRuleSetDetailsByPageId {

    public static TypedQuery<Page> getPageAccessRuleSetDetailsByPageId(EntityManager em, int pageId) {
        String jpql = """
            SELECT p
            FROM Page p
            WHERE p.pageId = :pageId""";
        return em.createQuery(jpql, Page.class)
            .setParameter("pageId", pageId)
            .setHint("eclipselink.batch", "p.accessRules");
    }
}
```

FILE: GetPageAccessRuleSetDetailsByPageId.jpql | JpqlQuery
```
SELECT p
FROM Page p
WHERE p.pageId = :pageId
```

FILE: GetPageAccessRuleSetDetailsByPageIdMapInheritedRules.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageAccessRuleSetDetailsByPageIdMapInheritedRules {

    public static TypedQuery<PageDirectoryClosure> getPageAccessRuleSetDetailsByPageIdMapInheritedRules(EntityManager em, int pageDirectoryId) {
        String jpql = """
            SELECT d
            FROM PageDirectoryClosure d
            JOIN FETCH d.ancestorPageDirectory
            WHERE d.descendantPageDirectoryId = :pageDirectoryId
              AND EXISTS (SELECT r.pageDirectoryAccessRuleId
                          FROM PageDirectoryAccessRule r
                          WHERE r.pageDirectoryId = d.ancestorPageDirectoryId)
            ORDER BY d.distance DESC""";
        return em.createQuery(jpql, PageDirectoryClosure.class)
            .setParameter("pageDirectoryId", pageDirectoryId);
    }
}
```

FILE: GetPageAccessRuleSetDetailsByPageIdMapInheritedRules.jpql | JpqlQuery
```
SELECT d
FROM PageDirectoryClosure d
JOIN FETCH d.ancestorPageDirectory
WHERE d.descendantPageDirectoryId = :pageDirectoryId
  AND EXISTS (SELECT r.pageDirectoryAccessRuleId
              FROM PageDirectoryAccessRule r
              WHERE r.pageDirectoryId = d.ancestorPageDirectoryId)
ORDER BY d.distance DESC
```

FILE: GetPageDetailsById.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageDetailsById {

    /** WorkFlowStatusId 1 is Draft, 4 is Published. */
    public static TypedQuery<PageVersion> getPageDetailsById(EntityManager em, int id) {
        String jpql = """
            SELECT v
            FROM PageVersion v
            JOIN FETCH v.creator
            JOIN FETCH v.pageTemplate
            JOIN FETCH v.page
            LEFT JOIN FETCH v.openGraphImageAsset
            WHERE v.pageTemplate.isArchived = FALSE
              AND v.pageId = :id
            ORDER BY CASE WHEN v.workFlowStatusId = 1 THEN 1 ELSE 0 END DESC,
                     CASE WHEN v.workFlowStatusId = 4 THEN 1 ELSE 0 END DESC,
                     v.createDate DESC""";
        return em.createQuery(jpql, PageVersion.class)
            .setParameter("id", id)
            .setMaxResults(1);
    }
}
```

FILE: GetPageDetailsById.jpql | JpqlQuery
```
SELECT v
FROM PageVersion v
JOIN FETCH v.creator
JOIN FETCH v.pageTemplate
JOIN FETCH v.page
LEFT JOIN FETCH v.openGraphImageAsset
WHERE v.pageTemplate.isArchived = FALSE
  AND v.pageId = :id
ORDER BY CASE WHEN v.workFlowStatusId = 1 THEN 1 ELSE 0 END DESC,
         CASE WHEN v.workFlowStatusId = 4 THEN 1 ELSE 0 END DESC,
         v.createDate DESC
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryId.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageDirectoryAccessDetailsByPageDirectoryId {

    public static TypedQuery<PageDirectory> getPageDirectoryAccessDetailsByPageDirectoryId(EntityManager em, int pageDirectoryId) {
        String jpql = """
            SELECT d
            FROM PageDirectory d
            WHERE d.pageDirectoryId = :pageDirectoryId""";
        return em.createQuery(jpql, PageDirectory.class)
            .setParameter("pageDirectoryId", pageDirectoryId)
            .setHint("eclipselink.batch", "d.accessRules");
    }
}
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryId.jpql | JpqlQuery
```
SELECT d
FROM PageDirectory d
WHERE d.pageDirectoryId = :pageDirectoryId
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdMapInheritedRules.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageDirectoryAccessDetailsByPageDirectoryIdMapInheritedRules {

    public static TypedQuery<PageDirectoryClosure> getPageDirectoryAccessDetailsByPageDirectoryIdMapInheritedRules(EntityManager em, int pageDirectoryId) {
        String jpql = """
            SELECT d
            FROM PageDirectoryClosure d
            JOIN FETCH d.ancestorPageDirectory
            WHERE d.descendantPageDirectoryId = :pageDirectoryId
              AND d.ancestorPageDirectoryId <> d.descendantPageDirectoryId
              AND EXISTS (SELECT r.pageDirectoryAccessRuleId
                          FROM PageDirectoryAccessRule r
                          WHERE r.pageDirectoryId = d.ancestorPageDirectoryId)
            ORDER BY d.distance DESC""";
        return em.createQuery(jpql, PageDirectoryClosure.class)
            .setParameter("pageDirectoryId", pageDirectoryId);
    }
}
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdMapInheritedRules.jpql | JpqlQuery
```
SELECT d
FROM PageDirectoryClosure d
JOIN FETCH d.ancestorPageDirectory
WHERE d.descendantPageDirectoryId = :pageDirectoryId
  AND d.ancestorPageDirectoryId <> d.descendantPageDirectoryId
  AND EXISTS (SELECT r.pageDirectoryAccessRuleId
              FROM PageDirectoryAccessRule r
              WHERE r.pageDirectoryId = d.ancestorPageDirectoryId)
ORDER BY d.distance DESC
```

FILE: GetPageDirectoryEntityMicroSummariesByIdRange.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;
import java.util.Collection;
import java.util.List;

public class GetPageDirectoryEntityMicroSummariesByIdRange {

    /** Columns: RootEntityId, RootEntityTitle. */
    public static Query getPageDirectoryEntityMicroSummariesByIdRange(EntityManager em, Collection<Integer> pageDirectoryIds) {
        String jpql = """
            SELECT d.pageDirectoryId, COALESCE(d.name, d.urlPath)
            FROM PageDirectory d
            WHERE d.pageDirectoryId IN :pageDirectoryIds""";
        // An empty IN list is no valid SQL: a value no identity column holds selects no row.
        Collection<Integer> ids = pageDirectoryIds.isEmpty() ? List.of(Integer.MIN_VALUE) : pageDirectoryIds;
        return em.createQuery(jpql)
            .setParameter("pageDirectoryIds", ids);
    }
}
```

FILE: GetPageDirectoryEntityMicroSummariesByIdRange.jpql | JpqlQuery
```
SELECT d.pageDirectoryId, COALESCE(d.name, d.urlPath)
FROM PageDirectory d
WHERE d.pageDirectoryId IN :pageDirectoryIds
```

FILE: GetPageDirectoryTree.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageDirectoryTree {

    /** Columns: Creator, PageDirectory, NumPages. */
    public static Query getPageDirectoryTree(EntityManager em) {
        String jpql = """
            SELECT c, d, (SELECT COUNT(p.pageId) FROM Page p WHERE p.pageDirectoryId = d.pageDirectoryId)
            FROM PageDirectory d
            JOIN d.creator c""";
        return em.createQuery(jpql);
    }
}
```

FILE: GetPageDirectoryTree.jpql | JpqlQuery
```
SELECT c, d, (SELECT COUNT(p.pageId) FROM Page p WHERE p.pageDirectoryId = d.pageDirectoryId)
FROM PageDirectory d
JOIN d.creator c
```

FILE: GetPageRegionDetailsByPageVersionIdGetPageVersionBlocks.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageRegionDetailsByPageVersionIdGetPageVersionBlocks {

    public static TypedQuery<PageVersionBlock> getPageRegionDetailsByPageVersionIdGetPageVersionBlocks(EntityManager em, int pageVersionId) {
        String jpql = """
            SELECT m
            FROM PageVersionBlock m
            WHERE m.pageBlockType.isArchived = FALSE
              AND m.pageVersionId = :pageVersionId""";
        return em.createQuery(jpql, PageVersionBlock.class)
            .setParameter("pageVersionId", pageVersionId);
    }
}
```

FILE: GetPageRegionDetailsByPageVersionIdGetPageVersionBlocks.jpql | JpqlQuery
```
SELECT m
FROM PageVersionBlock m
WHERE m.pageBlockType.isArchived = FALSE
  AND m.pageVersionId = :pageVersionId
```

FILE: GetPageRenderDetailsByIdQueryPage.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageRenderDetailsByIdQueryPage {

    public static TypedQuery<PageVersion> getPageRenderDetailsByIdQueryPage(EntityManager em, int pageId, int pageVersionId) {
        String jpql = """
            SELECT v
            FROM PageVersion v
            JOIN FETCH v.page
            LEFT JOIN FETCH v.openGraphImageAsset
            JOIN FETCH v.pageTemplate
            WHERE v.pageTemplate.isArchived = FALSE
              AND v.pageId = :pageId
              AND v.pageVersionId = :pageVersionId""";
        return em.createQuery(jpql, PageVersion.class)
            .setParameter("pageId", pageId)
            .setParameter("pageVersionId", pageVersionId)
            .setMaxResults(1);
    }
}
```

FILE: GetPageRenderDetailsByIdQueryPage.jpql | JpqlQuery
```
SELECT v
FROM PageVersion v
JOIN FETCH v.page
LEFT JOIN FETCH v.openGraphImageAsset
JOIN FETCH v.pageTemplate
WHERE v.pageTemplate.isArchived = FALSE
  AND v.pageId = :pageId
  AND v.pageVersionId = :pageVersionId
```

FILE: GetPageRenderDetailsByIdGetPageBlocks.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageRenderDetailsByIdGetPageBlocks {

    public static TypedQuery<PageVersionBlock> getPageRenderDetailsByIdGetPageBlocks(EntityManager em, int pageVersionId) {
        String jpql = """
            SELECT m
            FROM PageVersionBlock m
            WHERE m.pageBlockType.isArchived = FALSE
              AND m.pageVersionId = :pageVersionId""";
        return em.createQuery(jpql, PageVersionBlock.class)
            .setParameter("pageVersionId", pageVersionId);
    }
}
```

FILE: GetPageRenderDetailsByIdGetPageBlocks.jpql | JpqlQuery
```
SELECT m
FROM PageVersionBlock m
WHERE m.pageBlockType.isArchived = FALSE
  AND m.pageVersionId = :pageVersionId
```

FILE: GetPageRenderDetailsByIdRangeGetPageBlocks.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
import java.util.Collection;
import java.util.List;

public class GetPageRenderDetailsByIdRangeGetPageBlocks {

    public static TypedQuery<PageVersionBlock> getPageRenderDetailsByIdRangeGetPageBlocks(EntityManager em, Collection<Integer> versionIds) {
        String jpql = """
            SELECT m
            FROM PageVersionBlock m
            WHERE m.pageBlockType.isArchived = FALSE
              AND m.pageVersionId IN :versionIds""";
        // An empty IN list is no valid SQL: a value no identity column holds selects no row.
        Collection<Integer> ids = versionIds.isEmpty() ? List.of(Integer.MIN_VALUE) : versionIds;
        return em.createQuery(jpql, PageVersionBlock.class)
            .setParameter("versionIds", ids);
    }
}
```

FILE: GetPageRenderDetailsByIdRangeGetPageBlocks.jpql | JpqlQuery
```
SELECT m
FROM PageVersionBlock m
WHERE m.pageBlockType.isArchived = FALSE
  AND m.pageVersionId IN :versionIds
```

FILE: GetPageRenderSummaryById.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageRenderSummaryById {

    public static TypedQuery<PageVersion> getPageRenderSummaryById(EntityManager em, int pageId, int pageVersionId) {
        String jpql = """
            SELECT v
            FROM PageVersion v
            LEFT JOIN FETCH v.openGraphImageAsset
            WHERE v.pageTemplate.isArchived = FALSE
              AND v.pageId = :pageId
              AND v.pageVersionId = :pageVersionId""";
        return em.createQuery(jpql, PageVersion.class)
            .setParameter("pageId", pageId)
            .setParameter("pageVersionId", pageVersionId)
            .setMaxResults(1);
    }
}
```

FILE: GetPageRenderSummaryById.jpql | JpqlQuery
```
SELECT v
FROM PageVersion v
LEFT JOIN FETCH v.openGraphImageAsset
WHERE v.pageTemplate.isArchived = FALSE
  AND v.pageId = :pageId
  AND v.pageVersionId = :pageVersionId
```

FILE: GetPageRouteLookupGetPages.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageRouteLookupGetPages {

    public static TypedQuery<Page> getPageRouteLookupGetPages(EntityManager em) {
        String jpql = """
            SELECT p
            FROM Page p""";
        return em.createQuery(jpql, Page.class)
            .setHint("eclipselink.batch", "p.accessRules");
    }
}
```

FILE: GetPageRouteLookupGetPages.jpql | JpqlQuery
```
SELECT p
FROM Page p
```

FILE: GetPageRouteLookupGetPageVersions.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageRouteLookupGetPageVersions {

    /** Columns: PageId, PageVersionId, Title, WorkFlowStatusId, CreateDate, ExcludeFromSitemap, PageTemplateId. */
    public static Query getPageRouteLookupGetPageVersions(EntityManager em) {
        String jpql = """
            SELECT v.pageId, v.pageVersionId, v.title, v.workFlowStatusId, v.createDate, v.excludeFromSitemap, v.pageTemplateId
            FROM PageVersion v
            WHERE v.pageTemplate.isArchived = FALSE""";
        return em.createQuery(jpql);
    }
}
```

FILE: GetPageRouteLookupGetPageVersions.jpql | JpqlQuery
```
SELECT v.pageId, v.pageVersionId, v.title, v.workFlowStatusId, v.createDate, v.excludeFromSitemap, v.pageTemplateId
FROM PageVersion v
WHERE v.pageTemplate.isArchived = FALSE
```

FILE: GetPageRouteLookupGetPageTemplates.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageRouteLookupGetPageTemplates {

    /** Columns: PageTemplateId, HasPageRegions, HasCustomEntityRegions. */
    public static Query getPageRouteLookupGetPageTemplates(EntityManager em) {
        String jpql = """
            SELECT t.pageTemplateId,
                   CASE WHEN SUM(CASE WHEN s.isCustomEntityRegion = FALSE THEN 1 ELSE 0 END) > 0 THEN TRUE ELSE FALSE END,
                   CASE WHEN SUM(CASE WHEN s.isCustomEntityRegion = TRUE THEN 1 ELSE 0 END) > 0 THEN TRUE ELSE FALSE END
            FROM PageTemplate t
            LEFT JOIN t.pageTemplateRegions s
            WHERE t.isArchived = FALSE
            GROUP BY t.pageTemplateId""";
        return em.createQuery(jpql);
    }
}
```

FILE: GetPageRouteLookupGetPageTemplates.jpql | JpqlQuery
```
SELECT t.pageTemplateId,
       CASE WHEN SUM(CASE WHEN s.isCustomEntityRegion = FALSE THEN 1 ELSE 0 END) > 0 THEN TRUE ELSE FALSE END,
       CASE WHEN SUM(CASE WHEN s.isCustomEntityRegion = TRUE THEN 1 ELSE 0 END) > 0 THEN TRUE ELSE FALSE END
FROM PageTemplate t
LEFT JOIN t.pageTemplateRegions s
WHERE t.isArchived = FALSE
GROUP BY t.pageTemplateId
```

FILE: GetPageRouteLookupGetAccessRules.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageRouteLookupGetAccessRules {

    public static TypedQuery<PageAccessRule> getPageRouteLookupGetAccessRules(EntityManager em) {
        String jpql = """
            SELECT r
            FROM PageAccessRule r
            ORDER BY r.userAreaCode, r.roleId""";
        return em.createQuery(jpql, PageAccessRule.class);
    }
}
```

FILE: GetPageRouteLookupGetAccessRules.jpql | JpqlQuery
```
SELECT r
FROM PageAccessRule r
ORDER BY r.userAreaCode, r.roleId
```

FILE: GetPageSummariesByIdRange.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
import java.util.Collection;
import java.util.List;

public class GetPageSummariesByIdRange {

    public static TypedQuery<Page> getPageSummariesByIdRange(EntityManager em, short publishStatusQueryId, Collection<Integer> pageIds) {
        String jpql = """
            SELECT p
            FROM Page p
            JOIN FETCH p.creator
            JOIN p.pagePublishStatusQueries q
            WHERE q.publishStatusQueryId = :publishStatusQueryId
              AND q.pageVersion.pageTemplate.isArchived = FALSE
              AND q.pageId IN :pageIds""";
        // An empty IN list is no valid SQL: a value no identity column holds selects no row.
        Collection<Integer> ids = pageIds.isEmpty() ? List.of(Integer.MIN_VALUE) : pageIds;
        return em.createQuery(jpql, Page.class)
            .setParameter("publishStatusQueryId", publishStatusQueryId)
            .setParameter("pageIds", ids);
    }
}
```

FILE: GetPageSummariesByIdRange.jpql | JpqlQuery
```
SELECT p
FROM Page p
JOIN FETCH p.creator
JOIN p.pagePublishStatusQueries q
WHERE q.publishStatusQueryId = :publishStatusQueryId
  AND q.pageVersion.pageTemplate.isArchived = FALSE
  AND q.pageId IN :pageIds
```

FILE: GetPageTemplateDetailsById.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageTemplateDetailsById {

    public static TypedQuery<PageTemplate> getPageTemplateDetailsById(EntityManager em, int pageTemplateId) {
        String jpql = """
            SELECT t
            FROM PageTemplate t
            WHERE t.pageTemplateId = :pageTemplateId""";
        return em.createQuery(jpql, PageTemplate.class)
            .setParameter("pageTemplateId", pageTemplateId)
            .setHint("eclipselink.batch", "t.pageTemplateRegions");
    }
}
```

FILE: GetPageTemplateDetailsById.jpql | JpqlQuery
```
SELECT t
FROM PageTemplate t
WHERE t.pageTemplateId = :pageTemplateId
```

FILE: GetPageVersionBlockEntityMicroSummariesByIdRange.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;
import java.util.Collection;
import java.util.List;

public class GetPageVersionBlockEntityMicroSummariesByIdRange {

    /** Columns: ChildEntityId, RootEntityId, RootEntityTitle, IsPreviousVersion. */
    public static Query getPageVersionBlockEntityMicroSummariesByIdRange(EntityManager em, Collection<Integer> pageVersionBlockIds) {
        String jpql = """
            SELECT m.pageVersionBlockId, v.pageId, v.title,
                   CASE WHEN COUNT(q.pageId) = 0 THEN TRUE ELSE FALSE END
            FROM PageVersionBlock m
            JOIN m.pageBlockType t
            JOIN m.pageVersion v
            LEFT JOIN v.pagePublishStatusQueries q
            WHERE t.isArchived = FALSE
              AND m.pageVersionBlockId IN :pageVersionBlockIds
            GROUP BY m.pageVersionBlockId, v.pageId, v.title""";
        // An empty IN list is no valid SQL: a value no identity column holds selects no row.
        Collection<Integer> ids = pageVersionBlockIds.isEmpty() ? List.of(Integer.MIN_VALUE) : pageVersionBlockIds;
        return em.createQuery(jpql)
            .setParameter("pageVersionBlockIds", ids);
    }
}
```

FILE: GetPageVersionBlockEntityMicroSummariesByIdRange.jpql | JpqlQuery
```
SELECT m.pageVersionBlockId, v.pageId, v.title,
       CASE WHEN COUNT(q.pageId) = 0 THEN TRUE ELSE FALSE END
FROM PageVersionBlock m
JOIN m.pageBlockType t
JOIN m.pageVersion v
LEFT JOIN v.pagePublishStatusQueries q
WHERE t.isArchived = FALSE
  AND m.pageVersionBlockId IN :pageVersionBlockIds
GROUP BY m.pageVersionBlockId, v.pageId, v.title
```

FILE: GetPageVersionBlockRenderDetailsByIdQueryBlock.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageVersionBlockRenderDetailsByIdQueryBlock {

    /** Columns: PageBlock, BlockTypeFileName. */
    public static Query getPageVersionBlockRenderDetailsByIdQueryBlock(EntityManager em, int pageVersionBlockId) {
        String jpql = """
            SELECT b, t.fileName
            FROM PageVersionBlock b
            JOIN b.pageBlockType t
            WHERE t.isArchived = FALSE
              AND b.pageVersionBlockId = :pageVersionBlockId""";
        return em.createQuery(jpql)
            .setParameter("pageVersionBlockId", pageVersionBlockId);
    }
}
```

FILE: GetPageVersionBlockRenderDetailsByIdQueryBlock.jpql | JpqlQuery
```
SELECT b, t.fileName
FROM PageVersionBlock b
JOIN b.pageBlockType t
WHERE t.isArchived = FALSE
  AND b.pageVersionBlockId = :pageVersionBlockId
```

FILE: GetPageVersionBlockRenderDetailsByIdGetOrderedBlockIds.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageVersionBlockRenderDetailsByIdGetOrderedBlockIds {

    /** Column: PageVersionBlockId. */
    public static Query getPageVersionBlockRenderDetailsByIdGetOrderedBlockIds(EntityManager em, int pageVersionId, int pageTemplateRegionId) {
        String jpql = """
            SELECT m.pageVersionBlockId
            FROM PageVersionBlock m
            WHERE m.pageBlockType.isArchived = FALSE
              AND m.pageVersionId = :pageVersionId
              AND m.pageTemplateRegionId = :pageTemplateRegionId
            ORDER BY m.ordering""";
        return em.createQuery(jpql)
            .setParameter("pageVersionId", pageVersionId)
            .setParameter("pageTemplateRegionId", pageTemplateRegionId);
    }
}
```

FILE: GetPageVersionBlockRenderDetailsByIdGetOrderedBlockIds.jpql | JpqlQuery
```
SELECT m.pageVersionBlockId
FROM PageVersionBlock m
WHERE m.pageBlockType.isArchived = FALSE
  AND m.pageVersionId = :pageVersionId
  AND m.pageTemplateRegionId = :pageTemplateRegionId
ORDER BY m.ordering
```

FILE: GetPageVersionEntityMicroSummariesByIdRange.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;
import java.util.Collection;
import java.util.List;

public class GetPageVersionEntityMicroSummariesByIdRange {

    /** Columns: ChildEntityId, RootEntityId, RootEntityTitle, IsPreviousVersion. */
    public static Query getPageVersionEntityMicroSummariesByIdRange(EntityManager em, Collection<Integer> pageVersionIds) {
        String jpql = """
            SELECT v.pageVersionId, v.pageId, v.title,
                   CASE WHEN COUNT(q.pageId) = 0 THEN TRUE ELSE FALSE END
            FROM PageVersion v
            LEFT JOIN v.pagePublishStatusQueries q
            WHERE v.pageVersionId IN :pageVersionIds
            GROUP BY v.pageVersionId, v.pageId, v.title""";
        // An empty IN list is no valid SQL: a value no identity column holds selects no row.
        Collection<Integer> ids = pageVersionIds.isEmpty() ? List.of(Integer.MIN_VALUE) : pageVersionIds;
        return em.createQuery(jpql)
            .setParameter("pageVersionIds", ids);
    }
}
```

FILE: GetPageVersionEntityMicroSummariesByIdRange.jpql | JpqlQuery
```
SELECT v.pageVersionId, v.pageId, v.title,
       CASE WHEN COUNT(q.pageId) = 0 THEN TRUE ELSE FALSE END
FROM PageVersion v
LEFT JOIN v.pagePublishStatusQueries q
WHERE v.pageVersionId IN :pageVersionIds
GROUP BY v.pageVersionId, v.pageId, v.title
```

FILE: GetPageVersionSummariesByPageId.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageVersionSummariesByPageId {

    /** WorkFlowStatusId 1 is Draft. The caller sets the page with setFirstResult and setMaxResults. */
    public static TypedQuery<PageVersion> getPageVersionSummariesByPageId(EntityManager em, int id) {
        String jpql = """
            SELECT v
            FROM PageVersion v
            JOIN FETCH v.creator
            JOIN FETCH v.pageTemplate
            LEFT JOIN FETCH v.openGraphImageAsset
            WHERE v.pageTemplate.isArchived = FALSE
              AND v.pageId = :id
            ORDER BY CASE WHEN v.workFlowStatusId = 1 THEN 1 ELSE 0 END DESC,
                     v.createDate DESC""";
        return em.createQuery(jpql, PageVersion.class)
            .setParameter("id", id);
    }
}
```

FILE: GetPageVersionSummariesByPageId.jpql | JpqlQuery
```
SELECT v
FROM PageVersion v
JOIN FETCH v.creator
JOIN FETCH v.pageTemplate
LEFT JOIN FETCH v.openGraphImageAsset
WHERE v.pageTemplate.isArchived = FALSE
  AND v.pageId = :id
ORDER BY CASE WHEN v.workFlowStatusId = 1 THEN 1 ELSE 0 END DESC,
         v.createDate DESC
```

FILE: GetRoleDetailsByRoleCode.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetRoleDetailsByRoleCode {

    public static TypedQuery<Role> getRoleDetailsByRoleCode(EntityManager em) {
        String jpql = """
            SELECT r
            FROM Role r
            WHERE r.roleCode IS NOT NULL""";
        return em.createQuery(jpql, Role.class);
    }
}
```

FILE: GetRoleDetailsByRoleCode.jpql | JpqlQuery
```
SELECT r
FROM Role r
WHERE r.roleCode IS NOT NULL
```

FILE: GetUpdateCurrentUserCommandById.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetUpdateCurrentUserCommandById {

    /** Columns: Email, FirstName, LastName. */
    public static Query getUpdateCurrentUserCommandById(EntityManager em, int userId) {
        String jpql = """
            SELECT u.email, u.firstName, u.lastName
            FROM User u
            WHERE u.isSystemAccount = FALSE
              AND u.deletedDate IS NULL
              AND u.deactivatedDate IS NULL
              AND u.userId = :userId""";
        return em.createQuery(jpql)
            .setParameter("userId", userId);
    }
}
```

FILE: GetUpdateCurrentUserCommandById.jpql | JpqlQuery
```
SELECT u.email, u.firstName, u.lastName
FROM User u
WHERE u.isSystemAccount = FALSE
  AND u.deletedDate IS NULL
  AND u.deactivatedDate IS NULL
  AND u.userId = :userId
```

FILE: GetUpdatePageAccessRuleSetCommandById.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUpdatePageAccessRuleSetCommandById {

    public static TypedQuery<Page> getUpdatePageAccessRuleSetCommandById(EntityManager em, int id) {
        String jpql = """
            SELECT p
            FROM Page p
            WHERE p.pageId = :id""";
        return em.createQuery(jpql, Page.class)
            .setParameter("id", id)
            .setHint("eclipselink.batch", "p.accessRules");
    }
}
```

FILE: GetUpdatePageAccessRuleSetCommandById.jpql | JpqlQuery
```
SELECT p
FROM Page p
WHERE p.pageId = :id
```

FILE: GetUpdatePageCommandById.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUpdatePageCommandById {

    public static TypedQuery<Page> getUpdatePageCommandById(EntityManager em, int id) {
        String jpql = """
            SELECT p
            FROM Page p
            WHERE p.pageId = :id""";
        return em.createQuery(jpql, Page.class)
            .setParameter("id", id)
            .setHint("eclipselink.batch", "p.pageTags");
    }
}
```

FILE: GetUpdatePageCommandById.jpql | JpqlQuery
```
SELECT p
FROM Page p
WHERE p.pageId = :id
```

FILE: GetUpdatePageDirectoryAccessRuleSetCommandById.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUpdatePageDirectoryAccessRuleSetCommandById {

    public static TypedQuery<PageDirectory> getUpdatePageDirectoryAccessRuleSetCommandById(EntityManager em, int id) {
        String jpql = """
            SELECT d
            FROM PageDirectory d
            WHERE d.pageDirectoryId = :id""";
        return em.createQuery(jpql, PageDirectory.class)
            .setParameter("id", id)
            .setHint("eclipselink.batch", "d.accessRules");
    }
}
```

FILE: GetUpdatePageDirectoryAccessRuleSetCommandById.jpql | JpqlQuery
```
SELECT d
FROM PageDirectory d
WHERE d.pageDirectoryId = :id
```

FILE: GetUpdatePageDirectoryCommandById.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUpdatePageDirectoryCommandById {

    public static TypedQuery<PageDirectory> getUpdatePageDirectoryCommandById(EntityManager em, int id) {
        String jpql = """
            SELECT d
            FROM PageDirectory d
            WHERE d.pageDirectoryId = :id""";
        return em.createQuery(jpql, PageDirectory.class)
            .setParameter("id", id);
    }
}
```

FILE: GetUpdatePageDirectoryCommandById.jpql | JpqlQuery
```
SELECT d
FROM PageDirectory d
WHERE d.pageDirectoryId = :id
```

FILE: GetUpdatePageDraftVersionCommandById.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetUpdatePageDraftVersionCommandById {

    /** Columns: MetaDescription, OpenGraphDescription, OpenGraphImageId, OpenGraphTitle, PageId, ShowInSiteMap, Title. */
    public static Query getUpdatePageDraftVersionCommandById(EntityManager em, int id, int draft) {
        String jpql = """
            SELECT v.metaDescription, v.openGraphDescription, v.openGraphImageId, v.openGraphTitle, v.pageId,
                   CASE WHEN v.excludeFromSitemap = TRUE THEN FALSE ELSE TRUE END,
                   v.title
            FROM PageVersion v
            WHERE v.pageTemplate.isArchived = FALSE
              AND v.pageId = :id
              AND v.workFlowStatusId = :draft""";
        return em.createQuery(jpql)
            .setParameter("id", id)
            .setParameter("draft", draft);
    }
}
```

FILE: GetUpdatePageDraftVersionCommandById.jpql | JpqlQuery
```
SELECT v.metaDescription, v.openGraphDescription, v.openGraphImageId, v.openGraphTitle, v.pageId,
       CASE WHEN v.excludeFromSitemap = TRUE THEN FALSE ELSE TRUE END,
       v.title
FROM PageVersion v
WHERE v.pageTemplate.isArchived = FALSE
  AND v.pageId = :id
  AND v.workFlowStatusId = :draft
```

FILE: GetUpdatePageVersionBlockCommandById.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetUpdatePageVersionBlockCommandById {

    /** Columns: PageBlock, BlockTypeFileName. */
    public static Query getUpdatePageVersionBlockCommandById(EntityManager em, int id) {
        String jpql = """
            SELECT b, t.fileName
            FROM PageVersionBlock b
            JOIN b.pageBlockType t
            WHERE b.pageVersionBlockId = :id""";
        return em.createQuery(jpql)
            .setParameter("id", id);
    }
}
```

FILE: GetUpdatePageVersionBlockCommandById.jpql | JpqlQuery
```
SELECT b, t.fileName
FROM PageVersionBlock b
JOIN b.pageBlockType t
WHERE b.pageVersionBlockId = :id
```

FILE: GetUpdateUserCommandById.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUpdateUserCommandById {

    public static TypedQuery<User> getUpdateUserCommandById(EntityManager em, int id) {
        String jpql = """
            SELECT u
            FROM User u
            WHERE u.deletedDate IS NULL
              AND u.isSystemAccount = FALSE
              AND u.userId = :id""";
        return em.createQuery(jpql, User.class)
            .setParameter("id", id);
    }
}
```

FILE: GetUpdateUserCommandById.jpql | JpqlQuery
```
SELECT u
FROM User u
WHERE u.deletedDate IS NULL
  AND u.isSystemAccount = FALSE
  AND u.userId = :id
```

FILE: GetUserDetailsById.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserDetailsById {

    public static TypedQuery<User> getUserDetailsById(EntityManager em, int userId) {
        String jpql = """
            SELECT u
            FROM User u
            LEFT JOIN FETCH u.creator
            JOIN FETCH u.role
            WHERE u.userId = :userId""";
        return em.createQuery(jpql, User.class)
            .setParameter("userId", userId);
    }
}
```

FILE: GetUserDetailsById.jpql | JpqlQuery
```
SELECT u
FROM User u
LEFT JOIN FETCH u.creator
JOIN FETCH u.role
WHERE u.userId = :userId
```

FILE: GetUserMicroSummaryByEmail.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserMicroSummaryByEmail {

    public static TypedQuery<User> getUserMicroSummaryByEmail(EntityManager em, String userAreaCode, String email) {
        String jpql = """
            SELECT u
            FROM User u
            WHERE u.userAreaCode = :userAreaCode
              AND u.email = :email""";
        return em.createQuery(jpql, User.class)
            .setParameter("userAreaCode", userAreaCode)
            .setParameter("email", email);
    }
}
```

FILE: GetUserMicroSummaryByEmail.jpql | JpqlQuery
```
SELECT u
FROM User u
WHERE u.userAreaCode = :userAreaCode
  AND u.email = :email
```

FILE: GetUserMicroSummaryById.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserMicroSummaryById {

    public static TypedQuery<User> getUserMicroSummaryById(EntityManager em, int userId) {
        String jpql = """
            SELECT u
            FROM User u
            WHERE u.userId = :userId""";
        return em.createQuery(jpql, User.class)
            .setParameter("userId", userId);
    }
}
```

FILE: GetUserMicroSummaryById.jpql | JpqlQuery
```
SELECT u
FROM User u
WHERE u.userId = :userId
```

FILE: GetUserMicroSummaryByUsername.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserMicroSummaryByUsername {

    public static TypedQuery<User> getUserMicroSummaryByUsername(EntityManager em, String userAreaCode, String uniqueUsername) {
        String jpql = """
            SELECT u
            FROM User u
            WHERE u.userAreaCode = :userAreaCode
              AND u.uniqueUsername = :uniqueUsername""";
        return em.createQuery(jpql, User.class)
            .setParameter("userAreaCode", userAreaCode)
            .setParameter("uniqueUsername", uniqueUsername);
    }
}
```

FILE: GetUserMicroSummaryByUsername.jpql | JpqlQuery
```
SELECT u
FROM User u
WHERE u.userAreaCode = :userAreaCode
  AND u.uniqueUsername = :uniqueUsername
```

FILE: GetUserSummaryById.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserSummaryById {

    public static TypedQuery<User> getUserSummaryById(EntityManager em, int userId) {
        String jpql = """
            SELECT u
            FROM User u
            JOIN FETCH u.role
            LEFT JOIN FETCH u.creator
            WHERE u.userId = :userId""";
        return em.createQuery(jpql, User.class)
            .setParameter("userId", userId);
    }
}
```

FILE: GetUserSummaryById.jpql | JpqlQuery
```
SELECT u
FROM User u
JOIN FETCH u.role
LEFT JOIN FETCH u.creator
WHERE u.userId = :userId
```

FILE: ValidateUserAccountVerificationByEmail.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class ValidateUserAccountVerificationByEmail {

    /** Column: Email. */
    public static Query validateUserAccountVerificationByEmail(EntityManager em, int userId) {
        String jpql = """
            SELECT u.email
            FROM User u
            WHERE u.userId = :userId""";
        return em.createQuery(jpql)
            .setParameter("userId", userId);
    }
}
```

FILE: ValidateUserAccountVerificationByEmail.jpql | JpqlQuery
```
SELECT u.email
FROM User u
WHERE u.userId = :userId
```

REPORT:

```json
{
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface supplied the e-mail address of the user's account; it was not used.",
    "The interface supplied a system prompt with environment details (working directory, operating system, shell, current date, model name, general agent instructions); only the model name was used, for this report."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation rests on this message and on knowledge of EclipseLink.",
    "All classes, the query classes included, are in the package Cofoundry.Domain.Data, the namespace of the input entities.",
    "Query names: each query is named after its handler without the suffix 'QueryHandler'. Where a handler holds or held more than one query, the name of the private method (without 'Async') is appended for the queries that would otherwise be ambiguous, e.g. GetPageRouteLookupGetPages.",
    "Property names start with a lower-case letter in Java (PageId becomes pageId); IETFLanguageTag keeps its spelling. Boolean properties such as IsActive have the accessors getIsActive and setIsActive.",
    "Queries that exist in the input only as commented-out code were not translated, because they are not code and rely on extension methods that are not shown: GetRegionsAsync of GetPageRegionDetailsByPageVersionId, the PagePublishStatusQueries branches of GetPageRenderDetailsById, GetPageRenderDetailsByIdRange and GetPageRenderSummaryById, and the page count of GetPageTemplateDetailsById.",
    "The enum WorkFlowStatus is not in the input; from knowledge of Cofoundry, Draft = 1 and Published = 4 were written as literals in the ORDER BY of GetPageDetailsById and GetPageVersionSummariesByPageId. Where the source uses a local variable (draft, publishStatusQueryId) it is a parameter of the method.",
    "GetPageVersionSummariesByPageId is translated without paging: ToPagedResultAsync and its page number and page size are not in the input. The caller can apply setFirstResult and setMaxResults.",
    "EntityDefinitionName and EntityDefinitionCode in the three EntityMicroSummariesByIdRange projections are values of the application, not of the database, which Entity Framework fills in on the client. They are not selected and are not parameters.",
    "Projections return Object[] rows (or the single value) in the column order of the source projection; the order is written in a comment on each method. COUNT columns are Long instead of int.",
    "FirstOrDefaultAsync became setMaxResults(1). SingleOrDefaultAsync has no row limit; the caller decides how to treat no row or several rows.",
    "AsNoTracking has no counterpart in the queries, because it does not change the rows; entities are managed by the entity manager of the caller.",
    "Include of a to-one navigation on the root became JOIN FETCH (LEFT JOIN FETCH where the foreign key is nullable). Include of a collection on the root became the hint eclipselink.batch, which avoids duplicated root rows. Deeper ThenInclude levels are not fetched in the same statement: to-one references are loaded with the entity and collections are loaded at first access.",
    "Weaving is off, so EclipseLink is expected to ignore LAZY on @ManyToOne and @OneToOne and to load these references immediately with additional selects. Results are the same, but more statements are executed than in the source.",
    "In GetPageSummariesByIdRange the root was changed from PagePublishStatusQuery to Page, joined to its status rows, so that the creator can be fetched. The key (PageId, PublishStatusQueryId) guarantees at most one row per page, so the rows are the same.",
    "Any() and Count == 0 in projections were written as aggregates over a LEFT JOIN with GROUP BY on the primary key, which returns the same rows.",
    "An empty id collection is replaced by a list with Integer.MIN_VALUE, a value the identity columns are assumed never to hold, so that no invalid empty IN list is produced and no row is returned. Each id is one bound parameter, so SQL Server's limit of about 2100 parameters per statement applies.",
    "EclipseLink trims trailing blanks of char columns on reading, Entity Framework does not. Char3Converter and Char6Converter restore the padding. They are not applied to the primary key UserArea.UserAreaCode, because JPA does not allow a converter on an @Id, nor to Page.PublishStatusCode, a char(1); these two are read trimmed.",
    "User.IsSystemAccount and PageDirectory.AccessRuleViolationActionId are nullable in the database but not in the source classes; they are mapped with wrapper types. A NULL in them is read as null, where Entity Framework would throw. The filter isSystemAccount = FALSE excludes NULL, as the SQL of the source does.",
    "PageVersion.MetaDescription and UserArea.Name are required in the source mapping but nullable in the database; they are mapped as nullable.",
    "Each foreign key is mapped twice, as in the source: the id property is writable, the navigation is read-only (insertable = false, updatable = false).",
    "PagePublishStatusQuery accepts zero as a key value through @PrimaryKey(validation = IdValidation.NULL), since PublishStatusQueryId is an enum value that is assumed to include 0.",
    "The table User is written with delimiters because USER is a reserved word of T-SQL.",
    "datetime2 columns are mapped to LocalDateTime; the UTC kind that IsUtc sets in the source has no counterpart and the stored value is returned unchanged.",
    "Composite keys need @IdClass types; ImageAssetGroupItemId, ImageAssetTagId, PageDirectoryClosureId, PageGroupItemId, PagePublishStatusQueryId, PageTagId and RolePermissionId were added.",
    "CofoundryDbContext and the *Map classes are absorbed into the annotations. SettingMap and RewriteRuleMap are referenced but not in the input and have no table in the schema, so they were left out. Trigger declarations have no counterpart.",
    "Small helper methods of the entities were kept, except Role.IsAnonymousRole and Role.IsSuperAdminRole, whose constants are not in the input. The interfaces of the entities, the exceptions for unloaded navigations and the application logic of the handlers were left out."
  ]
}
```