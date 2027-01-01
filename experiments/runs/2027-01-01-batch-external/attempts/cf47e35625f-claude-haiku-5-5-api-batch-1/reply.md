FILE: EmailDomain.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.HashSet;
import java.util.Set;
import org.hibernate.annotations.JdbcTypeCode;
import org.hibernate.type.SqlTypes;

@Entity
@Table(name = "EmailDomain", schema = "{{schema}}")
public class EmailDomain {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "EmailDomainId")
    private int emailDomainId;

    @Column(name = "Name", nullable = false)
    private String name;

    @JdbcTypeCode(SqlTypes.BINARY)
    @Column(name = "NameHash", nullable = false, length = 32)
    private byte[] nameHash;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime createDate;

    @OneToMany(mappedBy = "emailDomain", fetch = FetchType.LAZY)
    private Set<User> users = new HashSet<>();

    public int getEmailDomainId() { return emailDomainId; }
    public void setEmailDomainId(int emailDomainId) { this.emailDomainId = emailDomainId; }
    public String getName() { return name; }
    public void setName(String name) { this.name = name; }
    public byte[] getNameHash() { return nameHash; }
    public void setNameHash(byte[] nameHash) { this.nameHash = nameHash; }
    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
    public Set<User> getUsers() { return users; }
    public void setUsers(Set<User> users) { this.users = users; }
}
```

FILE: ImageAsset.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.HashSet;
import java.util.Set;
import org.hibernate.annotations.JdbcTypeCode;
import org.hibernate.type.SqlTypes;

@Entity
@Table(name = "ImageAsset", schema = "{{schema}}")
public class ImageAsset {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "ImageAssetId")
    private int imageAssetId;

    @Column(name = "FileName", nullable = false)
    private String fileName;

    @JdbcTypeCode(SqlTypes.VARCHAR)
    @Column(name = "FileNameOnDisk", nullable = false)
    private String fileNameOnDisk;

    @Column(name = "FileExtension", nullable = false)
    private String fileExtension;

    @JdbcTypeCode(SqlTypes.CHAR)
    @Column(name = "VerificationToken", nullable = false)
    private String verificationToken;

    @Column(name = "WidthInPixels", nullable = false)
    private int widthInPixels;

    @Column(name = "HeightInPixels", nullable = false)
    private int heightInPixels;

    @Column(name = "ImageCropAnchorLocationId")
    private Integer defaultAnchorLocation;

    @Column(name = "Title", nullable = false)
    private String title;

    @Column(name = "FileSizeInBytes", nullable = false)
    private long fileSizeInBytes;

    @Column(name = "FileUpdateDate", nullable = false)
    private LocalDateTime fileUpdateDate;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime createDate;

    @Column(name = "CreatorId", nullable = false)
    private int creatorId;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User creator;

    @Column(name = "UpdateDate", nullable = false)
    private LocalDateTime updateDate;

    @Column(name = "UpdaterId", nullable = false)
    private int updaterId;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "UpdaterId", insertable = false, updatable = false)
    private User updater;

    @OneToMany(mappedBy = "imageAsset", fetch = FetchType.LAZY)
    private Set<ImageAssetGroupItem> imageAssetGroupItems = new HashSet<>();

    @OneToMany(mappedBy = "imageAsset", fetch = FetchType.LAZY)
    private Set<ImageAssetTag> imageAssetTags = new HashSet<>();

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
    public Set<ImageAssetGroupItem> getImageAssetGroupItems() { return imageAssetGroupItems; }
    public void setImageAssetGroupItems(Set<ImageAssetGroupItem> imageAssetGroupItems) { this.imageAssetGroupItems = imageAssetGroupItems; }
    public Set<ImageAssetTag> getImageAssetTags() { return imageAssetTags; }
    public void setImageAssetTags(Set<ImageAssetTag> imageAssetTags) { this.imageAssetTags = imageAssetTags; }
}
```

FILE: ImageAssetGroup.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.HashSet;
import java.util.Set;

@Entity
@Table(name = "ImageAssetGroup", schema = "{{schema}}")
public class ImageAssetGroup {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "ImageAssetGroupId")
    private int imageAssetGroupId;

    @Column(name = "GroupName", nullable = false)
    private String groupName;

    @Column(name = "ParentImageAssetGroupId")
    private Integer parentImageAssetGroupId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "ParentImageAssetGroupId", insertable = false, updatable = false)
    private ImageAssetGroup parentImageAssetGroup;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime createDate;

    @Column(name = "CreatorId", nullable = false)
    private int creatorId;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User creator;

    @OneToMany(mappedBy = "imageAssetGroup", fetch = FetchType.LAZY)
    private Set<ImageAssetGroupItem> imageAssetGroupItems = new HashSet<>();

    @OneToMany(mappedBy = "parentImageAssetGroup", fetch = FetchType.LAZY)
    private Set<ImageAssetGroup> childImageAssetGroups = new HashSet<>();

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
    public Set<ImageAssetGroupItem> getImageAssetGroupItems() { return imageAssetGroupItems; }
    public void setImageAssetGroupItems(Set<ImageAssetGroupItem> imageAssetGroupItems) { this.imageAssetGroupItems = imageAssetGroupItems; }
    public Set<ImageAssetGroup> getChildImageAssetGroups() { return childImageAssetGroups; }
    public void setChildImageAssetGroups(Set<ImageAssetGroup> childImageAssetGroups) { this.childImageAssetGroups = childImageAssetGroups; }
}
```

FILE: ImageAssetGroupItem.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@Table(name = "ImageAssetGroupItem", schema = "{{schema}}")
@IdClass(ImageAssetGroupItemKey.class)
public class ImageAssetGroupItem {
    @Id
    @Column(name = "ImageAssetId")
    private int imageAssetId;

    @Id
    @Column(name = "ImageAssetGroupId")
    private int imageAssetGroupId;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "ImageAssetId", insertable = false, updatable = false)
    private ImageAsset imageAsset;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "ImageAssetGroupId", insertable = false, updatable = false)
    private ImageAssetGroup imageAssetGroup;

    @Column(name = "Ordering", nullable = false)
    private int ordering;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime createDate;

    @Column(name = "CreatorId", nullable = false)
    private int creatorId;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User creator;

    public int getImageAssetId() { return imageAssetId; }
    public void setImageAssetId(int imageAssetId) { this.imageAssetId = imageAssetId; }
    public int getImageAssetGroupId() { return imageAssetGroupId; }
    public void setImageAssetGroupId(int imageAssetGroupId) { this.imageAssetGroupId = imageAssetGroupId; }
    public ImageAsset getImageAsset() { return imageAsset; }
    public void setImageAsset(ImageAsset imageAsset) { this.imageAsset = imageAsset; }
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

FILE: ImageAssetGroupItemKey.java | JavaEntity
```java
package Shop;

import java.io.Serializable;
import java.util.Objects;

public class ImageAssetGroupItemKey implements Serializable {
    private int imageAssetId;
    private int imageAssetGroupId;

    public ImageAssetGroupItemKey() {}

    public ImageAssetGroupItemKey(int imageAssetId, int imageAssetGroupId) {
        this.imageAssetId = imageAssetId;
        this.imageAssetGroupId = imageAssetGroupId;
    }

    public int getImageAssetId() { return imageAssetId; }
    public void setImageAssetId(int imageAssetId) { this.imageAssetId = imageAssetId; }
    public int getImageAssetGroupId() { return imageAssetGroupId; }
    public void setImageAssetGroupId(int imageAssetGroupId) { this.imageAssetGroupId = imageAssetGroupId; }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (!(o instanceof ImageAssetGroupItemKey k)) return false;
        return imageAssetId == k.imageAssetId && imageAssetGroupId == k.imageAssetGroupId;
    }

    @Override
    public int hashCode() { return Objects.hash(imageAssetId, imageAssetGroupId); }
}
```

FILE: ImageAssetTag.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@Table(name = "ImageAssetTag", schema = "{{schema}}")
@IdClass(ImageAssetTagKey.class)
public class ImageAssetTag {
    @Id
    @Column(name = "ImageAssetId")
    private int imageAssetId;

    @Id
    @Column(name = "TagId")
    private int tagId;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "ImageAssetId", insertable = false, updatable = false)
    private ImageAsset imageAsset;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "TagId", insertable = false, updatable = false)
    private Tag tag;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime createDate;

    @Column(name = "CreatorId", nullable = false)
    private int creatorId;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User creator;

    public int getImageAssetId() { return imageAssetId; }
    public void setImageAssetId(int imageAssetId) { this.imageAssetId = imageAssetId; }
    public int getTagId() { return tagId; }
    public void setTagId(int tagId) { this.tagId = tagId; }
    public ImageAsset getImageAsset() { return imageAsset; }
    public void setImageAsset(ImageAsset imageAsset) { this.imageAsset = imageAsset; }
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

FILE: ImageAssetTagKey.java | JavaEntity
```java
package Shop;

import java.io.Serializable;
import java.util.Objects;

public class ImageAssetTagKey implements Serializable {
    private int imageAssetId;
    private int tagId;

    public ImageAssetTagKey() {}

    public ImageAssetTagKey(int imageAssetId, int tagId) {
        this.imageAssetId = imageAssetId;
        this.tagId = tagId;
    }

    public int getImageAssetId() { return imageAssetId; }
    public void setImageAssetId(int imageAssetId) { this.imageAssetId = imageAssetId; }
    public int getTagId() { return tagId; }
    public void setTagId(int tagId) { this.tagId = tagId; }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (!(o instanceof ImageAssetTagKey k)) return false;
        return imageAssetId == k.imageAssetId && tagId == k.tagId;
    }

    @Override
    public int hashCode() { return Objects.hash(imageAssetId, tagId); }
}
```

FILE: Locale.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.util.HashSet;
import java.util.Set;

@Entity
@Table(name = "Locale", schema = "{{schema}}")
public class Locale {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "LocaleId")
    private int localeId;

    @Column(name = "ParentLocaleId")
    private Integer parentLocaleId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "ParentLocaleId", insertable = false, updatable = false)
    private Locale parentLocale;

    @Column(name = "IETFLanguageTag", nullable = false)
    private String ietfLanguageTag;

    @Column(name = "LocaleName", nullable = false)
    private String localeName;

    @Column(name = "IsActive", nullable = false)
    private boolean isActive;

    @OneToMany(mappedBy = "parentLocale", fetch = FetchType.LAZY)
    private Set<Locale> childLocales = new HashSet<>();

    public int getLocaleId() { return localeId; }
    public void setLocaleId(int localeId) { this.localeId = localeId; }
    public Integer getParentLocaleId() { return parentLocaleId; }
    public void setParentLocaleId(Integer parentLocaleId) { this.parentLocaleId = parentLocaleId; }
    public Locale getParentLocale() { return parentLocale; }
    public void setParentLocale(Locale parentLocale) { this.parentLocale = parentLocale; }
    public String getIetfLanguageTag() { return ietfLanguageTag; }
    public void setIetfLanguageTag(String ietfLanguageTag) { this.ietfLanguageTag = ietfLanguageTag; }
    public String getLocaleName() { return localeName; }
    public void setLocaleName(String localeName) { this.localeName = localeName; }
    public boolean isActive() { return isActive; }
    public void setActive(boolean isActive) { this.isActive = isActive; }
    public Set<Locale> getChildLocales() { return childLocales; }
    public void setChildLocales(Set<Locale> childLocales) { this.childLocales = childLocales; }
}
```

FILE: Page.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.HashSet;
import java.util.Set;
import org.hibernate.annotations.JdbcTypeCode;
import org.hibernate.type.SqlTypes;

@Entity
@Table(name = "Page", schema = "{{schema}}")
public class Page {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageId")
    private int pageId;

    @Column(name = "PageDirectoryId", nullable = false)
    private int pageDirectoryId;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "PageDirectoryId", insertable = false, updatable = false)
    private PageDirectory pageDirectory;

    @Column(name = "LocaleId")
    private Integer localeId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "LocaleId", insertable = false, updatable = false)
    private Locale locale;

    @Column(name = "UrlPath", nullable = false)
    private String urlPath;

    @Column(name = "PageTypeId", nullable = false)
    private int pageTypeId;

    @JdbcTypeCode(SqlTypes.CHAR)
    @Column(name = "CustomEntityDefinitionCode")
    private String customEntityDefinitionCode;

    @JdbcTypeCode(SqlTypes.CHAR)
    @Column(name = "PublishStatusCode", nullable = false)
    private String publishStatusCode;

    @Column(name = "PublishDate")
    private LocalDateTime publishDate;

    @Column(name = "LastPublishDate")
    private LocalDateTime lastPublishDate;

    @Column(name = "AccessRuleViolationActionId", nullable = false)
    private int accessRuleViolationActionId;

    @JdbcTypeCode(SqlTypes.CHAR)
    @Column(name = "UserAreaCodeForSignInRedirect")
    private String userAreaCodeForSignInRedirect;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "UserAreaCodeForSignInRedirect", insertable = false, updatable = false)
    private UserArea userAreaForSignInRedirect;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime createDate;

    @Column(name = "CreatorId", nullable = false)
    private int creatorId;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User creator;

    @OneToMany(mappedBy = "page", fetch = FetchType.LAZY)
    private Set<PageGroupItem> pageGroupItems = new HashSet<>();

    @OneToMany(mappedBy = "page", fetch = FetchType.LAZY)
    private Set<PageTag> pageTags = new HashSet<>();

    @OneToMany(mappedBy = "page", fetch = FetchType.LAZY)
    private Set<PageVersion> pageVersions = new HashSet<>();

    @OneToMany(mappedBy = "page", fetch = FetchType.LAZY)
    private Set<PagePublishStatusQuery> pagePublishStatusQueries = new HashSet<>();

    @OneToMany(mappedBy = "page", fetch = FetchType.LAZY)
    private Set<PageAccessRule> accessRules = new HashSet<>();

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
    public Set<PageGroupItem> getPageGroupItems() { return pageGroupItems; }
    public void setPageGroupItems(Set<PageGroupItem> pageGroupItems) { this.pageGroupItems = pageGroupItems; }
    public Set<PageTag> getPageTags() { return pageTags; }
    public void setPageTags(Set<PageTag> pageTags) { this.pageTags = pageTags; }
    public Set<PageVersion> getPageVersions() { return pageVersions; }
    public void setPageVersions(Set<PageVersion> pageVersions) { this.pageVersions = pageVersions; }
    public Set<PagePublishStatusQuery> getPagePublishStatusQueries() { return pagePublishStatusQueries; }
    public void setPagePublishStatusQueries(Set<PagePublishStatusQuery> pagePublishStatusQueries) { this.pagePublishStatusQueries = pagePublishStatusQueries; }
    public Set<PageAccessRule> getAccessRules() { return accessRules; }
    public void setAccessRules(Set<PageAccessRule> accessRules) { this.accessRules = accessRules; }
}
```

FILE: PageAccessRule.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;
import org.hibernate.annotations.JdbcTypeCode;
import org.hibernate.type.SqlTypes;

@Entity
@Table(name = "PageAccessRule", schema = "{{schema}}")
public class PageAccessRule {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageAccessRuleId")
    private int pageAccessRuleId;

    @Column(name = "PageId", nullable = false)
    private int pageId;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "PageId", insertable = false, updatable = false)
    private Page page;

    @JdbcTypeCode(SqlTypes.CHAR)
    @Column(name = "UserAreaCode", nullable = false)
    private String userAreaCode;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "UserAreaCode", insertable = false, updatable = false)
    private UserArea userArea;

    @Column(name = "RoleId")
    private Integer roleId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "RoleId", insertable = false, updatable = false)
    private Role role;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime createDate;

    @Column(name = "CreatorId", nullable = false)
    private int creatorId;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User creator;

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
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.HashSet;
import java.util.Set;

@Entity
@Table(name = "PageBlockType", schema = "{{schema}}")
public class PageBlockType {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageBlockTypeId")
    private int pageBlockTypeId;

    @Column(name = "Name", nullable = false)
    private String name;

    @Column(name = "Description")
    private String description;

    @Column(name = "FileName", nullable = false)
    private String fileName;

    @Column(name = "IsArchived", nullable = false)
    private boolean isArchived;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime createDate;

    @Column(name = "UpdateDate", nullable = false)
    private LocalDateTime updateDate;

    @OneToMany(mappedBy = "pageBlockType", fetch = FetchType.LAZY)
    private Set<PageBlockTypeTemplate> pageBlockTemplates = new HashSet<>();

    @OneToMany(mappedBy = "pageBlockType", fetch = FetchType.LAZY)
    private Set<PageVersionBlock> pageVersionBlocks = new HashSet<>();

    public int getPageBlockTypeId() { return pageBlockTypeId; }
    public void setPageBlockTypeId(int pageBlockTypeId) { this.pageBlockTypeId = pageBlockTypeId; }
    public String getName() { return name; }
    public void setName(String name) { this.name = name; }
    public String getDescription() { return description; }
    public void setDescription(String description) { this.description = description; }
    public String getFileName() { return fileName; }
    public void setFileName(String fileName) { this.fileName = fileName; }
    public boolean isArchived() { return isArchived; }
    public void setArchived(boolean isArchived) { this.isArchived = isArchived; }
    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
    public LocalDateTime getUpdateDate() { return updateDate; }
    public void setUpdateDate(LocalDateTime updateDate) { this.updateDate = updateDate; }
    public Set<PageBlockTypeTemplate> getPageBlockTemplates() { return pageBlockTemplates; }
    public void setPageBlockTemplates(Set<PageBlockTypeTemplate> pageBlockTemplates) { this.pageBlockTemplates = pageBlockTemplates; }
    public Set<PageVersionBlock> getPageVersionBlocks() { return pageVersionBlocks; }
    public void setPageVersionBlocks(Set<PageVersionBlock> pageVersionBlocks) { this.pageVersionBlocks = pageVersionBlocks; }
}
```

FILE: PageBlockTypeTemplate.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@Table(name = "PageBlockTypeTemplate", schema = "{{schema}}")
public class PageBlockTypeTemplate {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageBlockTypeTemplateId")
    private int pageBlockTypeTemplateId;

    @Column(name = "PageBlockTypeId", nullable = false)
    private int pageBlockTypeId;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "PageBlockTypeId", insertable = false, updatable = false)
    private PageBlockType pageBlockType;

    @Column(name = "Name", nullable = false)
    private String name;

    @Column(name = "FileName", nullable = false)
    private String fileName;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime createDate;

    @Column(name = "Description")
    private String description;

    public int getPageBlockTypeTemplateId() { return pageBlockTypeTemplateId; }
    public void setPageBlockTypeTemplateId(int pageBlockTypeTemplateId) { this.pageBlockTypeTemplateId = pageBlockTypeTemplateId; }
    public int getPageBlockTypeId() { return pageBlockTypeId; }
    public void setPageBlockTypeId(int pageBlockTypeId) { this.pageBlockTypeId = pageBlockTypeId; }
    public PageBlockType getPageBlockType() { return pageBlockType; }
    public void setPageBlockType(PageBlockType pageBlockType) { this.pageBlockType = pageBlockType; }
    public String getName() { return name; }
    public void setName(String name) { this.name = name; }
    public String getFileName() { return fileName; }
    public void setFileName(String fileName) { this.fileName = fileName; }
    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
    public String getDescription() { return description; }
    public void setDescription(String description) { this.description = description; }
}
```

FILE: PageDirectory.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.HashSet;
import java.util.Set;
import org.hibernate.annotations.JdbcTypeCode;
import org.hibernate.type.SqlTypes;

@Entity
@Table(name = "PageDirectory", schema = "{{schema}}")
public class PageDirectory {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageDirectoryId")
    private int pageDirectoryId;

    @Column(name = "ParentPageDirectoryId")
    private Integer parentPageDirectoryId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "ParentPageDirectoryId", insertable = false, updatable = false)
    private PageDirectory parentPageDirectory;

    @Column(name = "Name")
    private String name;

    @Column(name = "UrlPath", nullable = false)
    private String urlPath;

    @Column(name = "AccessRuleViolationActionId")
    private int accessRuleViolationActionId;

    @JdbcTypeCode(SqlTypes.CHAR)
    @Column(name = "UserAreaCodeForSignInRedirect")
    private String userAreaCodeForSignInRedirect;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "UserAreaCodeForSignInRedirect", insertable = false, updatable = false)
    private UserArea userAreaForSignInRedirect;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime createDate;

    @Column(name = "CreatorId", nullable = false)
    private int creatorId;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User creator;

    @OneToMany(mappedBy = "pageDirectory", fetch = FetchType.LAZY)
    private Set<Page> pages = new HashSet<>();

    @OneToMany(mappedBy = "parentPageDirectory", fetch = FetchType.LAZY)
    private Set<PageDirectory> childPageDirectories = new HashSet<>();

    @OneToMany(mappedBy = "pageDirectory", fetch = FetchType.LAZY)
    private Set<PageDirectoryLocale> pageDirectoryLocales = new HashSet<>();

    @OneToMany(mappedBy = "pageDirectory", fetch = FetchType.LAZY)
    private Set<PageDirectoryAccessRule> accessRules = new HashSet<>();

    @OneToMany(mappedBy = "descendantPageDirectory", fetch = FetchType.LAZY)
    private Set<PageDirectoryClosure> ancestorPageDirectories = new HashSet<>();

    @OneToMany(mappedBy = "ancestorPageDirectory", fetch = FetchType.LAZY)
    private Set<PageDirectoryClosure> descendantPageDirectories = new HashSet<>();

    @OneToOne(mappedBy = "pageDirectory", fetch = FetchType.LAZY)
    private PageDirectoryPath pageDirectoryPath;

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
    public Set<Page> getPages() { return pages; }
    public void setPages(Set<Page> pages) { this.pages = pages; }
    public Set<PageDirectory> getChildPageDirectories() { return childPageDirectories; }
    public void setChildPageDirectories(Set<PageDirectory> childPageDirectories) { this.childPageDirectories = childPageDirectories; }
    public Set<PageDirectoryLocale> getPageDirectoryLocales() { return pageDirectoryLocales; }
    public void setPageDirectoryLocales(Set<PageDirectoryLocale> pageDirectoryLocales) { this.pageDirectoryLocales = pageDirectoryLocales; }
    public Set<PageDirectoryAccessRule> getAccessRules() { return accessRules; }
    public void setAccessRules(Set<PageDirectoryAccessRule> accessRules) { this.accessRules = accessRules; }
    public Set<PageDirectoryClosure> getAncestorPageDirectories() { return ancestorPageDirectories; }
    public void setAncestorPageDirectories(Set<PageDirectoryClosure> ancestorPageDirectories) { this.ancestorPageDirectories = ancestorPageDirectories; }
    public Set<PageDirectoryClosure> getDescendantPageDirectories() { return descendantPageDirectories; }
    public void setDescendantPageDirectories(Set<PageDirectoryClosure> descendantPageDirectories) { this.descendantPageDirectories = descendantPageDirectories; }
    public PageDirectoryPath getPageDirectoryPath() { return pageDirectoryPath; }
    public void setPageDirectoryPath(PageDirectoryPath pageDirectoryPath) { this.pageDirectoryPath = pageDirectoryPath; }
}
```

FILE: PageDirectoryAccessRule.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;
import org.hibernate.annotations.JdbcTypeCode;
import org.hibernate.type.SqlTypes;

@Entity
@Table(name = "PageDirectoryAccessRule", schema = "{{schema}}")
public class PageDirectoryAccessRule {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageDirectoryAccessRuleId")
    private int pageDirectoryAccessRuleId;

    @Column(name = "PageDirectoryId", nullable = false)
    private int pageDirectoryId;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "PageDirectoryId", insertable = false, updatable = false)
    private PageDirectory pageDirectory;

    @JdbcTypeCode(SqlTypes.CHAR)
    @Column(name = "UserAreaCode", nullable = false)
    private String userAreaCode;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "UserAreaCode", insertable = false, updatable = false)
    private UserArea userArea;

    @Column(name = "RoleId")
    private Integer roleId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "RoleId", insertable = false, updatable = false)
    private Role role;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime createDate;

    @Column(name = "CreatorId", nullable = false)
    private int creatorId;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User creator;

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

FILE: PageDirectoryClosure.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;

@Entity
@Table(name = "PageDirectoryClosure", schema = "{{schema}}")
@IdClass(PageDirectoryClosureKey.class)
public class PageDirectoryClosure {
    @Id
    @Column(name = "AncestorPageDirectoryId")
    private int ancestorPageDirectoryId;

    @Id
    @Column(name = "DescendantPageDirectoryId")
    private int descendantPageDirectoryId;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "AncestorPageDirectoryId", insertable = false, updatable = false)
    private PageDirectory ancestorPageDirectory;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "DescendantPageDirectoryId", insertable = false, updatable = false)
    private PageDirectory descendantPageDirectory;

    @Column(name = "Distance", nullable = false)
    private int distance;

    public int getAncestorPageDirectoryId() { return ancestorPageDirectoryId; }
    public void setAncestorPageDirectoryId(int ancestorPageDirectoryId) { this.ancestorPageDirectoryId = ancestorPageDirectoryId; }
    public int getDescendantPageDirectoryId() { return descendantPageDirectoryId; }
    public void setDescendantPageDirectoryId(int descendantPageDirectoryId) { this.descendantPageDirectoryId = descendantPageDirectoryId; }
    public PageDirectory getAncestorPageDirectory() { return ancestorPageDirectory; }
    public void setAncestorPageDirectory(PageDirectory ancestorPageDirectory) { this.ancestorPageDirectory = ancestorPageDirectory; }
    public PageDirectory getDescendantPageDirectory() { return descendantPageDirectory; }
    public void setDescendantPageDirectory(PageDirectory descendantPageDirectory) { this.descendantPageDirectory = descendantPageDirectory; }
    public int getDistance() { return distance; }
    public void setDistance(int distance) { this.distance = distance; }
}
```

FILE: PageDirectoryClosureKey.java | JavaEntity
```java
package Shop;

import java.io.Serializable;
import java.util.Objects;

public class PageDirectoryClosureKey implements Serializable {
    private int ancestorPageDirectoryId;
    private int descendantPageDirectoryId;

    public PageDirectoryClosureKey() {}

    public PageDirectoryClosureKey(int ancestorPageDirectoryId, int descendantPageDirectoryId) {
        this.ancestorPageDirectoryId = ancestorPageDirectoryId;
        this.descendantPageDirectoryId = descendantPageDirectoryId;
    }

    public int getAncestorPageDirectoryId() { return ancestorPageDirectoryId; }
    public void setAncestorPageDirectoryId(int ancestorPageDirectoryId) { this.ancestorPageDirectoryId = ancestorPageDirectoryId; }
    public int getDescendantPageDirectoryId() { return descendantPageDirectoryId; }
    public void setDescendantPageDirectoryId(int descendantPageDirectoryId) { this.descendantPageDirectoryId = descendantPageDirectoryId; }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (!(o instanceof PageDirectoryClosureKey k)) return false;
        return ancestorPageDirectoryId == k.ancestorPageDirectoryId && descendantPageDirectoryId == k.descendantPageDirectoryId;
    }

    @Override
    public int hashCode() { return Objects.hash(ancestorPageDirectoryId, descendantPageDirectoryId); }
}
```

FILE: PageDirectoryLocale.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@Table(name = "PageDirectoryLocale", schema = "{{schema}}")
public class PageDirectoryLocale {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageDirectoryLocaleId")
    private int pageDirectoryLocaleId;

    @Column(name = "PageDirectoryId", nullable = false)
    private int pageDirectoryId;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "PageDirectoryId", insertable = false, updatable = false)
    private PageDirectory pageDirectory;

    @Column(name = "LocaleId", nullable = false)
    private int localeId;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "LocaleId", insertable = false, updatable = false)
    private Locale locale;

    @Column(name = "UrlPath", nullable = false)
    private String urlPath;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime createDate;

    @Column(name = "CreatorId", nullable = false)
    private int creatorId;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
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
package Shop;

import jakarta.persistence.*;
import org.hibernate.annotations.JdbcTypeCode;
import org.hibernate.type.SqlTypes;

@Entity
@Table(name = "PageDirectoryPath", schema = "{{schema}}")
public class PageDirectoryPath {
    @Id
    @Column(name = "PageDirectoryId")
    private int pageDirectoryId;

    @OneToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "PageDirectoryId", insertable = false, updatable = false)
    private PageDirectory pageDirectory;

    @Column(name = "Depth", nullable = false)
    private int depth;

    @Column(name = "FullUrlPath", nullable = false)
    private String fullUrlPath;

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
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.HashSet;
import java.util.Set;

@Entity
@Table(name = "PageGroup", schema = "{{schema}}")
public class PageGroup {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageGroupId")
    private int pageGroupId;

    @Column(name = "GroupName", nullable = false)
    private String groupName;

    @Column(name = "ParentPageGroupId")
    private Integer parentGroupId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "ParentPageGroupId", insertable = false, updatable = false)
    private PageGroup parentPageGroup;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime createDate;

    @Column(name = "CreatorId", nullable = false)
    private int creatorId;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User creator;

    @OneToMany(mappedBy = "pageGroup", fetch = FetchType.LAZY)
    private Set<PageGroupItem> pageGroupItems = new HashSet<>();

    @OneToMany(mappedBy = "parentPageGroup", fetch = FetchType.LAZY)
    private Set<PageGroup> childPageGroups = new HashSet<>();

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
    public Set<PageGroupItem> getPageGroupItems() { return pageGroupItems; }
    public void setPageGroupItems(Set<PageGroupItem> pageGroupItems) { this.pageGroupItems = pageGroupItems; }
    public Set<PageGroup> getChildPageGroups() { return childPageGroups; }
    public void setChildPageGroups(Set<PageGroup> childPageGroups) { this.childPageGroups = childPageGroups; }
}
```

FILE: PageGroupItem.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@Table(name = "PageGroupItem", schema = "{{schema}}")
@IdClass(PageGroupItemKey.class)
public class PageGroupItem {
    @Id
    @Column(name = "PageId")
    private int pageId;

    @Id
    @Column(name = "PageGroupId")
    private int pageGroupId;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "PageId", insertable = false, updatable = false)
    private Page page;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "PageGroupId", insertable = false, updatable = false)
    private PageGroup pageGroup;

    @Column(name = "Ordering", nullable = false)
    private int ordering;

    @Column(name = "CreatorId", nullable = false)
    private int creatorId;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User creator;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime createDate;

    public int getPageId() { return pageId; }
    public void setPageId(int pageId) { this.pageId = pageId; }
    public int getPageGroupId() { return pageGroupId; }
    public void setPageGroupId(int pageGroupId) { this.pageGroupId = pageGroupId; }
    public Page getPage() { return page; }
    public void setPage(Page page) { this.page = page; }
    public PageGroup getPageGroup() { return pageGroup; }
    public void setPageGroup(PageGroup pageGroup) { this.pageGroup = pageGroup; }
    public int getOrdering() { return ordering; }
    public void setOrdering(int ordering) { this.ordering = ordering; }
    public int getCreatorId() { return creatorId; }
    public void setCreatorId(int creatorId) { this.creatorId = creatorId; }
    public User getCreator() { return creator; }
    public void setCreator(User creator) { this.creator = creator; }
    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
}
```

FILE: PageGroupItemKey.java | JavaEntity
```java
package Shop;

import java.io.Serializable;
import java.util.Objects;

public class PageGroupItemKey implements Serializable {
    private int pageId;
    private int pageGroupId;

    public PageGroupItemKey() {}

    public PageGroupItemKey(int pageId, int pageGroupId) {
        this.pageId = pageId;
        this.pageGroupId = pageGroupId;
    }

    public int getPageId() { return pageId; }
    public void setPageId(int pageId) { this.pageId = pageId; }
    public int getPageGroupId() { return pageGroupId; }
    public void setPageGroupId(int pageGroupId) { this.pageGroupId = pageGroupId; }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (!(o instanceof PageGroupItemKey k)) return false;
        return pageId == k.pageId && pageGroupId == k.pageGroupId;
    }

    @Override
    public int hashCode() { return Objects.hash(pageId, pageGroupId); }
}
```

FILE: PagePublishStatusQuery.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;

@Entity
@Table(name = "PagePublishStatusQuery", schema = "{{schema}}")
@IdClass(PagePublishStatusQueryKey.class)
public class PagePublishStatusQuery {
    @Id
    @Column(name = "PageId")
    private int pageId;

    @Id
    @Column(name = "PublishStatusQueryId")
    private short publishStatusQueryId;

    @Column(name = "PageVersionId", nullable = false)
    private int pageVersionId;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "PageId", insertable = false, updatable = false)
    private Page page;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "PageVersionId", insertable = false, updatable = false)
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

FILE: PagePublishStatusQueryKey.java | JavaEntity
```java
package Shop;

import java.io.Serializable;
import java.util.Objects;

public class PagePublishStatusQueryKey implements Serializable {
    private int pageId;
    private short publishStatusQueryId;

    public PagePublishStatusQueryKey() {}

    public PagePublishStatusQueryKey(int pageId, short publishStatusQueryId) {
        this.pageId = pageId;
        this.publishStatusQueryId = publishStatusQueryId;
    }

    public int getPageId() { return pageId; }
    public void setPageId(int pageId) { this.pageId = pageId; }
    public short getPublishStatusQueryId() { return publishStatusQueryId; }
    public void setPublishStatusQueryId(short publishStatusQueryId) { this.publishStatusQueryId = publishStatusQueryId; }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (!(o instanceof PagePublishStatusQueryKey k)) return false;
        return pageId == k.pageId && publishStatusQueryId == k.publishStatusQueryId;
    }

    @Override
    public int hashCode() { return Objects.hash(pageId, publishStatusQueryId); }
}
```

FILE: PageTag.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@Table(name = "PageTag", schema = "{{schema}}")
@IdClass(PageTagKey.class)
public class PageTag {
    @Id
    @Column(name = "PageId")
    private int pageId;

    @Id
    @Column(name = "TagId")
    private int tagId;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "PageId", insertable = false, updatable = false)
    private Page page;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "TagId", insertable = false, updatable = false)
    private Tag tag;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime createDate;

    @Column(name = "CreatorId", nullable = false)
    private int creatorId;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User creator;

    public int getPageId() { return pageId; }
    public void setPageId(int pageId) { this.pageId = pageId; }
    public int getTagId() { return tagId; }
    public void setTagId(int tagId) { this.tagId = tagId; }
    public Page getPage() { return page; }
    public void setPage(Page page) { this.page = page; }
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

FILE: PageTagKey.java | JavaEntity
```java
package Shop;

import java.io.Serializable;
import java.util.Objects;

public class PageTagKey implements Serializable {
    private int pageId;
    private int tagId;

    public PageTagKey() {}

    public PageTagKey(int pageId, int tagId) {
        this.pageId = pageId;
        this.tagId = tagId;
    }

    public int getPageId() { return pageId; }
    public void setPageId(int pageId) { this.pageId = pageId; }
    public int getTagId() { return tagId; }
    public void setTagId(int tagId) { this.tagId = tagId; }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (!(o instanceof PageTagKey k)) return false;
        return pageId == k.pageId && tagId == k.tagId;
    }

    @Override
    public int hashCode() { return Objects.hash(pageId, tagId); }
}
```

FILE: PageTemplate.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.HashSet;
import java.util.Set;
import org.hibernate.annotations.JdbcTypeCode;
import org.hibernate.type.SqlTypes;

@Entity
@Table(name = "PageTemplate", schema = "{{schema}}")
public class PageTemplate {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageTemplateId")
    private int pageTemplateId;

    @Column(name = "PageTypeId", nullable = false)
    private int pageTypeId;

    @Column(name = "FileName", nullable = false)
    private String fileName;

    @Column(name = "FullPath", nullable = false)
    private String fullPath;

    @Column(name = "Name", nullable = false)
    private String name;

    @Column(name = "Description")
    private String description;

    @JdbcTypeCode(SqlTypes.CHAR)
    @Column(name = "CustomEntityDefinitionCode")
    private String customEntityDefinitionCode;

    @Column(name = "CustomEntityModelType")
    private String customEntityModelType;

    @Column(name = "IsArchived", nullable = false)
    private boolean isArchived;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime createDate;

    @Column(name = "UpdateDate", nullable = false)
    private LocalDateTime updateDate;

    @OneToMany(mappedBy = "pageTemplate", fetch = FetchType.LAZY)
    private Set<PageTemplateRegion> pageTemplateRegions = new HashSet<>();

    @OneToMany(mappedBy = "pageTemplate", fetch = FetchType.LAZY)
    private Set<PageVersion> pageVersions = new HashSet<>();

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
    public boolean isArchived() { return isArchived; }
    public void setArchived(boolean isArchived) { this.isArchived = isArchived; }
    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
    public LocalDateTime getUpdateDate() { return updateDate; }
    public void setUpdateDate(LocalDateTime updateDate) { this.updateDate = updateDate; }
    public Set<PageTemplateRegion> getPageTemplateRegions() { return pageTemplateRegions; }
    public void setPageTemplateRegions(Set<PageTemplateRegion> pageTemplateRegions) { this.pageTemplateRegions = pageTemplateRegions; }
    public Set<PageVersion> getPageVersions() { return pageVersions; }
    public void setPageVersions(Set<PageVersion> pageVersions) { this.pageVersions = pageVersions; }
}
```

FILE: PageTemplateRegion.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.HashSet;
import java.util.Set;

@Entity
@Table(name = "PageTemplateRegion", schema = "{{schema}}")
public class PageTemplateRegion {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageTemplateRegionId")
    private int pageTemplateRegionId;

    @Column(name = "PageTemplateId", nullable = false)
    private int pageTemplateId;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "PageTemplateId", insertable = false, updatable = false)
    private PageTemplate pageTemplate;

    @Column(name = "Name", nullable = false)
    private String name;

    @Column(name = "IsCustomEntityRegion", nullable = false)
    private boolean isCustomEntityRegion;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime createDate;

    @Column(name = "UpdateDate", nullable = false)
    private LocalDateTime updateDate;

    @OneToMany(mappedBy = "pageTemplateRegion", fetch = FetchType.LAZY)
    private Set<PageVersionBlock> pageVersionBlocks = new HashSet<>();

    public int getPageTemplateRegionId() { return pageTemplateRegionId; }
    public void setPageTemplateRegionId(int pageTemplateRegionId) { this.pageTemplateRegionId = pageTemplateRegionId; }
    public int getPageTemplateId() { return pageTemplateId; }
    public void setPageTemplateId(int pageTemplateId) { this.pageTemplateId = pageTemplateId; }
    public PageTemplate getPageTemplate() { return pageTemplate; }
    public void setPageTemplate(PageTemplate pageTemplate) { this.pageTemplate = pageTemplate; }
    public String getName() { return name; }
    public void setName(String name) { this.name = name; }
    public boolean isCustomEntityRegion() { return isCustomEntityRegion; }
    public void setCustomEntityRegion(boolean isCustomEntityRegion) { this.isCustomEntityRegion = isCustomEntityRegion; }
    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
    public LocalDateTime getUpdateDate() { return updateDate; }
    public void setUpdateDate(LocalDateTime updateDate) { this.updateDate = updateDate; }
    public Set<PageVersionBlock> getPageVersionBlocks() { return pageVersionBlocks; }
    public void setPageVersionBlocks(Set<PageVersionBlock> pageVersionBlocks) { this.pageVersionBlocks = pageVersionBlocks; }
}
```

FILE: PageVersion.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.HashSet;
import java.util.Set;
import org.hibernate.annotations.JdbcTypeCode;
import org.hibernate.type.SqlTypes;

@Entity
@Table(name = "PageVersion", schema = "{{schema}}")
public class PageVersion {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageVersionId")
    private int pageVersionId;

    @Column(name = "PageId", nullable = false)
    private int pageId;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "PageId", insertable = false, updatable = false)
    private Page page;

    @Column(name = "PageTemplateId", nullable = false)
    private int pageTemplateId;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "PageTemplateId", insertable = false, updatable = false)
    private PageTemplate pageTemplate;

    @Column(name = "DisplayVersion", nullable = false)
    private int displayVersion;

    @Column(name = "Title", nullable = false)
    private String title;

    @Column(name = "MetaDescription")
    private String metaDescription;

    @Column(name = "WorkFlowStatusId", nullable = false)
    private int workFlowStatusId;

    @Column(name = "ExcludeFromSitemap", nullable = false)
    private boolean excludeFromSitemap;

    @Column(name = "OpenGraphTitle")
    private String openGraphTitle;

    @Column(name = "OpenGraphDescription")
    private String openGraphDescription;

    @Column(name = "OpenGraphImageId")
    private Integer openGraphImageId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "OpenGraphImageId", insertable = false, updatable = false)
    private ImageAsset openGraphImageAsset;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime createDate;

    @Column(name = "CreatorId", nullable = false)
    private int creatorId;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User creator;

    @OneToMany(mappedBy = "pageVersion", fetch = FetchType.LAZY)
    private Set<PagePublishStatusQuery> pagePublishStatusQueries = new HashSet<>();

    @OneToMany(mappedBy = "pageVersion", fetch = FetchType.LAZY)
    private Set<PageVersionBlock> pageVersionBlocks = new HashSet<>();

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
    public boolean isExcludeFromSitemap() { return excludeFromSitemap; }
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
    public Set<PagePublishStatusQuery> getPagePublishStatusQueries() { return pagePublishStatusQueries; }
    public void setPagePublishStatusQueries(Set<PagePublishStatusQuery> pagePublishStatusQueries) { this.pagePublishStatusQueries = pagePublishStatusQueries; }
    public Set<PageVersionBlock> getPageVersionBlocks() { return pageVersionBlocks; }
    public void setPageVersionBlocks(Set<PageVersionBlock> pageVersionBlocks) { this.pageVersionBlocks = pageVersionBlocks; }
}
```

FILE: PageVersionBlock.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@Table(name = "PageVersionBlock", schema = "{{schema}}")
public class PageVersionBlock {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageVersionBlockId")
    private int pageVersionBlockId;

    @Column(name = "PageVersionId", nullable = false)
    private int pageVersionId;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "PageVersionId", insertable = false, updatable = false)
    private PageVersion pageVersion;

    @Column(name = "PageTemplateRegionId", nullable = false)
    private int pageTemplateRegionId;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "PageTemplateRegionId", insertable = false, updatable = false)
    private PageTemplateRegion pageTemplateRegion;

    @Column(name = "PageBlockTypeId", nullable = false)
    private int pageBlockTypeId;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "PageBlockTypeId", insertable = false, updatable = false)
    private PageBlockType pageBlockType;

    @Column(name = "SerializedData", nullable = false)
    private String serializedData;

    @Column(name = "Ordering", nullable = false)
    private int ordering;

    @Column(name = "PageBlockTypeTemplateId")
    private Integer pageBlockTypeTemplateId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageBlockTypeTemplateId", insertable = false, updatable = false)
    private PageBlockTypeTemplate pageBlockTypeTemplate;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime createDate;

    @Column(name = "CreatorId", nullable = false)
    private int creatorId;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User creator;

    @Column(name = "UpdateDate", nullable = false)
    private LocalDateTime updateDate;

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
package Shop;

import jakarta.persistence.*;
import java.util.HashSet;
import java.util.Set;
import org.hibernate.annotations.JdbcTypeCode;
import org.hibernate.type.SqlTypes;

@Entity
@Table(name = "Permission", schema = "{{schema}}")
public class Permission {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PermissionId")
    private int permissionId;

    @JdbcTypeCode(SqlTypes.CHAR)
    @Column(name = "EntityDefinitionCode")
    private String entityDefinitionCode;

    @JdbcTypeCode(SqlTypes.CHAR)
    @Column(name = "PermissionCode", nullable = false)
    private String permissionCode;

    @OneToMany(mappedBy = "permission", fetch = FetchType.LAZY)
    private Set<RolePermission> rolePermissions = new HashSet<>();

    public int getPermissionId() { return permissionId; }
    public void setPermissionId(int permissionId) { this.permissionId = permissionId; }
    public String getEntityDefinitionCode() { return entityDefinitionCode; }
    public void setEntityDefinitionCode(String entityDefinitionCode) { this.entityDefinitionCode = entityDefinitionCode; }
    public String getPermissionCode() { return permissionCode; }
    public void setPermissionCode(String permissionCode) { this.permissionCode = permissionCode; }
    public Set<RolePermission> getRolePermissions() { return rolePermissions; }
    public void setRolePermissions(Set<RolePermission> rolePermissions) { this.rolePermissions = rolePermissions; }
}
```

FILE: Role.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.util.HashSet;
import java.util.Set;
import org.hibernate.annotations.JdbcTypeCode;
import org.hibernate.type.SqlTypes;

@Entity
@Table(name = "Role", schema = "{{schema}}")
public class Role {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "RoleId")
    private int roleId;

    @Column(name = "Title", nullable = false)
    private String title;

    @JdbcTypeCode(SqlTypes.CHAR)
    @Column(name = "RoleCode")
    private String roleCode;

    @JdbcTypeCode(SqlTypes.CHAR)
    @Column(name = "UserAreaCode", nullable = false)
    private String userAreaCode;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "UserAreaCode", insertable = false, updatable = false)
    private UserArea userArea;

    @OneToMany(mappedBy = "role", fetch = FetchType.LAZY)
    private Set<RolePermission> rolePermissions = new HashSet<>();

    @OneToMany(mappedBy = "role", fetch = FetchType.LAZY)
    private Set<PageAccessRule> pageAccessRules = new HashSet<>();

    @OneToMany(mappedBy = "role", fetch = FetchType.LAZY)
    private Set<PageDirectoryAccessRule> pageDirectoryAccessRules = new HashSet<>();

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
    public Set<RolePermission> getRolePermissions() { return rolePermissions; }
    public void setRolePermissions(Set<RolePermission> rolePermissions) { this.rolePermissions = rolePermissions; }
    public Set<PageAccessRule> getPageAccessRules() { return pageAccessRules; }
    public void setPageAccessRules(Set<PageAccessRule> pageAccessRules) { this.pageAccessRules = pageAccessRules; }
    public Set<PageDirectoryAccessRule> getPageDirectoryAccessRules() { return pageDirectoryAccessRules; }
    public void setPageDirectoryAccessRules(Set<PageDirectoryAccessRule> pageDirectoryAccessRules) { this.pageDirectoryAccessRules = pageDirectoryAccessRules; }
}
```

FILE: RolePermission.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;

@Entity
@Table(name = "RolePermission", schema = "{{schema}}")
@IdClass(RolePermissionKey.class)
public class RolePermission {
    @Id
    @Column(name = "RoleId")
    private int roleId;

    @Id
    @Column(name = "PermissionId")
    private int permissionId;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "RoleId", insertable = false, updatable = false)
    private Role role;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "PermissionId", insertable = false, updatable = false)
    private Permission permission;

    public int getRoleId() { return roleId; }
    public void setRoleId(int roleId) { this.roleId = roleId; }
    public int getPermissionId() { return permissionId; }
    public void setPermissionId(int permissionId) { this.permissionId = permissionId; }
    public Role getRole() { return role; }
    public void setRole(Role role) { this.role = role; }
    public Permission getPermission() { return permission; }
    public void setPermission(Permission permission) { this.permission = permission; }
}
```

FILE: RolePermissionKey.java | JavaEntity
```java
package Shop;

import java.io.Serializable;
import java.util.Objects;

public class RolePermissionKey implements Serializable {
    private int roleId;
    private int permissionId;

    public RolePermissionKey() {}

    public RolePermissionKey(int roleId, int permissionId) {
        this.roleId = roleId;
        this.permissionId = permissionId;
    }

    public int getRoleId() { return roleId; }
    public void setRoleId(int roleId) { this.roleId = roleId; }
    public int getPermissionId() { return permissionId; }
    public void setPermissionId(int permissionId) { this.permissionId = permissionId; }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (!(o instanceof RolePermissionKey k)) return false;
        return roleId == k.roleId && permissionId == k.permissionId;
    }

    @Override
    public int hashCode() { return Objects.hash(roleId, permissionId); }
}
```

FILE: Tag.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@Table(name = "Tag", schema = "{{schema}}")
public class Tag {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "TagId")
    private int tagId;

    @Column(name = "TagText", nullable = false)
    private String tagText;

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
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;
import org.hibernate.annotations.JdbcTypeCode;
import org.hibernate.type.SqlTypes;

@Entity
@Table(name = "`User`", schema = "{{schema}}")
public class User {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "UserId")
    private int userId;

    @Column(name = "FirstName")
    private String firstName;

    @Column(name = "LastName")
    private String lastName;

    @Column(name = "DisplayName")
    private String displayName;

    @Column(name = "Email")
    private String email;

    @Column(name = "UniqueEmail")
    private String uniqueEmail;

    @Column(name = "Username", nullable = false)
    private String username;

    @Column(name = "UniqueUsername", nullable = false)
    private String uniqueUsername;

    @Column(name = "EmailDomainId")
    private Integer emailDomainId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "EmailDomainId", insertable = false, updatable = false)
    private EmailDomain emailDomain;

    @Column(name = "Password")
    private String password;

    @Column(name = "PasswordHashVersion")
    private Integer passwordHashVersion;

    @Column(name = "SecurityStamp", nullable = false)
    private String securityStamp;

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

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "RoleId", insertable = false, updatable = false)
    private Role role;

    @JdbcTypeCode(SqlTypes.CHAR)
    @Column(name = "UserAreaCode", nullable = false)
    private String userAreaCode;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "UserAreaCode", insertable = false, updatable = false)
    private UserArea userArea;

    @Column(name = "IsSystemAccount", nullable = false)
    private boolean isSystemAccount;

    @Column(name = "AccountVerifiedDate")
    private LocalDateTime accountVerifiedDate;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime createDate;

    @Column(name = "CreatorId")
    private Integer creatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User creator;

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
    public boolean isRequirePasswordChange() { return requirePasswordChange; }
    public void setRequirePasswordChange(boolean requirePasswordChange) { this.requirePasswordChange = requirePasswordChange; }
    public int getRoleId() { return roleId; }
    public void setRoleId(int roleId) { this.roleId = roleId; }
    public Role getRole() { return role; }
    public void setRole(Role role) { this.role = role; }
    public String getUserAreaCode() { return userAreaCode; }
    public void setUserAreaCode(String userAreaCode) { this.userAreaCode = userAreaCode; }
    public UserArea getUserArea() { return userArea; }
    public void setUserArea(UserArea userArea) { this.userArea = userArea; }
    public boolean isSystemAccount() { return isSystemAccount; }
    public void setSystemAccount(boolean isSystemAccount) { this.isSystemAccount = isSystemAccount; }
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
package Shop;

import jakarta.persistence.*;
import java.util.HashSet;
import java.util.Set;
import org.hibernate.annotations.JdbcTypeCode;
import org.hibernate.type.SqlTypes;

@Entity
@Table(name = "UserArea", schema = "{{schema}}")
public class UserArea {
    @Id
    @JdbcTypeCode(SqlTypes.CHAR)
    @Column(name = "UserAreaCode", length = 3)
    private String userAreaCode;

    @Column(name = "Name", nullable = false)
    private String name;

    @OneToMany(mappedBy = "userArea", fetch = FetchType.LAZY)
    private Set<User> users = new HashSet<>();

    @OneToMany(mappedBy = "userArea", fetch = FetchType.LAZY)
    private Set<PageAccessRule> pageAccessRules = new HashSet<>();

    @OneToMany(mappedBy = "userArea", fetch = FetchType.LAZY)
    private Set<PageDirectoryAccessRule> pageDirectoryAccessRules = new HashSet<>();

    public String getUserAreaCode() { return userAreaCode; }
    public void setUserAreaCode(String userAreaCode) { this.userAreaCode = userAreaCode; }
    public String getName() { return name; }
    public void setName(String name) { this.name = name; }
    public Set<User> getUsers() { return users; }
    public void setUsers(Set<User> users) { this.users = users; }
    public Set<PageAccessRule> getPageAccessRules() { return pageAccessRules; }
    public void setPageAccessRules(Set<PageAccessRule> pageAccessRules) { this.pageAccessRules = pageAccessRules; }
    public Set<PageDirectoryAccessRule> getPageDirectoryAccessRules() { return pageDirectoryAccessRules; }
    public void setPageDirectoryAccessRules(Set<PageDirectoryAccessRule> pageDirectoryAccessRules) { this.pageDirectoryAccessRules = pageDirectoryAccessRules; }
}
```

FILE: GetActiveLocales.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetActiveLocales {
    public static final String JPQL = "select l from Locale l where l.isActive = true order by l.localeName";

    public static TypedQuery<Locale> getActiveLocales(EntityManager em) {
        return em.createQuery(JPQL, Locale.class);
    }
}
```

FILE: GetActiveLocales.jpql | JpqlQuery
```text
select l from Locale l where l.isActive = true order by l.localeName
```

FILE: FindActiveUserByUniqueUsername.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class FindActiveUserByUniqueUsername {
    public static final String JPQL = "select u from User u where u.userAreaCode = :userAreaCode and u.isSystemAccount = false and u.deletedDate is null and u.deactivatedDate is null and u.uniqueUsername = :uniqueUsername";

    public static TypedQuery<User> findActiveUserByUniqueUsername(EntityManager em, String userAreaCode, String uniqueUsername) {
        return em.createQuery(JPQL, User.class)
                .setParameter("userAreaCode", userAreaCode)
                .setParameter("uniqueUsername", uniqueUsername)
                .setMaxResults(1);
    }
}
```

FILE: FindActiveUserByUniqueUsername.jpql | JpqlQuery
```text
select u from User u where u.userAreaCode = :userAreaCode and u.isSystemAccount = false and u.deletedDate is null and u.deactivatedDate is null and u.uniqueUsername = :uniqueUsername
```

FILE: GetActivePageBlockTypesWithTemplates.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetActivePageBlockTypesWithTemplates {
    public static final String JPQL = "select t from PageBlockType t left join fetch t.pageBlockTemplates where t.isArchived = false order by t.name";

    public static TypedQuery<PageBlockType> getActivePageBlockTypesWithTemplates(EntityManager em) {
        return em.createQuery(JPQL, PageBlockType.class);
    }
}
```

FILE: GetActivePageBlockTypesWithTemplates.jpql | JpqlQuery
```text
select t from PageBlockType t left join fetch t.pageBlockTemplates where t.isArchived = false order by t.name
```

FILE: GetAllPageDirectoryRoutes.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllPageDirectoryRoutes {
    public static final String JPQL = "select d from PageDirectory d left join fetch d.accessRules left join fetch d.pageDirectoryLocales";

    public static TypedQuery<PageDirectory> getAllPageDirectoryRoutes(EntityManager em) {
        return em.createQuery(JPQL, PageDirectory.class);
    }
}
```

FILE: GetAllPageDirectoryRoutes.jpql | JpqlQuery
```text
select d from PageDirectory d left join fetch d.accessRules left join fetch d.pageDirectoryLocales
```

FILE: GetAllPageGroupMicroSummaries.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetAllPageGroupMicroSummaries {
    public static final String JPQL = "select g.groupName, g.pageGroupId, g.parentGroupId from PageGroup g order by g.groupName";

    public static Query getAllPageGroupMicroSummaries(EntityManager em) {
        return em.createQuery(JPQL);
    }
}
```

FILE: GetAllPageGroupMicroSummaries.jpql | JpqlQuery
```text
select g.groupName, g.pageGroupId, g.parentGroupId from PageGroup g order by g.groupName
```

FILE: GetAllPageGroupSummaries.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetAllPageGroupSummaries {
    public static final String JPQL = "select g, c, (select count(i) from PageGroupItem i where i.pageGroupId = g.pageGroupId) from PageGroup g join g.creator c order by g.groupName";

    public static Query getAllPageGroupSummaries(EntityManager em) {
        return em.createQuery(JPQL);
    }
}
```

FILE: GetAllPageGroupSummaries.jpql | JpqlQuery
```text
select g, c, (select count(i) from PageGroupItem i where i.pageGroupId = g.pageGroupId) from PageGroup g join g.creator c order by g.groupName
```

FILE: GetAllPageTemplateMicroSummaries.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllPageTemplateMicroSummaries {
    public static final String JPQL = "select t from PageTemplate t where t.isArchived = false order by t.fileName";

    public static TypedQuery<PageTemplate> getAllPageTemplateMicroSummaries(EntityManager em) {
        return em.createQuery(JPQL, PageTemplate.class);
    }
}
```

FILE: GetAllPageTemplateMicroSummaries.jpql | JpqlQuery
```text
select t from PageTemplate t where t.isArchived = false order by t.fileName
```

FILE: GetPageWithAccessRulesById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageWithAccessRulesById {
    public static final String JPQL = "select p from Page p left join fetch p.accessRules where p.pageId = :pageId";

    public static TypedQuery<Page> getPageWithAccessRulesById(EntityManager em, int pageId) {
        return em.createQuery(JPQL, Page.class)
                .setParameter("pageId", pageId);
    }
}
```

FILE: GetPageWithAccessRulesById.jpql | JpqlQuery
```text
select p from Page p left join fetch p.accessRules where p.pageId = :pageId
```

FILE: GetInheritedPageAccessRulesByPageDirectoryId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetInheritedPageAccessRulesByPageDirectoryId {
    public static final String JPQL = "select c from PageDirectoryClosure c join fetch c.ancestorPageDirectory a left join fetch a.accessRules left join fetch a.pageDirectoryPath where c.descendantPageDirectoryId = :pageDirectoryId and exists (select r.pageDirectoryAccessRuleId from PageDirectoryAccessRule r where r.pageDirectoryId = c.ancestorPageDirectoryId) order by c.distance desc";

    public static TypedQuery<PageDirectoryClosure> getInheritedPageAccessRulesByPageDirectoryId(EntityManager em, int pageDirectoryId) {
        return em.createQuery(JPQL, PageDirectoryClosure.class)
                .setParameter("pageDirectoryId", pageDirectoryId);
    }
}
```

FILE: GetInheritedPageAccessRulesByPageDirectoryId.jpql | JpqlQuery
```text
select c from PageDirectoryClosure c join fetch c.ancestorPageDirectory a left join fetch a.accessRules left join fetch a.pageDirectoryPath where c.descendantPageDirectoryId = :pageDirectoryId and exists (select r.pageDirectoryAccessRuleId from PageDirectoryAccessRule r where r.pageDirectoryId = c.ancestorPageDirectoryId) order by c.distance desc
```

FILE: GetPageVersionDetailsById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageVersionDetailsById {
    /** Assumed value of WorkFlowStatus.Draft (enum not in the input). */
    public static final int DRAFT_WORKFLOW_STATUS_ID = 1;
    /** Assumed value of WorkFlowStatus.Published (enum not in the input). */
    public static final int PUBLISHED_WORKFLOW_STATUS_ID = 2;

    public static final String JPQL = "select v from PageVersion v join fetch v.creator join fetch v.pageTemplate t join fetch v.page p join fetch p.creator left join fetch p.pageTags pt left join fetch pt.tag left join fetch v.openGraphImageAsset og left join fetch og.creator where t.isArchived = false and p.pageId = :pageId order by case when v.workFlowStatusId = :draftStatus then 1 else 0 end desc, case when v.workFlowStatusId = :publishedStatus then 1 else 0 end desc, v.createDate desc";

    public static TypedQuery<PageVersion> getPageVersionDetailsById(EntityManager em, int pageId) {
        return em.createQuery(JPQL, PageVersion.class)
                .setParameter("pageId", pageId)
                .setParameter("draftStatus", DRAFT_WORKFLOW_STATUS_ID)
                .setParameter("publishedStatus", PUBLISHED_WORKFLOW_STATUS_ID)
                .setMaxResults(1);
    }
}
```

FILE: GetPageVersionDetailsById.jpql | JpqlQuery
```text
select v from PageVersion v join fetch v.creator join fetch v.pageTemplate t join fetch v.page p join fetch p.creator left join fetch p.pageTags pt left join fetch pt.tag left join fetch v.openGraphImageAsset og left join fetch og.creator where t.isArchived = false and p.pageId = :pageId order by case when v.workFlowStatusId = :draftStatus then 1 else 0 end desc, case when v.workFlowStatusId = :publishedStatus then 1 else 0 end desc, v.createDate desc
```

FILE: GetPageDirectoryWithAccessRulesById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageDirectoryWithAccessRulesById {
    public static final String JPQL = "select d from PageDirectory d left join fetch d.accessRules where d.pageDirectoryId = :pageDirectoryId";

    public static TypedQuery<PageDirectory> getPageDirectoryWithAccessRulesById(EntityManager em, int pageDirectoryId) {
        return em.createQuery(JPQL, PageDirectory.class)
                .setParameter("pageDirectoryId", pageDirectoryId);
    }
}
```

FILE: GetPageDirectoryWithAccessRulesById.jpql | JpqlQuery
```text
select d from PageDirectory d left join fetch d.accessRules where d.pageDirectoryId = :pageDirectoryId
```

FILE: GetInheritedPageDirectoryAccessRulesByDirectoryId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetInheritedPageDirectoryAccessRulesByDirectoryId {
    public static final String JPQL = "select c from PageDirectoryClosure c join fetch c.ancestorPageDirectory a left join fetch a.accessRules left join fetch a.pageDirectoryPath where c.descendantPageDirectoryId = :pageDirectoryId and c.ancestorPageDirectoryId <> c.descendantPageDirectoryId and exists (select r.pageDirectoryAccessRuleId from PageDirectoryAccessRule r where r.pageDirectoryId = c.ancestorPageDirectoryId) order by c.distance desc";

    public static TypedQuery<PageDirectoryClosure> getInheritedPageDirectoryAccessRulesByDirectoryId(EntityManager em, int pageDirectoryId) {
        return em.createQuery(JPQL, PageDirectoryClosure.class)
                .setParameter("pageDirectoryId", pageDirectoryId);
    }
}
```

FILE: GetInheritedPageDirectoryAccessRulesByDirectoryId.jpql | JpqlQuery
```text
select c from PageDirectoryClosure c join fetch c.ancestorPageDirectory a left join fetch a.accessRules left join fetch a.pageDirectoryPath where c.descendantPageDirectoryId = :pageDirectoryId and c.ancestorPageDirectoryId <> c.descendantPageDirectoryId and exists (select r.pageDirectoryAccessRuleId from PageDirectoryAccessRule r where r.pageDirectoryId = c.ancestorPageDirectoryId) order by c.distance desc
```

FILE: GetPageDirectoryRootSummariesByIdRange.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;
import java.util.Collection;

public class GetPageDirectoryRootSummariesByIdRange {
    public static final String JPQL = "select d.pageDirectoryId, coalesce(d.name, d.urlPath) from PageDirectory d where d.pageDirectoryId in :pageDirectoryIds";

    public static Query getPageDirectoryRootSummariesByIdRange(EntityManager em, Collection<Integer> pageDirectoryIds) {
        return em.createQuery(JPQL)
                .setParameter("pageDirectoryIds", pageDirectoryIds);
    }
}
```

FILE: GetPageDirectoryRootSummariesByIdRange.jpql | JpqlQuery
```text
select d.pageDirectoryId, coalesce(d.name, d.urlPath) from PageDirectory d where d.pageDirectoryId in :pageDirectoryIds
```

FILE: GetPageDirectoryTreeNodes.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageDirectoryTreeNodes {
    public static final String JPQL = "select d, c, (select count(p) from Page p where p.pageDirectoryId = d.pageDirectoryId) from PageDirectory d join d.creator c";

    public static Query getPageDirectoryTreeNodes(EntityManager em) {
        return em.createQuery(JPQL);
    }
}
```

FILE: GetPageDirectoryTreeNodes.jpql | JpqlQuery
```text
select d, c, (select count(p) from Page p where p.pageDirectoryId = d.pageDirectoryId) from PageDirectory d join d.creator c
```

FILE: GetPageTemplateRegionsByPageVersionId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageTemplateRegionsByPageVersionId {
    public static final String JPQL = "select r.pageTemplateRegionId, r.name from PageVersion v join v.pageTemplate t join t.pageTemplateRegions r where v.pageVersionId = :pageVersionId and t.isArchived = false and r.isCustomEntityRegion = false order by r.updateDate";

    public static Query getPageTemplateRegionsByPageVersionId(EntityManager em, int pageVersionId) {
        return em.createQuery(JPQL)
                .setParameter("pageVersionId", pageVersionId);
    }
}
```

FILE: GetPageTemplateRegionsByPageVersionId.jpql | JpqlQuery
```text
select r.pageTemplateRegionId, r.name from PageVersion v join v.pageTemplate t join t.pageTemplateRegions r where v.pageVersionId = :pageVersionId and t.isArchived = false and r.isCustomEntityRegion = false order by r.updateDate
```

FILE: GetPageVersionBlocksByPageVersionId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageVersionBlocksByPageVersionId {
    public static final String JPQL = "select b from PageVersionBlock b where b.pageBlockType.isArchived = false and b.pageVersionId = :pageVersionId";

    public static TypedQuery<PageVersionBlock> getPageVersionBlocksByPageVersionId(EntityManager em, int pageVersionId) {
        return em.createQuery(JPQL, PageVersionBlock.class)
                .setParameter("pageVersionId", pageVersionId);
    }
}
```

FILE: GetPageVersionBlocksByPageVersionId.jpql | JpqlQuery
```text
select b from PageVersionBlock b where b.pageBlockType.isArchived = false and b.pageVersionId = :pageVersionId
```

FILE: GetPageVersionForSpecificRender.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageVersionForSpecificRender {
    public static final String JPQL = "select v from PageVersion v join fetch v.page left join fetch v.openGraphImageAsset join fetch v.pageTemplate t left join fetch t.pageTemplateRegions where t.isArchived = false and v.pageId = :pageId and v.pageVersionId = :pageVersionId";

    public static TypedQuery<PageVersion> getPageVersionForSpecificRender(EntityManager em, int pageId, int pageVersionId) {
        return em.createQuery(JPQL, PageVersion.class)
                .setParameter("pageId", pageId)
                .setParameter("pageVersionId", pageVersionId);
    }
}
```

FILE: GetPageVersionForSpecificRender.jpql | JpqlQuery
```text
select v from PageVersion v join fetch v.page left join fetch v.openGraphImageAsset join fetch v.pageTemplate t left join fetch t.pageTemplateRegions where t.isArchived = false and v.pageId = :pageId and v.pageVersionId = :pageVersionId
```

FILE: GetPagePublishStatusQueryForRender.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPagePublishStatusQueryForRender {
    public static final String JPQL = "select q from PagePublishStatusQuery q join fetch q.pageVersion v join fetch v.page left join fetch v.openGraphImageAsset join fetch v.pageTemplate t left join fetch t.pageTemplateRegions where q.pageId = :pageId and q.publishStatusQueryId = :publishStatus and t.isArchived = false";

    public static TypedQuery<PagePublishStatusQuery> getPagePublishStatusQueryForRender(EntityManager em, int pageId, short publishStatus) {
        return em.createQuery(JPQL, PagePublishStatusQuery.class)
                .setParameter("pageId", pageId)
                .setParameter("publishStatus", publishStatus);
    }
}
```

FILE: GetPagePublishStatusQueryForRender.jpql | JpqlQuery
```text
select q from PagePublishStatusQuery q join fetch q.pageVersion v join fetch v.page left join fetch v.openGraphImageAsset join fetch v.pageTemplate t left join fetch t.pageTemplateRegions where q.pageId = :pageId and q.publishStatusQueryId = :publishStatus and t.isArchived = false
```

FILE: GetPagePublishStatusQueriesForRenderRange.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
import java.util.Collection;

public class GetPagePublishStatusQueriesForRenderRange {
    public static final String JPQL = "select q from PagePublishStatusQuery q join fetch q.pageVersion v join fetch v.page left join fetch v.openGraphImageAsset join fetch v.pageTemplate t left join fetch t.pageTemplateRegions where q.publishStatusQueryId = :publishStatus and t.isArchived = false and q.pageId in :pageIds";

    public static TypedQuery<PagePublishStatusQuery> getPagePublishStatusQueriesForRenderRange(EntityManager em, short publishStatus, Collection<Integer> pageIds) {
        return em.createQuery(JPQL, PagePublishStatusQuery.class)
                .setParameter("publishStatus", publishStatus)
                .setParameter("pageIds", pageIds);
    }
}
```

FILE: GetPagePublishStatusQueriesForRenderRange.jpql | JpqlQuery
```text
select q from PagePublishStatusQuery q join fetch q.pageVersion v join fetch v.page left join fetch v.openGraphImageAsset join fetch v.pageTemplate t left join fetch t.pageTemplateRegions where q.publishStatusQueryId = :publishStatus and t.isArchived = false and q.pageId in :pageIds
```

FILE: GetPageVersionBlocksByVersionIds.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
import java.util.Collection;

public class GetPageVersionBlocksByVersionIds {
    public static final String JPQL = "select b from PageVersionBlock b where b.pageBlockType.isArchived = false and b.pageVersionId in :pageVersionIds";

    public static TypedQuery<PageVersionBlock> getPageVersionBlocksByVersionIds(EntityManager em, Collection<Integer> pageVersionIds) {
        return em.createQuery(JPQL, PageVersionBlock.class)
                .setParameter("pageVersionIds", pageVersionIds);
    }
}
```

FILE: GetPageVersionBlocksByVersionIds.jpql | JpqlQuery
```text
select b from PageVersionBlock b where b.pageBlockType.isArchived = false and b.pageVersionId in :pageVersionIds
```

FILE: GetPageVersionForSummary.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageVersionForSummary {
    public static final String JPQL = "select v from PageVersion v left join fetch v.openGraphImageAsset where v.pageTemplate.isArchived = false and v.pageId = :pageId and v.pageVersionId = :pageVersionId";

    public static TypedQuery<PageVersion> getPageVersionForSummary(EntityManager em, int pageId, int pageVersionId) {
        return em.createQuery(JPQL, PageVersion.class)
                .setParameter("pageId", pageId)
                .setParameter("pageVersionId", pageVersionId);
    }
}
```

FILE: GetPageVersionForSummary.jpql | JpqlQuery
```text
select v from PageVersion v left join fetch v.openGraphImageAsset where v.pageTemplate.isArchived = false and v.pageId = :pageId and v.pageVersionId = :pageVersionId
```

FILE: GetPageVersionByPublishStatus.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageVersionByPublishStatus {
    public static final String JPQL = "select v from PagePublishStatusQuery q join q.pageVersion v left join fetch v.openGraphImageAsset where q.pageId = :pageId and q.publishStatusQueryId = :publishStatus and v.pageTemplate.isArchived = false";

    public static TypedQuery<PageVersion> getPageVersionByPublishStatus(EntityManager em, int pageId, short publishStatus) {
        return em.createQuery(JPQL, PageVersion.class)
                .setParameter("pageId", pageId)
                .setParameter("publishStatus", publishStatus);
    }
}
```

FILE: GetPageVersionByPublishStatus.jpql | JpqlQuery
```text
select v from PagePublishStatusQuery q join q.pageVersion v left join fetch v.openGraphImageAsset where q.pageId = :pageId and q.publishStatusQueryId = :publishStatus and v.pageTemplate.isArchived = false
```

FILE: GetAllPagesWithAccessRules.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllPagesWithAccessRules {
    public static final String JPQL = "select p from Page p left join fetch p.accessRules";

    public static TypedQuery<Page> getAllPagesWithAccessRules(EntityManager em) {
        return em.createQuery(JPQL, Page.class);
    }
}
```

FILE: GetAllPagesWithAccessRules.jpql | JpqlQuery
```text
select p from Page p left join fetch p.accessRules
```

FILE: GetAllPageVersionRouteData.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetAllPageVersionRouteData {
    public static final String JPQL = "select v.pageId, v.pageVersionId, v.title, v.workFlowStatusId, v.createDate, v.excludeFromSitemap, v.pageTemplateId from PageVersion v where v.pageTemplate.isArchived = false";

    public static Query getAllPageVersionRouteData(EntityManager em) {
        return em.createQuery(JPQL);
    }
}
```

FILE: GetAllPageVersionRouteData.jpql | JpqlQuery
```text
select v.pageId, v.pageVersionId, v.title, v.workFlowStatusId, v.createDate, v.excludeFromSitemap, v.pageTemplateId from PageVersion v where v.pageTemplate.isArchived = false
```

FILE: GetAllPageTemplateRouteData.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetAllPageTemplateRouteData {
    public static final String JPQL = "select t.pageTemplateId, case when exists (select r.pageTemplateRegionId from PageTemplateRegion r where r.pageTemplateId = t.pageTemplateId and r.isCustomEntityRegion = false) then true else false end, case when exists (select r.pageTemplateRegionId from PageTemplateRegion r where r.pageTemplateId = t.pageTemplateId and r.isCustomEntityRegion = true) then true else false end from PageTemplate t where t.isArchived = false";

    public static Query getAllPageTemplateRouteData(EntityManager em) {
        return em.createQuery(JPQL);
    }
}
```

FILE: GetAllPageTemplateRouteData.jpql | JpqlQuery
```text
select t.pageTemplateId, case when exists (select r.pageTemplateRegionId from PageTemplateRegion r where r.pageTemplateId = t.pageTemplateId and r.isCustomEntityRegion = false) then true else false end, case when exists (select r.pageTemplateRegionId from PageTemplateRegion r where r.pageTemplateId = t.pageTemplateId and r.isCustomEntityRegion = true) then true else false end from PageTemplate t where t.isArchived = false
```

FILE: GetAllPageAccessRulesOrdered.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllPageAccessRulesOrdered {
    public static final String JPQL = "select r from PageAccessRule r order by r.userAreaCode, r.roleId";

    public static TypedQuery<PageAccessRule> getAllPageAccessRulesOrdered(EntityManager em) {
        return em.createQuery(JPQL, PageAccessRule.class);
    }
}
```

FILE: GetAllPageAccessRulesOrdered.jpql | JpqlQuery
```text
select r from PageAccessRule r order by r.userAreaCode, r.roleId
```

FILE: GetLatestPageSummariesByIdRange.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
import java.util.Collection;

public class GetLatestPageSummariesByIdRange {
    /** Assumed value of PublishStatusQuery.Latest (enum not in the input). */
    public static final short LATEST_PUBLISH_STATUS_QUERY_ID = 1;

    public static final String JPQL = "select p from PagePublishStatusQuery q join q.page p join fetch p.creator join q.pageVersion v join v.pageTemplate t where q.publishStatusQueryId = :latestPublishStatusQueryId and t.isArchived = false and q.pageId in :pageIds";

    public static TypedQuery<Page> getLatestPageSummariesByIdRange(EntityManager em, Collection<Integer> pageIds) {
        return em.createQuery(JPQL, Page.class)
                .setParameter("latestPublishStatusQueryId", LATEST_PUBLISH_STATUS_QUERY_ID)
                .setParameter("pageIds", pageIds);
    }
}
```

FILE: GetLatestPageSummariesByIdRange.jpql | JpqlQuery
```text
select p from PagePublishStatusQuery q join q.page p join fetch p.creator join q.pageVersion v join v.pageTemplate t where q.publishStatusQueryId = :latestPublishStatusQueryId and t.isArchived = false and q.pageId in :pageIds
```

FILE: GetPageTemplateWithRegionsById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageTemplateWithRegionsById {
    public static final String JPQL = "select t from PageTemplate t left join fetch t.pageTemplateRegions where t.pageTemplateId = :pageTemplateId";

    public static TypedQuery<PageTemplate> getPageTemplateWithRegionsById(EntityManager em, int pageTemplateId) {
        return em.createQuery(JPQL, PageTemplate.class)
                .setParameter("pageTemplateId", pageTemplateId);
    }
}
```

FILE: GetPageTemplateWithRegionsById.jpql | JpqlQuery
```text
select t from PageTemplate t left join fetch t.pageTemplateRegions where t.pageTemplateId = :pageTemplateId
```

FILE: GetPageVersionBlockEntitySummariesByIdRange.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;
import java.util.Collection;

public class GetPageVersionBlockEntitySummariesByIdRange {
    public static final String JPQL = "select b.pageVersionBlockId, v.pageId, v.title, case when not exists (select q.pageId from PagePublishStatusQuery q where q.pageVersionId = v.pageVersionId) then true else false end from PageVersionBlock b join b.pageVersion v where b.pageBlockType.isArchived = false and b.pageVersionBlockId in :pageVersionBlockIds";

    public static Query getPageVersionBlockEntitySummariesByIdRange(EntityManager em, Collection<Integer> pageVersionBlockIds) {
        return em.createQuery(JPQL)
                .setParameter("pageVersionBlockIds", pageVersionBlockIds);
    }
}
```

FILE: GetPageVersionBlockEntitySummariesByIdRange.jpql | JpqlQuery
```text
select b.pageVersionBlockId, v.pageId, v.title, case when not exists (select q.pageId from PagePublishStatusQuery q where q.pageVersionId = v.pageVersionId) then true else false end from PageVersionBlock b join b.pageVersion v where b.pageBlockType.isArchived = false and b.pageVersionBlockId in :pageVersionBlockIds
```

FILE: GetActivePageVersionBlockById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetActivePageVersionBlockById {
    public static final String JPQL = "select b from PageVersionBlock b join fetch b.pageBlockType t where t.isArchived = false and b.pageVersionBlockId = :pageVersionBlockId";

    public static TypedQuery<PageVersionBlock> getActivePageVersionBlockById(EntityManager em, int pageVersionBlockId) {
        return em.createQuery(JPQL, PageVersionBlock.class)
                .setParameter("pageVersionBlockId", pageVersionBlockId);
    }
}
```

FILE: GetActivePageVersionBlockById.jpql | JpqlQuery
```text
select b from PageVersionBlock b join fetch b.pageBlockType t where t.isArchived = false and b.pageVersionBlockId = :pageVersionBlockId
```

FILE: GetOrderedPageVersionBlockIdsInRegion.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetOrderedPageVersionBlockIdsInRegion {
    public static final String JPQL = "select b.pageVersionBlockId from PageVersionBlock b where b.pageBlockType.isArchived = false and b.pageVersionId = :pageVersionId and b.pageTemplateRegionId = :pageTemplateRegionId order by b.ordering";

    public static TypedQuery<Integer> getOrderedPageVersionBlockIdsInRegion(EntityManager em, int pageVersionId, int pageTemplateRegionId) {
        return em.createQuery(JPQL, Integer.class)
                .setParameter("pageVersionId", pageVersionId)
                .setParameter("pageTemplateRegionId", pageTemplateRegionId);
    }
}
```

FILE: GetOrderedPageVersionBlockIdsInRegion.jpql | JpqlQuery
```text
select b.pageVersionBlockId from PageVersionBlock b where b.pageBlockType.isArchived = false and b.pageVersionId = :pageVersionId and b.pageTemplateRegionId = :pageTemplateRegionId order by b.ordering
```

FILE: GetPageVersionEntitySummariesByIdRange.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;
import java.util.Collection;

public class GetPageVersionEntitySummariesByIdRange {
    public static final String JPQL = "select v.pageVersionId, v.pageId, v.title, case when not exists (select q.pageId from PagePublishStatusQuery q where q.pageVersionId = v.pageVersionId) then true else false end from PageVersion v where v.pageVersionId in :pageVersionIds";

    public static Query getPageVersionEntitySummariesByIdRange(EntityManager em, Collection<Integer> pageVersionIds) {
        return em.createQuery(JPQL)
                .setParameter("pageVersionIds", pageVersionIds);
    }
}
```

FILE: GetPageVersionEntitySummariesByIdRange.jpql | JpqlQuery
```text
select v.pageVersionId, v.pageId, v.title, case when not exists (select q.pageId from PagePublishStatusQuery q where q.pageVersionId = v.pageVersionId) then true else false end from PageVersion v where v.pageVersionId in :pageVersionIds
```

FILE: GetPageVersionSummariesByPageId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageVersionSummariesByPageId {
    /** Assumed value of WorkFlowStatus.Draft (enum not in the input). */
    public static final int DRAFT_WORKFLOW_STATUS_ID = 1;

    public static final String JPQL = "select v from PageVersion v join fetch v.creator join fetch v.pageTemplate t left join fetch v.openGraphImageAsset where t.isArchived = false and v.pageId = :pageId order by case when v.workFlowStatusId = :draftStatus then 1 else 0 end desc, v.createDate desc";

    public static TypedQuery<PageVersion> getPageVersionSummariesByPageId(EntityManager em, int pageId, int firstResult, int maxResults) {
        return em.createQuery(JPQL, PageVersion.class)
                .setParameter("pageId", pageId)
                .setParameter("draftStatus", DRAFT_WORKFLOW_STATUS_ID)
                .setFirstResult(firstResult)
                .setMaxResults(maxResults);
    }
}
```

FILE: GetPageVersionSummariesByPageId.jpql | JpqlQuery
```text
select v from PageVersion v join fetch v.creator join fetch v.pageTemplate t left join fetch v.openGraphImageAsset where t.isArchived = false and v.pageId = :pageId order by case when v.workFlowStatusId = :draftStatus then 1 else 0 end desc, v.createDate desc
```

FILE: GetRoleIdsByRoleCode.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetRoleIdsByRoleCode {
    public static final String JPQL = "select r.roleCode, r.roleId from Role r where r.roleCode is not null";

    public static Query getRoleIdsByRoleCode(EntityManager em) {
        return em.createQuery(JPQL);
    }
}
```

FILE: GetRoleIdsByRoleCode.jpql | JpqlQuery
```text
select r.roleCode, r.roleId from Role r where r.roleCode is not null
```

FILE: GetSignInableUserFieldsById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetSignInableUserFieldsById {
    public static final String JPQL = "select u.email, u.firstName, u.lastName from User u where u.isSystemAccount = false and u.deletedDate is null and u.deactivatedDate is null and u.userId = :userId";

    public static Query getSignInableUserFieldsById(EntityManager em, int userId) {
        return em.createQuery(JPQL)
                .setParameter("userId", userId);
    }
}
```

FILE: GetSignInableUserFieldsById.jpql | JpqlQuery
```text
select u.email, u.firstName, u.lastName from User u where u.isSystemAccount = false and u.deletedDate is null and u.deactivatedDate is null and u.userId = :userId
```

FILE: GetDraftPageVersionCommandData.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetDraftPageVersionCommandData {
    /** Assumed value of WorkFlowStatus.Draft (enum not in the input). */
    public static final int DRAFT_WORKFLOW_STATUS_ID = 1;

    public static final String JPQL = "select v.metaDescription, v.openGraphDescription, v.openGraphImageId, v.openGraphTitle, v.pageId, v.excludeFromSitemap, v.title from PageVersion v where v.pageTemplate.isArchived = false and v.pageId = :pageId and v.workFlowStatusId = :draftStatus";

    public static Query getDraftPageVersionCommandData(EntityManager em, int pageId) {
        return em.createQuery(JPQL)
                .setParameter("pageId", pageId)
                .setParameter("draftStatus", DRAFT_WORKFLOW_STATUS_ID);
    }
}
```

FILE: GetDraftPageVersionCommandData.jpql | JpqlQuery
```text
select v.metaDescription, v.openGraphDescription, v.openGraphImageId, v.openGraphTitle, v.pageId, v.excludeFromSitemap, v.title from PageVersion v where v.pageTemplate.isArchived = false and v.pageId = :pageId and v.workFlowStatusId = :draftStatus
```

FILE: GetPageVersionBlockById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageVersionBlockById {
    public static final String JPQL = "select b from PageVersionBlock b join fetch b.pageBlockType where b.pageVersionBlockId = :pageVersionBlockId";

    public static TypedQuery<PageVersionBlock> getPageVersionBlockById(EntityManager em, int pageVersionBlockId) {
        return em.createQuery(JPQL, PageVersionBlock.class)
                .setParameter("pageVersionBlockId", pageVersionBlockId);
    }
}
```

FILE: GetPageVersionBlockById.jpql | JpqlQuery
```text
select b from PageVersionBlock b join fetch b.pageBlockType where b.pageVersionBlockId = :pageVersionBlockId
```

FILE: GetNonDeletedUserById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetNonDeletedUserById {
    public static final String JPQL = "select u from User u where u.deletedDate is null and u.isSystemAccount = false and u.userId = :userId";

    public static TypedQuery<User> getNonDeletedUserById(EntityManager em, int userId) {
        return em.createQuery(JPQL, User.class)
                .setParameter("userId", userId);
    }
}
```

FILE: GetNonDeletedUserById.jpql | JpqlQuery
```text
select u from User u where u.deletedDate is null and u.isSystemAccount = false and u.userId = :userId
```

FILE: GetPageWithTagsById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageWithTagsById {
    public static final String JPQL = "select p from Page p left join fetch p.pageTags pt left join fetch pt.tag t where p.pageId = :pageId";

    public static TypedQuery<Page> getPageWithTagsById(EntityManager em, int pageId) {
        return em.createQuery(JPQL, Page.class)
                .setParameter("pageId", pageId);
    }
}
```

FILE: GetPageWithTagsById.jpql | JpqlQuery
```text
select p from Page p left join fetch p.pageTags pt left join fetch pt.tag t where p.pageId = :pageId
```

FILE: GetPageDirectoryById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageDirectoryById {
    public static final String JPQL = "select d from PageDirectory d where d.pageDirectoryId = :pageDirectoryId";

    public static TypedQuery<PageDirectory> getPageDirectoryById(EntityManager em, int pageDirectoryId) {
        return em.createQuery(JPQL, PageDirectory.class)
                .setParameter("pageDirectoryId", pageDirectoryId);
    }
}
```

FILE: GetPageDirectoryById.jpql | JpqlQuery
```text
select d from PageDirectory d where d.pageDirectoryId = :pageDirectoryId
```

FILE: GetUserWithCreatorAndRoleById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserWithCreatorAndRoleById {
    public static final String JPQL = "select u from User u left join fetch u.creator left join fetch u.role where u.userId = :userId";

    public static TypedQuery<User> getUserWithCreatorAndRoleById(EntityManager em, int userId) {
        return em.createQuery(JPQL, User.class)
                .setParameter("userId", userId);
    }
}
```

FILE: GetUserWithCreatorAndRoleById.jpql | JpqlQuery
```text
select u from User u left join fetch u.creator left join fetch u.role where u.userId = :userId
```

FILE: GetUserByEmail.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserByEmail {
    public static final String JPQL = "select u from User u where u.userAreaCode = :userAreaCode and u.email = :email";

    public static TypedQuery<User> getUserByEmail(EntityManager em, String userAreaCode, String email) {
        return em.createQuery(JPQL, User.class)
                .setParameter("userAreaCode", userAreaCode)
                .setParameter("email", email);
    }
}
```

FILE: GetUserByEmail.jpql | JpqlQuery
```text
select u from User u where u.userAreaCode = :userAreaCode and u.email = :email
```

FILE: GetUserById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserById {
    public static final String JPQL = "select u from User u where u.userId = :userId";

    public static TypedQuery<User> getUserById(EntityManager em, int userId) {
        return em.createQuery(JPQL, User.class)
                .setParameter("userId", userId);
    }
}
```

FILE: GetUserById.jpql | JpqlQuery
```text
select u from User u where u.userId = :userId
```

FILE: GetUserByUniqueUsername.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserByUniqueUsername {
    public static final String JPQL = "select u from User u where u.userAreaCode = :userAreaCode and u.uniqueUsername = :