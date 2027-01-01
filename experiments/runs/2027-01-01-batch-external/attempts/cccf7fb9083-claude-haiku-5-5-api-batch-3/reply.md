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
    public int getEmailDomainId() { return emailDomainId; }
    public void setEmailDomainId(int emailDomainId) { this.emailDomainId = emailDomainId; }

    @Column(name = "Name", nullable = false)
    private String name;
    public String getName() { return name; }
    public void setName(String name) { this.name = name; }

    @Column(name = "NameHash", nullable = false)
    private byte[] nameHash;
    public byte[] getNameHash() { return nameHash; }
    public void setNameHash(byte[] nameHash) { this.nameHash = nameHash; }

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime createDate;
    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }

    @OneToMany(mappedBy = "emailDomain", fetch = FetchType.LAZY)
    private List<User> users = new ArrayList<>();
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
    public int getImageAssetId() { return imageAssetId; }
    public void setImageAssetId(int imageAssetId) { this.imageAssetId = imageAssetId; }

    @Column(name = "FileName", nullable = false)
    private String fileName;
    public String getFileName() { return fileName; }
    public void setFileName(String fileName) { this.fileName = fileName; }

    @Column(name = "FileNameOnDisk", nullable = false)
    private String fileNameOnDisk;
    public String getFileNameOnDisk() { return fileNameOnDisk; }
    public void setFileNameOnDisk(String fileNameOnDisk) { this.fileNameOnDisk = fileNameOnDisk; }

    @Column(name = "FileExtension", nullable = false)
    private String fileExtension;
    public String getFileExtension() { return fileExtension; }
    public void setFileExtension(String fileExtension) { this.fileExtension = fileExtension; }

    @Column(name = "VerificationToken", nullable = false)
    private String verificationToken;
    public String getVerificationToken() { return verificationToken; }
    public void setVerificationToken(String verificationToken) { this.verificationToken = verificationToken; }

    @Column(name = "WidthInPixels", nullable = false)
    private int widthInPixels;
    public int getWidthInPixels() { return widthInPixels; }
    public void setWidthInPixels(int widthInPixels) { this.widthInPixels = widthInPixels; }

    @Column(name = "HeightInPixels", nullable = false)
    private int heightInPixels;
    public int getHeightInPixels() { return heightInPixels; }
    public void setHeightInPixels(int heightInPixels) { this.heightInPixels = heightInPixels; }

    @Column(name = "ImageCropAnchorLocationId")
    private Integer defaultAnchorLocation;
    public Integer getDefaultAnchorLocation() { return defaultAnchorLocation; }
    public void setDefaultAnchorLocation(Integer defaultAnchorLocation) { this.defaultAnchorLocation = defaultAnchorLocation; }

    @Column(name = "Title", nullable = false)
    private String title;
    public String getTitle() { return title; }
    public void setTitle(String title) { this.title = title; }

    @Column(name = "FileSizeInBytes", nullable = false)
    private long fileSizeInBytes;
    public long getFileSizeInBytes() { return fileSizeInBytes; }
    public void setFileSizeInBytes(long fileSizeInBytes) { this.fileSizeInBytes = fileSizeInBytes; }

    @Column(name = "FileUpdateDate", nullable = false)
    private LocalDateTime fileUpdateDate;
    public LocalDateTime getFileUpdateDate() { return fileUpdateDate; }
    public void setFileUpdateDate(LocalDateTime fileUpdateDate) { this.fileUpdateDate = fileUpdateDate; }

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime createDate;
    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }

    @Column(name = "CreatorId", nullable = false)
    private int creatorId;
    public int getCreatorId() { return creatorId; }
    public void setCreatorId(int creatorId) { this.creatorId = creatorId; }

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User creator;
    public User getCreator() { return creator; }
    public void setCreator(User creator) { this.creator = creator; }

    @Column(name = "UpdateDate", nullable = false)
    private LocalDateTime updateDate;
    public LocalDateTime getUpdateDate() { return updateDate; }
    public void setUpdateDate(LocalDateTime updateDate) { this.updateDate = updateDate; }

    @Column(name = "UpdaterId", nullable = false)
    private int updaterId;
    public int getUpdaterId() { return updaterId; }
    public void setUpdaterId(int updaterId) { this.updaterId = updaterId; }

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "UpdaterId", insertable = false, updatable = false)
    private User updater;
    public User getUpdater() { return updater; }
    public void setUpdater(User updater) { this.updater = updater; }

    @OneToMany(mappedBy = "imageAsset", fetch = FetchType.LAZY)
    private List<ImageAssetGroupItem> imageAssetGroupItems = new ArrayList<>();
    public List<ImageAssetGroupItem> getImageAssetGroupItems() { return imageAssetGroupItems; }
    public void setImageAssetGroupItems(List<ImageAssetGroupItem> imageAssetGroupItems) { this.imageAssetGroupItems = imageAssetGroupItems; }

    @OneToMany(mappedBy = "imageAsset", fetch = FetchType.LAZY)
    private List<ImageAssetTag> imageAssetTags = new ArrayList<>();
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
    public int getImageAssetGroupId() { return imageAssetGroupId; }
    public void setImageAssetGroupId(int imageAssetGroupId) { this.imageAssetGroupId = imageAssetGroupId; }

    @Column(name = "GroupName", nullable = false)
    private String groupName;
    public String getGroupName() { return groupName; }
    public void setGroupName(String groupName) { this.groupName = groupName; }

    @Column(name = "ParentImageAssetGroupId")
    private Integer parentImageAssetGroupId;
    public Integer getParentImageAssetGroupId() { return parentImageAssetGroupId; }
    public void setParentImageAssetGroupId(Integer parentImageAssetGroupId) { this.parentImageAssetGroupId = parentImageAssetGroupId; }

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "ParentImageAssetGroupId", insertable = false, updatable = false)
    private ImageAssetGroup parentImageAssetGroup;
    public ImageAssetGroup getParentImageAssetGroup() { return parentImageAssetGroup; }
    public void setParentImageAssetGroup(ImageAssetGroup parentImageAssetGroup) { this.parentImageAssetGroup = parentImageAssetGroup; }

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime createDate;
    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }

    @Column(name = "CreatorId", nullable = false)
    private int creatorId;
    public int getCreatorId() { return creatorId; }
    public void setCreatorId(int creatorId) { this.creatorId = creatorId; }

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User creator;
    public User getCreator() { return creator; }
    public void setCreator(User creator) { this.creator = creator; }

    @OneToMany(mappedBy = "imageAssetGroup", fetch = FetchType.LAZY)
    private List<ImageAssetGroupItem> imageAssetGroupItems = new ArrayList<>();
    public List<ImageAssetGroupItem> getImageAssetGroupItems() { return imageAssetGroupItems; }
    public void setImageAssetGroupItems(List<ImageAssetGroupItem> imageAssetGroupItems) { this.imageAssetGroupItems = imageAssetGroupItems; }

    @OneToMany(mappedBy = "parentImageAssetGroup", fetch = FetchType.LAZY)
    private List<ImageAssetGroup> childImageAssetGroups = new ArrayList<>();
    public List<ImageAssetGroup> getChildImageAssetGroups() { return childImageAssetGroups; }
    public void setChildImageAssetGroups(List<ImageAssetGroup> childImageAssetGroups) { this.childImageAssetGroups = childImageAssetGroups; }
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
@IdClass(ImageAssetGroupItem.Key.class)
public class ImageAssetGroupItem {

    @Id
    @Column(name = "ImageAssetId", nullable = false)
    private int imageAssetId;
    public int getImageAssetId() { return imageAssetId; }
    public void setImageAssetId(int imageAssetId) { this.imageAssetId = imageAssetId; }

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "ImageAssetId", insertable = false, updatable = false)
    private ImageAsset imageAsset;
    public ImageAsset getImageAsset() { return imageAsset; }
    public void setImageAsset(ImageAsset imageAsset) { this.imageAsset = imageAsset; }

    @Id
    @Column(name = "ImageAssetGroupId", nullable = false)
    private int imageAssetGroupId;
    public int getImageAssetGroupId() { return imageAssetGroupId; }
    public void setImageAssetGroupId(int imageAssetGroupId) { this.imageAssetGroupId = imageAssetGroupId; }

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "ImageAssetGroupId", insertable = false, updatable = false)
    private ImageAssetGroup imageAssetGroup;
    public ImageAssetGroup getImageAssetGroup() { return imageAssetGroup; }
    public void setImageAssetGroup(ImageAssetGroup imageAssetGroup) { this.imageAssetGroup = imageAssetGroup; }

    @Column(name = "Ordering", nullable = false)
    private int ordering;
    public int getOrdering() { return ordering; }
    public void setOrdering(int ordering) { this.ordering = ordering; }

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime createDate;
    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }

    @Column(name = "CreatorId", nullable = false)
    private int creatorId;
    public int getCreatorId() { return creatorId; }
    public void setCreatorId(int creatorId) { this.creatorId = creatorId; }

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User creator;
    public User getCreator() { return creator; }
    public void setCreator(User creator) { this.creator = creator; }

    public static class Key implements Serializable {
        private int imageAssetId;
        private int imageAssetGroupId;
        public Key() { }
        public Key(int imageAssetId, int imageAssetGroupId) { this.imageAssetId = imageAssetId; this.imageAssetGroupId = imageAssetGroupId; }
        @Override public boolean equals(Object o) { return o instanceof Key k && imageAssetId == k.imageAssetId && imageAssetGroupId == k.imageAssetGroupId; }
        @Override public int hashCode() { return Objects.hash(imageAssetId, imageAssetGroupId); }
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
@IdClass(ImageAssetTag.Key.class)
public class ImageAssetTag {

    @Id
    @Column(name = "ImageAssetId", nullable = false)
    private int imageAssetId;
    public int getImageAssetId() { return imageAssetId; }
    public void setImageAssetId(int imageAssetId) { this.imageAssetId = imageAssetId; }

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "ImageAssetId", insertable = false, updatable = false)
    private ImageAsset imageAsset;
    public ImageAsset getImageAsset() { return imageAsset; }
    public void setImageAsset(ImageAsset imageAsset) { this.imageAsset = imageAsset; }

    @Id
    @Column(name = "TagId", nullable = false)
    private int tagId;
    public int getTagId() { return tagId; }
    public void setTagId(int tagId) { this.tagId = tagId; }

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "TagId", insertable = false, updatable = false)
    private Tag tag;
    public Tag getTag() { return tag; }
    public void setTag(Tag tag) { this.tag = tag; }

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime createDate;
    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }

    @Column(name = "CreatorId", nullable = false)
    private int creatorId;
    public int getCreatorId() { return creatorId; }
    public void setCreatorId(int creatorId) { this.creatorId = creatorId; }

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User creator;
    public User getCreator() { return creator; }
    public void setCreator(User creator) { this.creator = creator; }

    public static class Key implements Serializable {
        private int imageAssetId;
        private int tagId;
        public Key() { }
        public Key(int imageAssetId, int tagId) { this.imageAssetId = imageAssetId; this.tagId = tagId; }
        @Override public boolean equals(Object o) { return o instanceof Key k && imageAssetId == k.imageAssetId && tagId == k.tagId; }
        @Override public int hashCode() { return Objects.hash(imageAssetId, tagId); }
    }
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
    public int getLocaleId() { return localeId; }
    public void setLocaleId(int localeId) { this.localeId = localeId; }

    @Column(name = "ParentLocaleId")
    private Integer parentLocaleId;
    public Integer getParentLocaleId() { return parentLocaleId; }
    public void setParentLocaleId(Integer parentLocaleId) { this.parentLocaleId = parentLocaleId; }

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "ParentLocaleId", insertable = false, updatable = false)
    private Locale parentLocale;
    public Locale getParentLocale() { return parentLocale; }
    public void setParentLocale(Locale parentLocale) { this.parentLocale = parentLocale; }

    @Column(name = "IETFLanguageTag", nullable = false)
    private String ietfLanguageTag;
    public String getIetfLanguageTag() { return ietfLanguageTag; }
    public void setIetfLanguageTag(String ietfLanguageTag) { this.ietfLanguageTag = ietfLanguageTag; }

    @Column(name = "LocaleName", nullable = false)
    private String localeName;
    public String getLocaleName() { return localeName; }
    public void setLocaleName(String localeName) { this.localeName = localeName; }

    @Column(name = "IsActive", nullable = false)
    private boolean active;
    public boolean isActive() { return active; }
    public void setActive(boolean active) { this.active = active; }

    @OneToMany(mappedBy = "parentLocale", fetch = FetchType.LAZY)
    private List<Locale> childLocales = new ArrayList<>();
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
    public int getPageId() { return pageId; }
    public void setPageId(int pageId) { this.pageId = pageId; }

    @Column(name = "PageDirectoryId", nullable = false)
    private int pageDirectoryId;
    public int getPageDirectoryId() { return pageDirectoryId; }
    public void setPageDirectoryId(int pageDirectoryId) { this.pageDirectoryId = pageDirectoryId; }

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "PageDirectoryId", insertable = false, updatable = false)
    private PageDirectory pageDirectory;
    public PageDirectory getPageDirectory() { return pageDirectory; }
    public void setPageDirectory(PageDirectory pageDirectory) { this.pageDirectory = pageDirectory; }

    @Column(name = "LocaleId")
    private Integer localeId;
    public Integer getLocaleId() { return localeId; }
    public void setLocaleId(Integer localeId) { this.localeId = localeId; }

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "LocaleId", insertable = false, updatable = false)
    private Locale locale;
    public Locale getLocale() { return locale; }
    public void setLocale(Locale locale) { this.locale = locale; }

    @Column(name = "UrlPath", nullable = false)
    private String urlPath;
    public String getUrlPath() { return urlPath; }
    public void setUrlPath(String urlPath) { this.urlPath = urlPath; }

    @Column(name = "PageTypeId", nullable = false)
    private int pageTypeId;
    public int getPageTypeId() { return pageTypeId; }
    public void setPageTypeId(int pageTypeId) { this.pageTypeId = pageTypeId; }

    @Column(name = "CustomEntityDefinitionCode")
    private String customEntityDefinitionCode;
    public String getCustomEntityDefinitionCode() { return customEntityDefinitionCode; }
    public void setCustomEntityDefinitionCode(String customEntityDefinitionCode) { this.customEntityDefinitionCode = customEntityDefinitionCode; }

    @Column(name = "PublishStatusCode", nullable = false)
    private String publishStatusCode;
    public String getPublishStatusCode() { return publishStatusCode; }
    public void setPublishStatusCode(String publishStatusCode) { this.publishStatusCode = publishStatusCode; }

    @Column(name = "PublishDate")
    private LocalDateTime publishDate;
    public LocalDateTime getPublishDate() { return publishDate; }
    public void setPublishDate(LocalDateTime publishDate) { this.publishDate = publishDate; }

    @Column(name = "LastPublishDate")
    private LocalDateTime lastPublishDate;
    public LocalDateTime getLastPublishDate() { return lastPublishDate; }
    public void setLastPublishDate(LocalDateTime lastPublishDate) { this.lastPublishDate = lastPublishDate; }

    @Column(name = "AccessRuleViolationActionId", nullable = false)
    private int accessRuleViolationActionId;
    public int getAccessRuleViolationActionId() { return accessRuleViolationActionId; }
    public void setAccessRuleViolationActionId(int accessRuleViolationActionId) { this.accessRuleViolationActionId = accessRuleViolationActionId; }

    @Column(name = "UserAreaCodeForSignInRedirect")
    private String userAreaCodeForSignInRedirect;
    public String getUserAreaCodeForSignInRedirect() { return userAreaCodeForSignInRedirect; }
    public void setUserAreaCodeForSignInRedirect(String userAreaCodeForSignInRedirect) { this.userAreaCodeForSignInRedirect = userAreaCodeForSignInRedirect; }

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "UserAreaCodeForSignInRedirect", insertable = false, updatable = false)
    private UserArea userAreaForSignInRedirect;
    public UserArea getUserAreaForSignInRedirect() { return userAreaForSignInRedirect; }
    public void setUserAreaForSignInRedirect(UserArea userAreaForSignInRedirect) { this.userAreaForSignInRedirect = userAreaForSignInRedirect; }

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime createDate;
    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }

    @Column(name = "CreatorId", nullable = false)
    private int creatorId;
    public int getCreatorId() { return creatorId; }
    public void setCreatorId(int creatorId) { this.creatorId = creatorId; }

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User creator;
    public User getCreator() { return creator; }
    public void setCreator(User creator) { this.creator = creator; }

    @OneToMany(mappedBy = "page", fetch = FetchType.LAZY)
    private List<PageGroupItem> pageGroupItems = new ArrayList<>();
    public List<PageGroupItem> getPageGroupItems() { return pageGroupItems; }
    public void setPageGroupItems(List<PageGroupItem> pageGroupItems) { this.pageGroupItems = pageGroupItems; }

    @OneToMany(mappedBy = "page", fetch = FetchType.LAZY)
    private List<PageTag> pageTags = new ArrayList<>();
    public List<PageTag> getPageTags() { return pageTags; }
    public void setPageTags(List<PageTag> pageTags) { this.pageTags = pageTags; }

    @OneToMany(mappedBy = "page", fetch = FetchType.LAZY)
    private List<PageVersion> pageVersions = new ArrayList<>();
    public List<PageVersion> getPageVersions() { return pageVersions; }
    public void setPageVersions(List<PageVersion> pageVersions) { this.pageVersions = pageVersions; }

    @OneToMany(mappedBy = "page", fetch = FetchType.LAZY)
    private List<PagePublishStatusQuery> pagePublishStatusQueries = new ArrayList<>();
    public List<PagePublishStatusQuery> getPagePublishStatusQueries() { return pagePublishStatusQueries; }
    public void setPagePublishStatusQueries(List<PagePublishStatusQuery> pagePublishStatusQueries) { this.pagePublishStatusQueries = pagePublishStatusQueries; }

    @OneToMany(mappedBy = "page", fetch = FetchType.LAZY)
    private List<PageAccessRule> accessRules = new ArrayList<>();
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
    public int getPageAccessRuleId() { return pageAccessRuleId; }
    public void setPageAccessRuleId(int pageAccessRuleId) { this.pageAccessRuleId = pageAccessRuleId; }

    @Column(name = "PageId", nullable = false)
    private int pageId;
    public int getPageId() { return pageId; }
    public void setPageId(int pageId) { this.pageId = pageId; }

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "PageId", insertable = false, updatable = false)
    private Page page;
    public Page getPage() { return page; }
    public void setPage(Page page) { this.page = page; }

    @Column(name = "UserAreaCode", nullable = false)
    private String userAreaCode;
    public String getUserAreaCode() { return userAreaCode; }
    public void setUserAreaCode(String userAreaCode) { this.userAreaCode = userAreaCode; }

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "UserAreaCode", insertable = false, updatable = false)
    private UserArea userArea;
    public UserArea getUserArea() { return userArea; }
    public void setUserArea(UserArea userArea) { this.userArea = userArea; }

    @Column(name = "RoleId")
    private Integer roleId;
    public Integer getRoleId() { return roleId; }
    public void setRoleId(Integer roleId) { this.roleId = roleId; }

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "RoleId", insertable = false, updatable = false)
    private Role role;
    public Role getRole() { return role; }
    public void setRole(Role role) { this.role = role; }

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime createDate;
    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }

    @Column(name = "CreatorId", nullable = false)
    private int creatorId;
    public int getCreatorId() { return creatorId; }
    public void setCreatorId(int creatorId) { this.creatorId = creatorId; }

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User creator;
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
    public int getPageBlockTypeId() { return pageBlockTypeId; }
    public void setPageBlockTypeId(int pageBlockTypeId) { this.pageBlockTypeId = pageBlockTypeId; }

    @Column(name = "Name", nullable = false)
    private String name;
    public String getName() { return name; }
    public void setName(String name) { this.name = name; }

    @Column(name = "Description")
    private String description;
    public String getDescription() { return description; }
    public void setDescription(String description) { this.description = description; }

    @Column(name = "FileName", nullable = false)
    private String fileName;
    public String getFileName() { return fileName; }
    public void setFileName(String fileName) { this.fileName = fileName; }

    @Column(name = "IsArchived", nullable = false)
    private boolean archived;
    public boolean isArchived() { return archived; }
    public void setArchived(boolean archived) { this.archived = archived; }

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime createDate;
    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }

    @Column(name = "UpdateDate", nullable = false)
    private LocalDateTime updateDate;
    public LocalDateTime getUpdateDate() { return updateDate; }
    public void setUpdateDate(LocalDateTime updateDate) { this.updateDate = updateDate; }

    @OneToMany(mappedBy = "pageBlockType", fetch = FetchType.LAZY)
    private List<PageBlockTypeTemplate> pageBlockTemplates = new ArrayList<>();
    public List<PageBlockTypeTemplate> getPageBlockTemplates() { return pageBlockTemplates; }
    public void setPageBlockTemplates(List<PageBlockTypeTemplate> pageBlockTemplates) { this.pageBlockTemplates = pageBlockTemplates; }

    @OneToMany(mappedBy = "pageBlockType", fetch = FetchType.LAZY)
    private List<PageVersionBlock> pageVersionBlocks = new ArrayList<>();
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
    public int getPageBlockTypeTemplateId() { return pageBlockTypeTemplateId; }
    public void setPageBlockTypeTemplateId(int pageBlockTypeTemplateId) { this.pageBlockTypeTemplateId = pageBlockTypeTemplateId; }

    @Column(name = "PageBlockTypeId", nullable = false)
    private int pageBlockTypeId;
    public int getPageBlockTypeId() { return pageBlockTypeId; }
    public void setPageBlockTypeId(int pageBlockTypeId) { this.pageBlockTypeId = pageBlockTypeId; }

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "PageBlockTypeId", insertable = false, updatable = false)
    private PageBlockType pageBlockType;
    public PageBlockType getPageBlockType() { return pageBlockType; }
    public void setPageBlockType(PageBlockType pageBlockType) { this.pageBlockType = pageBlockType; }

    @Column(name = "Name", nullable = false)
    private String name;
    public String getName() { return name; }
    public void setName(String name) { this.name = name; }

    @Column(name = "Description")
    private String description;
    public String getDescription() { return description; }
    public void setDescription(String description) { this.description = description; }

    @Column(name = "FileName", nullable = false)
    private String fileName;
    public String getFileName() { return fileName; }
    public void setFileName(String fileName) { this.fileName = fileName; }

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime createDate;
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
    public int getPageDirectoryId() { return pageDirectoryId; }
    public void setPageDirectoryId(int pageDirectoryId) { this.pageDirectoryId = pageDirectoryId; }

    @Column(name = "ParentPageDirectoryId")
    private Integer parentPageDirectoryId;
    public Integer getParentPageDirectoryId() { return parentPageDirectoryId; }
    public void setParentPageDirectoryId(Integer parentPageDirectoryId) { this.parentPageDirectoryId = parentPageDirectoryId; }

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "ParentPageDirectoryId", insertable = false, updatable = false)
    private PageDirectory parentPageDirectory;
    public PageDirectory getParentPageDirectory() { return parentPageDirectory; }
    public void setParentPageDirectory(PageDirectory parentPageDirectory) { this.parentPageDirectory = parentPageDirectory; }

    @Column(name = "Name")
    private String name;
    public String getName() { return name; }
    public void setName(String name) { this.name = name; }

    @Column(name = "UrlPath", nullable = false)
    private String urlPath;
    public String getUrlPath() { return urlPath; }
    public void setUrlPath(String urlPath) { this.urlPath = urlPath; }

    @Column(name = "AccessRuleViolationActionId", nullable = false)
    private int accessRuleViolationActionId;
    public int getAccessRuleViolationActionId() { return accessRuleViolationActionId; }
    public void setAccessRuleViolationActionId(int accessRuleViolationActionId) { this.accessRuleViolationActionId = accessRuleViolationActionId; }

    @Column(name = "UserAreaCodeForSignInRedirect")
    private String userAreaCodeForSignInRedirect;
    public String getUserAreaCodeForSignInRedirect() { return userAreaCodeForSignInRedirect; }
    public void setUserAreaCodeForSignInRedirect(String userAreaCodeForSignInRedirect) { this.userAreaCodeForSignInRedirect = userAreaCodeForSignInRedirect; }

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "UserAreaCodeForSignInRedirect", insertable = false, updatable = false)
    private UserArea userAreaForSignInRedirect;
    public UserArea getUserAreaForSignInRedirect() { return userAreaForSignInRedirect; }
    public void setUserAreaForSignInRedirect(UserArea userAreaForSignInRedirect) { this.userAreaForSignInRedirect = userAreaForSignInRedirect; }

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime createDate;
    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }

    @Column(name = "CreatorId", nullable = false)
    private int creatorId;
    public int getCreatorId() { return creatorId; }
    public void setCreatorId(int creatorId) { this.creatorId = creatorId; }

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User creator;
    public User getCreator() { return creator; }
    public void setCreator(User creator) { this.creator = creator; }

    @OneToMany(mappedBy = "pageDirectory", fetch = FetchType.LAZY)
    private List<Page> pages = new ArrayList<>();
    public List<Page> getPages() { return pages; }
    public void setPages(List<Page> pages) { this.pages = pages; }

    @OneToMany(mappedBy = "parentPageDirectory", fetch = FetchType.LAZY)
    private List<PageDirectory> childPageDirectories = new ArrayList<>();
    public List<PageDirectory> getChildPageDirectories() { return childPageDirectories; }
    public void setChildPageDirectories(List<PageDirectory> childPageDirectories) { this.childPageDirectories = childPageDirectories; }

    @OneToMany(mappedBy = "pageDirectory", fetch = FetchType.LAZY)
    private List<PageDirectoryLocale> pageDirectoryLocales = new ArrayList<>();
    public List<PageDirectoryLocale> getPageDirectoryLocales() { return pageDirectoryLocales; }
    public void setPageDirectoryLocales(List<PageDirectoryLocale> pageDirectoryLocales) { this.pageDirectoryLocales = pageDirectoryLocales; }

    @OneToMany(mappedBy = "pageDirectory", fetch = FetchType.LAZY)
    private List<PageDirectoryAccessRule> accessRules = new ArrayList<>();
    public List<PageDirectoryAccessRule> getAccessRules() { return accessRules; }
    public void setAccessRules(List<PageDirectoryAccessRule> accessRules) { this.accessRules = accessRules; }

    @OneToMany(mappedBy = "descendantPageDirectory", fetch = FetchType.LAZY)
    private List<PageDirectoryClosure> ancestorPageDirectories = new ArrayList<>();
    public List<PageDirectoryClosure> getAncestorPageDirectories() { return ancestorPageDirectories; }
    public void setAncestorPageDirectories(List<PageDirectoryClosure> ancestorPageDirectories) { this.ancestorPageDirectories = ancestorPageDirectories; }

    @OneToMany(mappedBy = "ancestorPageDirectory", fetch = FetchType.LAZY)
    private List<PageDirectoryClosure> descendantPageDirectories = new ArrayList<>();
    public List<PageDirectoryClosure> getDescendantPageDirectories() { return descendantPageDirectories; }
    public void setDescendantPageDirectories(List<PageDirectoryClosure> descendantPageDirectories) { this.descendantPageDirectories = descendantPageDirectories; }

    @OneToOne(mappedBy = "pageDirectory", fetch = FetchType.LAZY)
    private PageDirectoryPath pageDirectoryPath;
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
    public int getPageDirectoryAccessRuleId() { return pageDirectoryAccessRuleId; }
    public void setPageDirectoryAccessRuleId(int pageDirectoryAccessRuleId) { this.pageDirectoryAccessRuleId = pageDirectoryAccessRuleId; }

    @Column(name = "PageDirectoryId", nullable = false)
    private int pageDirectoryId;
    public int getPageDirectoryId() { return pageDirectoryId; }
    public void setPageDirectoryId(int pageDirectoryId) { this.pageDirectoryId = pageDirectoryId; }

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "PageDirectoryId", insertable = false, updatable = false)
    private PageDirectory pageDirectory;
    public PageDirectory getPageDirectory() { return pageDirectory; }
    public void setPageDirectory(PageDirectory pageDirectory) { this.pageDirectory = pageDirectory; }

    @Column(name = "UserAreaCode", nullable = false)
    private String userAreaCode;
    public String getUserAreaCode() { return userAreaCode; }
    public void setUserAreaCode(String userAreaCode) { this.userAreaCode = userAreaCode; }

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "UserAreaCode", insertable = false, updatable = false)
    private UserArea userArea;
    public UserArea getUserArea() { return userArea; }
    public void setUserArea(UserArea userArea) { this.userArea = userArea; }

    @Column(name = "RoleId")
    private Integer roleId;
    public Integer getRoleId() { return roleId; }
    public void setRoleId(Integer roleId) { this.roleId = roleId; }

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "RoleId", insertable = false, updatable = false)
    private Role role;
    public Role getRole() { return role; }
    public void setRole(Role role) { this.role = role; }

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime createDate;
    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }

    @Column(name = "CreatorId", nullable = false)
    private int creatorId;
    public int getCreatorId() { return creatorId; }
    public void setCreatorId(int creatorId) { this.creatorId = creatorId; }

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User creator;
    public User getCreator() { return creator; }
    public void setCreator(User creator) { this.creator = creator; }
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
@IdClass(PageDirectoryClosure.Key.class)
public class PageDirectoryClosure {

    @Id
    @Column(name = "AncestorPageDirectoryId", nullable = false)
    private int ancestorPageDirectoryId;
    public int getAncestorPageDirectoryId() { return ancestorPageDirectoryId; }
    public void setAncestorPageDirectoryId(int ancestorPageDirectoryId) { this.ancestorPageDirectoryId = ancestorPageDirectoryId; }

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "AncestorPageDirectoryId", insertable = false, updatable = false)
    private PageDirectory ancestorPageDirectory;
    public PageDirectory getAncestorPageDirectory() { return ancestorPageDirectory; }
    public void setAncestorPageDirectory(PageDirectory ancestorPageDirectory) { this.ancestorPageDirectory = ancestorPageDirectory; }

    @Id
    @Column(name = "DescendantPageDirectoryId", nullable = false)
    private int descendantPageDirectoryId;
    public int getDescendantPageDirectoryId() { return descendantPageDirectoryId; }
    public void setDescendantPageDirectoryId(int descendantPageDirectoryId) { this.descendantPageDirectoryId = descendantPageDirectoryId; }

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "DescendantPageDirectoryId", insertable = false, updatable = false)
    private PageDirectory descendantPageDirectory;
    public PageDirectory getDescendantPageDirectory() { return descendantPageDirectory; }
    public void setDescendantPageDirectory(PageDirectory descendantPageDirectory) { this.descendantPageDirectory = descendantPageDirectory; }

    @Column(name = "Distance", nullable = false)
    private int distance;
    public int getDistance() { return distance; }
    public void setDistance(int distance) { this.distance = distance; }

    public static class Key implements Serializable {
        private int ancestorPageDirectoryId;
        private int descendantPageDirectoryId;
        public Key() { }
        public Key(int ancestorPageDirectoryId, int descendantPageDirectoryId) { this.ancestorPageDirectoryId = ancestorPageDirectoryId; this.descendantPageDirectoryId = descendantPageDirectoryId; }
        @Override public boolean equals(Object o) { return o instanceof Key k && ancestorPageDirectoryId == k.ancestorPageDirectoryId && descendantPageDirectoryId == k.descendantPageDirectoryId; }
        @Override public int hashCode() { return Objects.hash(ancestorPageDirectoryId, descendantPageDirectoryId); }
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
    @Column(name = "PageDirectoryLocaleId", nullable = false)
    private int pageDirectoryLocaleId;
    public int getPageDirectoryLocaleId() { return pageDirectoryLocaleId; }
    public void setPageDirectoryLocaleId(int pageDirectoryLocaleId) { this.pageDirectoryLocaleId = pageDirectoryLocaleId; }

    @Column(name = "PageDirectoryId", nullable = false)
    private int pageDirectoryId;
    public int getPageDirectoryId() { return pageDirectoryId; }
    public void setPageDirectoryId(int pageDirectoryId) { this.pageDirectoryId = pageDirectoryId; }

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "PageDirectoryId", insertable = false, updatable = false)
    private PageDirectory pageDirectory;
    public PageDirectory getPageDirectory() { return pageDirectory; }
    public void setPageDirectory(PageDirectory pageDirectory) { this.pageDirectory = pageDirectory; }

    @Column(name = "LocaleId", nullable = false)
    private int localeId;
    public int getLocaleId() { return localeId; }
    public void setLocaleId(int localeId) { this.localeId = localeId; }

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "LocaleId", insertable = false, updatable = false)
    private Locale locale;
    public Locale getLocale() { return locale; }
    public void setLocale(Locale locale) { this.locale = locale; }

    @Column(name = "UrlPath", nullable = false)
    private String urlPath;
    public String getUrlPath() { return urlPath; }
    public void setUrlPath(String urlPath) { this.urlPath = urlPath; }

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime createDate;
    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }

    @Column(name = "CreatorId", nullable = false)
    private int creatorId;
    public int getCreatorId() { return creatorId; }
    public void setCreatorId(int creatorId) { this.creatorId = creatorId; }

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User creator;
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
    public int getPageDirectoryId() { return pageDirectoryId; }
    public void setPageDirectoryId(int pageDirectoryId) { this.pageDirectoryId = pageDirectoryId; }

    @OneToOne(fetch = FetchType.LAZY, optional = false)
    @PrimaryKeyJoinColumn(name = "PageDirectoryId", referencedColumnName = "PageDirectoryId")
    private PageDirectory pageDirectory;
    public PageDirectory getPageDirectory() { return pageDirectory; }
    public void setPageDirectory(PageDirectory pageDirectory) { this.pageDirectory = pageDirectory; }

    @Column(name = "Depth", nullable = false)
    private int depth;
    public int getDepth() { return depth; }
    public void setDepth(int depth) { this.depth = depth; }

    @Column(name = "FullUrlPath", nullable = false)
    private String fullUrlPath;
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
    public int getPageGroupId() { return pageGroupId; }
    public void setPageGroupId(int pageGroupId) { this.pageGroupId = pageGroupId; }

    @Column(name = "GroupName", nullable = false)
    private String groupName;
    public String getGroupName() { return groupName; }
    public void setGroupName(String groupName) { this.groupName = groupName; }

    @Column(name = "ParentPageGroupId")
    private Integer parentGroupId;
    public Integer getParentGroupId() { return parentGroupId; }
    public void setParentGroupId(Integer parentGroupId) { this.parentGroupId = parentGroupId; }

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "ParentPageGroupId", insertable = false, updatable = false)
    private PageGroup parentPageGroup;
    public PageGroup getParentPageGroup() { return parentPageGroup; }
    public void setParentPageGroup(PageGroup parentPageGroup) { this.parentPageGroup = parentPageGroup; }

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime createDate;
    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }

    @Column(name = "CreatorId", nullable = false)
    private int creatorId;
    public int getCreatorId() { return creatorId; }
    public void setCreatorId(int creatorId) { this.creatorId = creatorId; }

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User creator;
    public User getCreator() { return creator; }
    public void setCreator(User creator) { this.creator = creator; }

    @OneToMany(mappedBy = "pageGroup", fetch = FetchType.LAZY)
    private List<PageGroupItem> pageGroupItems = new ArrayList<>();
    public List<PageGroupItem> getPageGroupItems() { return pageGroupItems; }
    public void setPageGroupItems(List<PageGroupItem> pageGroupItems) { this.pageGroupItems = pageGroupItems; }

    @OneToMany(mappedBy = "parentPageGroup", fetch = FetchType.LAZY)
    private List<PageGroup> childPageGroups = new ArrayList<>();
    public List<PageGroup> getChildPageGroups() { return childPageGroups; }
    public void setChildPageGroups(List<PageGroup> childPageGroups) { this.childPageGroups = childPageGroups; }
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
@IdClass(PageGroupItem.Key.class)
public class PageGroupItem {

    @Id
    @Column(name = "PageId", nullable = false)
    private int pageId;
    public int getPageId() { return pageId; }
    public void setPageId(int pageId) { this.pageId = pageId; }

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "PageId", insertable = false, updatable = false)
    private Page page;
    public Page getPage() { return page; }
    public void setPage(Page page) { this.page = page; }

    @Id
    @Column(name = "PageGroupId", nullable = false)
    private int pageGroupId;
    public int getPageGroupId() { return pageGroupId; }
    public void setPageGroupId(int pageGroupId) { this.pageGroupId = pageGroupId; }

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "PageGroupId", insertable = false, updatable = false)
    private PageGroup pageGroup;
    public PageGroup getPageGroup() { return pageGroup; }
    public void setPageGroup(PageGroup pageGroup) { this.pageGroup = pageGroup; }

    @Column(name = "Ordering", nullable = false)
    private int ordering;
    public int getOrdering() { return ordering; }
    public void setOrdering(int ordering) { this.ordering = ordering; }

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime createDate;
    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }

    @Column(name = "CreatorId", nullable = false)
    private int creatorId;
    public int getCreatorId() { return creatorId; }
    public void setCreatorId(int creatorId) { this.creatorId = creatorId; }

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User creator;
    public User getCreator() { return creator; }
    public void setCreator(User creator) { this.creator = creator; }

    public static class Key implements Serializable {
        private int pageId;
        private int pageGroupId;
        public Key() { }
        public Key(int pageId, int pageGroupId) { this.pageId = pageId; this.pageGroupId = pageGroupId; }
        @Override public boolean equals(Object o) { return o instanceof Key k && pageId == k.pageId && pageGroupId == k.pageGroupId; }
        @Override public int hashCode() { return Objects.hash(pageId, pageGroupId); }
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
@IdClass(PagePublishStatusQuery.Key.class)
public class PagePublishStatusQuery {

    @Id
    @Column(name = "PageId", nullable = false)
    private int pageId;
    public int getPageId() { return pageId; }
    public void setPageId(int pageId) { this.pageId = pageId; }

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "PageId", insertable = false, updatable = false)
    private Page page;
    public Page getPage() { return page; }
    public void setPage(Page page) { this.page = page; }

    @Id
    @Column(name = "PublishStatusQueryId", nullable = false)
    private short publishStatusQueryId;
    public short getPublishStatusQueryId() { return publishStatusQueryId; }
    public void setPublishStatusQueryId(short publishStatusQueryId) { this.publishStatusQueryId = publishStatusQueryId; }

    @Column(name = "PageVersionId", nullable = false)
    private int pageVersionId;
    public int getPageVersionId() { return pageVersionId; }
    public void setPageVersionId(int pageVersionId) { this.pageVersionId = pageVersionId; }

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "PageVersionId", insertable = false, updatable = false)
    private PageVersion pageVersion;
    public PageVersion getPageVersion() { return pageVersion; }
    public void setPageVersion(PageVersion pageVersion) { this.pageVersion = pageVersion; }

    public static class Key implements Serializable {
        private int pageId;
        private short publishStatusQueryId;
        public Key() { }
        public Key(int pageId, short publishStatusQueryId) { this.pageId = pageId; this.publishStatusQueryId = publishStatusQueryId; }
        @Override public boolean equals(Object o) { return o instanceof Key k && pageId == k.pageId && publishStatusQueryId == k.publishStatusQueryId; }
        @Override public int hashCode() { return Objects.hash(pageId, publishStatusQueryId); }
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
@IdClass(PageTag.Key.class)
public class PageTag {

    @Id
    @Column(name = "PageId", nullable = false)
    private int pageId;
    public int getPageId() { return pageId; }
    public void setPageId(int pageId) { this.pageId = pageId; }

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "PageId", insertable = false, updatable = false)
    private Page page;
    public Page getPage() { return page; }
    public void setPage(Page page) { this.page = page; }

    @Id
    @Column(name = "TagId", nullable = false)
    private int tagId;
    public int getTagId() { return tagId; }
    public void setTagId(int tagId) { this.tagId = tagId; }

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "TagId", insertable = false, updatable = false)
    private Tag tag;
    public Tag getTag() { return tag; }
    public void setTag(Tag tag) { this.tag = tag; }

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime createDate;
    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }

    @Column(name = "CreatorId", nullable = false)
    private int creatorId;
    public int getCreatorId() { return creatorId; }
    public void setCreatorId(int creatorId) { this.creatorId = creatorId; }

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User creator;
    public User getCreator() { return creator; }
    public void setCreator(User creator) { this.creator = creator; }

    public static class Key implements Serializable {
        private int pageId;
        private int tagId;
        public Key() { }
        public Key(int pageId, int tagId) { this.pageId = pageId; this.tagId = tagId; }
        @Override public boolean equals(Object o) { return o instanceof Key k && pageId == k.pageId && tagId == k.tagId; }
        @Override public int hashCode() { return Objects.hash(pageId, tagId); }
    }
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
    public int getPageTemplateId() { return pageTemplateId; }
    public void setPageTemplateId(int pageTemplateId) { this.pageTemplateId = pageTemplateId; }

    @Column(name = "PageTypeId", nullable = false)
    private int pageTypeId;
    public int getPageTypeId() { return pageTypeId; }
    public void setPageTypeId(int pageTypeId) { this.pageTypeId = pageTypeId; }

    @Column(name = "FileName", nullable = false)
    private String fileName;
    public String getFileName() { return fileName; }
    public void setFileName(String fileName) { this.fileName = fileName; }

    @Column(name = "FullPath", nullable = false)
    private String fullPath;
    public String getFullPath() { return fullPath; }
    public void setFullPath(String fullPath) { this.fullPath = fullPath; }

    @Column(name = "Name", nullable = false)
    private String name;
    public String getName() { return name; }
    public void setName(String name) { this.name = name; }

    @Column(name = "Description")
    private String description;
    public String getDescription() { return description; }
    public void setDescription(String description) { this.description = description; }

    @Column(name = "CustomEntityDefinitionCode")
    private String customEntityDefinitionCode;
    public String getCustomEntityDefinitionCode() { return customEntityDefinitionCode; }
    public void setCustomEntityDefinitionCode(String customEntityDefinitionCode) { this.customEntityDefinitionCode = customEntityDefinitionCode; }

    @Column(name = "CustomEntityModelType")
    private String customEntityModelType;
    public String getCustomEntityModelType() { return customEntityModelType; }
    public void setCustomEntityModelType(String customEntityModelType) { this.customEntityModelType = customEntityModelType; }

    @Column(name = "IsArchived", nullable = false)
    private boolean archived;
    public boolean isArchived() { return archived; }
    public void setArchived(boolean archived) { this.archived = archived; }

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime createDate;
    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }

    @Column(name = "UpdateDate", nullable = false)
    private LocalDateTime updateDate;
    public LocalDateTime getUpdateDate() { return updateDate; }
    public void setUpdateDate(LocalDateTime updateDate) { this.updateDate = updateDate; }

    @OneToMany(mappedBy = "pageTemplate", fetch = FetchType.LAZY)
    private List<PageTemplateRegion> pageTemplateRegions = new ArrayList<>();
    public List<PageTemplateRegion> getPageTemplateRegions() { return pageTemplateRegions; }
    public void setPageTemplateRegions(List<PageTemplateRegion> pageTemplateRegions) { this.pageTemplateRegions = pageTemplateRegions; }

    @OneToMany(mappedBy = "pageTemplate", fetch = FetchType.LAZY)
    private List<PageVersion> pageVersions = new ArrayList<>();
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
    public int getPageTemplateRegionId() { return pageTemplateRegionId; }
    public void setPageTemplateRegionId(int pageTemplateRegionId) { this.pageTemplateRegionId = pageTemplateRegionId; }

    @Column(name = "PageTemplateId", nullable = false)
    private int pageTemplateId;
    public int getPageTemplateId() { return pageTemplateId; }
    public void setPageTemplateId(int pageTemplateId) { this.pageTemplateId = pageTemplateId; }

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "PageTemplateId", insertable = false, updatable = false)
    private PageTemplate pageTemplate;
    public PageTemplate getPageTemplate() { return pageTemplate; }
    public void setPageTemplate(PageTemplate pageTemplate) { this.pageTemplate = pageTemplate; }

    @Column(name = "Name", nullable = false)
    private String name;
    public String getName() { return name; }
    public void setName(String name) { this.name = name; }

    @Column(name = "IsCustomEntityRegion", nullable = false)
    private boolean customEntityRegion;
    public boolean isCustomEntityRegion() { return customEntityRegion; }
    public void setCustomEntityRegion(boolean customEntityRegion) { this.customEntityRegion = customEntityRegion; }

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime createDate;
    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }

    @Column(name = "UpdateDate", nullable = false)
    private LocalDateTime updateDate;
    public LocalDateTime getUpdateDate() { return updateDate; }
    public void setUpdateDate(LocalDateTime updateDate) { this.updateDate = updateDate; }

    @OneToMany(mappedBy = "pageTemplateRegion", fetch = FetchType.LAZY)
    private List<PageVersionBlock> pageVersionBlocks = new ArrayList<>();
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
    public int getPageVersionId() { return pageVersionId; }
    public void setPageVersionId(int pageVersionId) { this.pageVersionId = pageVersionId; }

    @Column(name = "PageId", nullable = false)
    private int pageId;
    public int getPageId() { return pageId; }
    public void setPageId(int pageId) { this.pageId = pageId; }

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "PageId", insertable = false, updatable = false)
    private Page page;
    public Page getPage() { return page; }
    public void setPage(Page page) { this.page = page; }

    @Column(name = "PageTemplateId", nullable = false)
    private int pageTemplateId;
    public int getPageTemplateId() { return pageTemplateId; }
    public void setPageTemplateId(int pageTemplateId) { this.pageTemplateId = pageTemplateId; }

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "PageTemplateId", insertable = false, updatable = false)
    private PageTemplate pageTemplate;
    public PageTemplate getPageTemplate() { return pageTemplate; }
    public void setPageTemplate(PageTemplate pageTemplate) { this.pageTemplate = pageTemplate; }

    @Column(name = "DisplayVersion", nullable = false)
    private int displayVersion;
    public int getDisplayVersion() { return displayVersion; }
    public void setDisplayVersion(int displayVersion) { this.displayVersion = displayVersion; }

    @Column(name = "Title", nullable = false)
    private String title;
    public String getTitle() { return title; }
    public void setTitle(String title) { this.title = title; }

    @Column(name = "MetaDescription", nullable = false)
    private String metaDescription;
    public String getMetaDescription() { return metaDescription; }
    public void setMetaDescription(String metaDescription) { this.metaDescription = metaDescription; }

    @Column(name = "WorkFlowStatusId", nullable = false)
    private int workFlowStatusId;
    public int getWorkFlowStatusId() { return workFlowStatusId; }
    public void setWorkFlowStatusId(int workFlowStatusId) { this.workFlowStatusId = workFlowStatusId; }

    @Column(name = "ExcludeFromSitemap", nullable = false)
    private boolean excludeFromSitemap;
    public boolean isExcludeFromSitemap() { return excludeFromSitemap; }
    public void setExcludeFromSitemap(boolean excludeFromSitemap) { this.excludeFromSitemap = excludeFromSitemap; }

    @Column(name = "OpenGraphTitle")
    private String openGraphTitle;
    public String getOpenGraphTitle() { return openGraphTitle; }
    public void setOpenGraphTitle(String openGraphTitle) { this.openGraphTitle = openGraphTitle; }

    @Column(name = "OpenGraphDescription")
    private String openGraphDescription;
    public String getOpenGraphDescription() { return openGraphDescription; }
    public void setOpenGraphDescription(String openGraphDescription) { this.openGraphDescription = openGraphDescription; }

    @Column(name = "OpenGraphImageId")
    private Integer openGraphImageId;
    public Integer getOpenGraphImageId() { return openGraphImageId; }
    public void setOpenGraphImageId(Integer openGraphImageId) { this.openGraphImageId = openGraphImageId; }

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "OpenGraphImageId", insertable = false, updatable = false)
    private ImageAsset openGraphImageAsset;
    public ImageAsset getOpenGraphImageAsset() { return openGraphImageAsset; }
    public void setOpenGraphImageAsset(ImageAsset openGraphImageAsset) { this.openGraphImageAsset = openGraphImageAsset; }

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime createDate;
    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }

    @Column(name = "CreatorId", nullable = false)
    private int creatorId;
    public int getCreatorId() { return creatorId; }
    public void setCreatorId(int creatorId) { this.creatorId = creatorId; }

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User creator;
    public User getCreator() { return creator; }
    public void setCreator(User creator) { this.creator = creator; }

    @OneToMany(mappedBy = "pageVersion", fetch = FetchType.LAZY)
    private List<PagePublishStatusQuery> pagePublishStatusQueries = new ArrayList<>();
    public List<PagePublishStatusQuery> getPagePublishStatusQueries() { return pagePublishStatusQueries; }
    public void setPagePublishStatusQueries(List<PagePublishStatusQuery> pagePublishStatusQueries) { this.pagePublishStatusQueries = pagePublishStatusQueries; }

    @OneToMany(mappedBy = "pageVersion", fetch = FetchType.LAZY)
    private List<PageVersionBlock> pageVersionBlocks = new ArrayList<>();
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
    public int getPageVersionBlockId() { return pageVersionBlockId; }
    public void setPageVersionBlockId(int pageVersionBlockId) { this.pageVersionBlockId = pageVersionBlockId; }

    @Column(name = "PageVersionId", nullable = false)
    private int pageVersionId;
    public int getPageVersionId() { return pageVersionId; }
    public void setPageVersionId(int pageVersionId) { this.pageVersionId = pageVersionId; }

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "PageVersionId", insertable = false, updatable = false)
    private PageVersion pageVersion;
    public PageVersion getPageVersion() { return pageVersion; }
    public void setPageVersion(PageVersion pageVersion) { this.pageVersion = pageVersion; }

    @Column(name = "PageTemplateRegionId", nullable = false)
    private int pageTemplateRegionId;
    public int getPageTemplateRegionId() { return pageTemplateRegionId; }
    public void setPageTemplateRegionId(int pageTemplateRegionId) { this.pageTemplateRegionId = pageTemplateRegionId; }

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "PageTemplateRegionId", insertable = false, updatable = false)
    private PageTemplateRegion pageTemplateRegion;
    public PageTemplateRegion getPageTemplateRegion() { return pageTemplateRegion; }
    public void setPageTemplateRegion(PageTemplateRegion pageTemplateRegion) { this.pageTemplateRegion = pageTemplateRegion; }

    @Column(name = "PageBlockTypeId", nullable = false)
    private int pageBlockTypeId;
    public int getPageBlockTypeId() { return pageBlockTypeId; }
    public void setPageBlockTypeId(int pageBlockTypeId) { this.pageBlockTypeId = pageBlockTypeId; }

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "PageBlockTypeId", insertable = false, updatable = false)
    private PageBlockType pageBlockType;
    public PageBlockType getPageBlockType() { return pageBlockType; }
    public void setPageBlockType(PageBlockType pageBlockType) { this.pageBlockType = pageBlockType; }

    @Column(name = "SerializedData", nullable = false)
    private String serializedData;
    public String getSerializedData() { return serializedData; }
    public void setSerializedData(String serializedData) { this.serializedData = serializedData; }

    @Column(name = "Ordering", nullable = false)
    private int ordering;
    public int getOrdering() { return ordering; }
    public void setOrdering(int ordering) { this.ordering = ordering; }

    @Column(name = "PageBlockTypeTemplateId")
    private Integer pageBlockTypeTemplateId;
    public Integer getPageBlockTypeTemplateId() { return pageBlockTypeTemplateId; }
    public void setPageBlockTypeTemplateId(Integer pageBlockTypeTemplateId) { this.pageBlockTypeTemplateId = pageBlockTypeTemplateId; }

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageBlockTypeTemplateId", insertable = false, updatable = false)
    private PageBlockTypeTemplate pageBlockTypeTemplate;
    public PageBlockTypeTemplate getPageBlockTypeTemplate() { return pageBlockTypeTemplate; }
    public void setPageBlockTypeTemplate(PageBlockTypeTemplate pageBlockTypeTemplate) { this.pageBlockTypeTemplate = pageBlockTypeTemplate; }

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime createDate;
    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }

    @Column(name = "CreatorId", nullable = false)
    private int creatorId;
    public int getCreatorId() { return creatorId; }
    public void setCreatorId(int creatorId) { this.creatorId = creatorId; }

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User creator;
    public User getCreator() { return creator; }
    public void setCreator(User creator) { this.creator = creator; }

    @Column(name = "UpdateDate", nullable = false)
    private LocalDateTime updateDate;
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
    public int getPermissionId() { return permissionId; }
    public void setPermissionId(int permissionId) { this.permissionId = permissionId; }

    @Column(name = "EntityDefinitionCode")
    private String entityDefinitionCode;
    public String getEntityDefinitionCode() { return entityDefinitionCode; }
    public void setEntityDefinitionCode(String entityDefinitionCode) { this.entityDefinitionCode = entityDefinitionCode; }

    @Column(name = "PermissionCode", nullable = false)
    private String permissionCode;
    public String getPermissionCode() { return permissionCode; }
    public void setPermissionCode(String permissionCode) { this.permissionCode = permissionCode; }

    @OneToMany(mappedBy = "permission", fetch = FetchType.LAZY)
    private List<RolePermission> rolePermissions = new ArrayList<>();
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
    public int getRoleId() { return roleId; }
    public void setRoleId(int roleId) { this.roleId = roleId; }

    @Column(name = "Title", nullable = false)
    private String title;
    public String getTitle() { return title; }
    public void setTitle(String title) { this.title = title; }

    @Column(name = "RoleCode")
    private String roleCode;
    public String getRoleCode() { return roleCode; }
    public void setRoleCode(String roleCode) { this.roleCode = roleCode; }

    @Column(name = "UserAreaCode", nullable = false)
    private String userAreaCode;
    public String getUserAreaCode() { return userAreaCode; }
    public void setUserAreaCode(String userAreaCode) { this.userAreaCode = userAreaCode; }

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "UserAreaCode", insertable = false, updatable = false)
    private UserArea userArea;
    public UserArea getUserArea() { return userArea; }
    public void setUserArea(UserArea userArea) { this.userArea = userArea; }

    @OneToMany(mappedBy = "role", fetch = FetchType.LAZY)
    private List<RolePermission> rolePermissions = new ArrayList<>();
    public List<RolePermission> getRolePermissions() { return rolePermissions; }
    public void setRolePermissions(List<RolePermission> rolePermissions) { this.rolePermissions = rolePermissions; }

    @OneToMany(mappedBy = "role", fetch = FetchType.LAZY)
    private List<PageAccessRule> pageAccessRules = new ArrayList<>();
    public List<PageAccessRule> getPageAccessRules() { return pageAccessRules; }
    public void setPageAccessRules(List<PageAccessRule> pageAccessRules) { this.pageAccessRules = pageAccessRules; }

    @OneToMany(mappedBy = "role", fetch = FetchType.LAZY)
    private List<PageDirectoryAccessRule> pageDirectoryAccessRules = new ArrayList<>();
    public List<PageDirectoryAccessRule> getPageDirectoryAccessRules() { return pageDirectoryAccessRules; }
    public void setPageDirectoryAccessRules(List<PageDirectoryAccessRule> pageDirectoryAccessRules) { this.pageDirectoryAccessRules = pageDirectoryAccessRules; }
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
@IdClass(RolePermission.Key.class)
public class RolePermission {

    @Id
    @Column(name = "RoleId", nullable = false)
    private int roleId;
    public int getRoleId() { return roleId; }
    public void setRoleId(int roleId) { this.roleId = roleId; }

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "RoleId", insertable = false, updatable = false)
    private Role role;
    public Role getRole() { return role; }
    public void setRole(Role role) { this.role = role; }

    @Id
    @Column(name = "PermissionId", nullable = false)
    private int permissionId;
    public int getPermissionId() { return permissionId; }
    public void setPermissionId(int permissionId) { this.permissionId = permissionId; }

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "PermissionId", insertable = false, updatable = false)
    private Permission permission;
    public Permission getPermission() { return permission; }
    public void setPermission(Permission permission) { this.permission = permission; }

    public static class Key implements Serializable {
        private int roleId;
        private int permissionId;
        public Key() { }
        public Key(int roleId, int permissionId) { this.roleId = roleId; this.permissionId = permissionId; }
        @Override public boolean equals(Object o) { return o instanceof Key k && roleId == k.roleId && permissionId == k.permissionId; }
        @Override public int hashCode() { return Objects.hash(roleId, permissionId); }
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
    @Column(name = "TagId", nullable = false)
    private int tagId;
    public int getTagId() { return tagId; }
    public void setTagId(int tagId) { this.tagId = tagId; }

    @Column(name = "TagText", nullable = false)
    private String tagText;
    public String getTagText() { return tagText; }
    public void setTagText(String tagText) { this.tagText = tagText; }

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime createDate;
    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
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
    @Column(name = "UserId", nullable = false)
    private int userId;
    public int getUserId() { return userId; }
    public void setUserId(int userId) { this.userId = userId; }

    @Column(name = "FirstName")
    private String firstName;
    public String getFirstName() { return firstName; }
    public void setFirstName(String firstName) { this.firstName = firstName; }

    @Column(name = "LastName")
    private String lastName;
    public String getLastName() { return lastName; }
    public void setLastName(String lastName) { this.lastName = lastName; }

    @Column(name = "DisplayName")
    private String displayName;
    public String getDisplayName() { return displayName; }
    public void setDisplayName(String displayName) { this.displayName = displayName; }

    @Column(name = "Email")
    private String email;
    public String getEmail() { return email; }
    public void setEmail(String email) { this.email = email; }

    @Column(name = "UniqueEmail")
    private String uniqueEmail;
    public String getUniqueEmail() { return uniqueEmail; }
    public void setUniqueEmail(String uniqueEmail) { this.uniqueEmail = uniqueEmail; }

    @Column(name = "Username", nullable = false)
    private String username;
    public String getUsername() { return username; }
    public void setUsername(String username) { this.username = username; }

    @Column(name = "UniqueUsername", nullable = false)
    private String uniqueUsername;
    public String getUniqueUsername() { return uniqueUsername; }
    public void setUniqueUsername(String uniqueUsername) { this.uniqueUsername = uniqueUsername; }

    @Column(name = "EmailDomainId")
    private Integer emailDomainId;
    public Integer getEmailDomainId() { return emailDomainId; }
    public void setEmailDomainId(Integer emailDomainId) { this.emailDomainId = emailDomainId; }

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "EmailDomainId", insertable = false, updatable = false)
    private EmailDomain emailDomain;
    public EmailDomain getEmailDomain() { return emailDomain; }
    public void setEmailDomain(EmailDomain emailDomain) { this.emailDomain = emailDomain; }

    @Column(name = "Password")
    private String password;
    public String getPassword() { return password; }
    public void setPassword(String password) { this.password = password; }

    @Column(name = "PasswordHashVersion")
    private Integer passwordHashVersion;
    public Integer getPasswordHashVersion() { return passwordHashVersion; }
    public void setPasswordHashVersion(Integer passwordHashVersion) { this.passwordHashVersion = passwordHashVersion; }

    @Column(name = "SecurityStamp", nullable = false)
    private String securityStamp;
    public String getSecurityStamp() { return securityStamp; }
    public void setSecurityStamp(String securityStamp) { this.securityStamp = securityStamp; }

    @Column(name = "DeletedDate")
    private LocalDateTime deletedDate;
    public LocalDateTime getDeletedDate() { return deletedDate; }
    public void setDeletedDate(LocalDateTime deletedDate) { this.deletedDate = deletedDate; }

    @Column(name = "DeactivatedDate")
    private LocalDateTime deactivatedDate;
    public LocalDateTime getDeactivatedDate() { return deactivatedDate; }
    public void setDeactivatedDate(LocalDateTime deactivatedDate) { this.deactivatedDate = deactivatedDate; }

    @Column(name = "LastPasswordChangeDate", nullable = false)
    private LocalDateTime lastPasswordChangeDate;
    public LocalDateTime getLastPasswordChangeDate() { return lastPasswordChangeDate; }
    public void setLastPasswordChangeDate(LocalDateTime lastPasswordChangeDate) { this.lastPasswordChangeDate = lastPasswordChangeDate; }

    @Column(name = "LastSignInDate")
    private LocalDateTime lastSignInDate;
    public LocalDateTime getLastSignInDate() { return lastSignInDate; }
    public void setLastSignInDate(LocalDateTime lastSignInDate) { this.lastSignInDate = lastSignInDate; }

    @Column(name = "PreviousSignInDate")
    private LocalDateTime previousSignInDate;
    public LocalDateTime getPreviousSignInDate() { return previousSignInDate; }
    public void setPreviousSignInDate(LocalDateTime previousSignInDate) { this.previousSignInDate = previousSignInDate; }

    @Column(name = "RequirePasswordChange", nullable = false)
    private boolean requirePasswordChange;
    public boolean isRequirePasswordChange() { return requirePasswordChange; }
    public void setRequirePasswordChange(boolean requirePasswordChange) { this.requirePasswordChange = requirePasswordChange; }

    @Column(name = "RoleId", nullable = false)
    private int roleId;
    public int getRoleId() { return roleId; }
    public void setRoleId(int roleId) { this.roleId = roleId; }

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "RoleId", insertable = false, updatable = false)
    private Role role;
    public Role getRole() { return role; }
    public void setRole(Role role) { this.role = role; }

    @Column(name = "UserAreaCode", nullable = false)
    private String userAreaCode;
    public String getUserAreaCode() { return userAreaCode; }
    public void setUserAreaCode(String userAreaCode) { this.userAreaCode = userAreaCode; }

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "UserAreaCode", insertable = false, updatable = false)
    private UserArea userArea;
    public UserArea getUserArea() { return userArea; }
    public void setUserArea(UserArea userArea) { this.userArea = userArea; }

    @Column(name = "IsSystemAccount", nullable = false)
    private boolean systemAccount;
    public boolean isSystemAccount() { return systemAccount; }
    public void setSystemAccount(boolean systemAccount) { this.systemAccount = systemAccount; }

    @Column(name = "AccountVerifiedDate")
    private LocalDateTime accountVerifiedDate;
    public LocalDateTime getAccountVerifiedDate() { return accountVerifiedDate; }
    public void setAccountVerifiedDate(LocalDateTime accountVerifiedDate) { this.accountVerifiedDate = accountVerifiedDate; }

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime createDate;
    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }

    @Column(name = "CreatorId")
    private Integer creatorId;
    public Integer getCreatorId() { return creatorId; }
    public void setCreatorId(Integer creatorId) { this.creatorId = creatorId; }

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User creator;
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
    @Column(name = "UserAreaCode", nullable = false)
    private String userAreaCode;
    public String getUserAreaCode() { return userAreaCode; }
    public void setUserAreaCode(String userAreaCode) { this.userAreaCode = userAreaCode; }

    @Column(name = "Name", nullable = false)
    private String name;
    public String getName() { return name; }
    public void setName(String name) { this.name = name; }

    @OneToMany(mappedBy = "userArea", fetch = FetchType.LAZY)
    private List<User> users = new ArrayList<>();
    public List<User> getUsers() { return users; }
    public void setUsers(List<User> users) { this.users = users; }

    @OneToMany(mappedBy = "userArea", fetch = FetchType.LAZY)
    private List<PageAccessRule> pageAccessRules = new ArrayList<>();
    public List<PageAccessRule> getPageAccessRules() { return pageAccessRules; }
    public void setPageAccessRules(List<PageAccessRule> pageAccessRules) { this.pageAccessRules = pageAccessRules; }

    @OneToMany(mappedBy = "userArea", fetch = FetchType.LAZY)
    private List<PageDirectoryAccessRule> pageDirectoryAccessRules = new ArrayList<>();
    public List<PageDirectoryAccessRule> getPageDirectoryAccessRules() { return pageDirectoryAccessRules; }
    public void setPageDirectoryAccessRules(List<PageDirectoryAccessRule> pageDirectoryAccessRules) { this.pageDirectoryAccessRules = pageDirectoryAccessRules; }
}
```

FILE: GetAllActiveLocalesQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllActiveLocalesQuery {

    public static TypedQuery<Locale> getAllActiveLocales(EntityManager em) {
        String jpql = """
            SELECT l FROM Locale l WHERE l.active = true ORDER BY l.localeName
            """;
        return em.createQuery(jpql, Locale.class);
    }
}
```

FILE: getAllActiveLocales.jpql | JpqlQuery
```jpql
SELECT l FROM Locale l WHERE l.active = true ORDER BY l.localeName
```

FILE: GetUserMicroSummaryByUsernameQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserMicroSummaryByUsernameQuery {

    public static TypedQuery<User> getUserMicroSummaryByUsername(EntityManager em, String userAreaCode, String uniqueUsername) {
        String jpql = """
            SELECT u FROM User u WHERE u.userAreaCode = :userAreaCode AND u.uniqueUsername = :uniqueUsername
            """;
        TypedQuery<User> query = em.createQuery(jpql, User.class);
        query.setParameter("userAreaCode", userAreaCode);
        query.setParameter("uniqueUsername", uniqueUsername);
        return query;
    }
}
```

FILE: getUserMicroSummaryByUsername.jpql | JpqlQuery
```jpql
SELECT u FROM User u WHERE u.userAreaCode = :userAreaCode AND u.uniqueUsername = :uniqueUsername
```

FILE: GetUserMicroSummaryByEmailQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserMicroSummaryByEmailQuery {

    public static TypedQuery<User> getUserMicroSummaryByEmail(EntityManager em, String userAreaCode, String email) {
        String jpql = """
            SELECT u FROM User u WHERE u.userAreaCode = :userAreaCode AND u.email = :email
            """;
        TypedQuery<User> query = em.createQuery(jpql, User.class);
        query.setParameter("userAreaCode", userAreaCode);
        query.setParameter("email", email);
        return query;
    }
}
```

FILE: getUserMicroSummaryByEmail.jpql | JpqlQuery
```jpql
SELECT u FROM User u WHERE u.userAreaCode = :userAreaCode AND u.email = :email
```

FILE: GetUserSummaryByIdQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserSummaryByIdQuery {

    public static TypedQuery<User> getUserSummaryById(EntityManager em, int userId) {
        String jpql = """
            SELECT u FROM User u LEFT JOIN FETCH u.role LEFT JOIN FETCH u.creator WHERE u.userId = :userId
            """;
        TypedQuery<User> query = em.createQuery(jpql, User.class);
        query.setParameter("userId", userId);
        return query;
    }
}
```

FILE: getUserSummaryById.jpql | JpqlQuery
```jpql
SELECT u FROM User u LEFT JOIN FETCH u.role LEFT JOIN FETCH u.creator WHERE u.userId = :userId
```

FILE: GetUserForAuthenticationQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserForAuthenticationQuery {

    public static TypedQuery<User> getUserForAuthentication(EntityManager em, String userAreaCode, String uniqueUsername) {
        String jpql = """
            SELECT u FROM User u WHERE u.userAreaCode = :userAreaCode AND u.systemAccount = false AND u.deletedDate IS NULL AND u.deactivatedDate IS NULL AND u.uniqueUsername = :uniqueUsername
            """;
        TypedQuery<User> query = em.createQuery(jpql, User.class);
        query.setParameter("userAreaCode", userAreaCode);
        query.setParameter("uniqueUsername", uniqueUsername);
        query.setMaxResults(1);
        return query;
    }
}
```

FILE: getUserForAuthentication.jpql | JpqlQuery
```jpql
SELECT u FROM User u WHERE u.userAreaCode = :userAreaCode AND u.systemAccount = false AND u.deletedDate IS NULL AND u.deactivatedDate IS NULL AND u.uniqueUsername = :uniqueUsername
```

FILE: GetPageDirectoryTreeQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageDirectoryTreeQuery {

    public static Query getPageDirectoryTree(EntityManager em) {
        String jpql = """
            SELECT d.creator, d, COUNT(p) FROM PageDirectory d LEFT JOIN d.pages p GROUP BY d, d.creator
            """;
        return em.createQuery(jpql);
    }
}
```

FILE: getPageDirectoryTree.jpql | JpqlQuery
```jpql
SELECT d.creator, d, COUNT(p) FROM PageDirectory d LEFT JOIN d.pages p GROUP BY d, d.creator
```

FILE: GetAllPageBlockTypeSummariesQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllPageBlockTypeSummariesQuery {

    public static TypedQuery<PageBlockType> getAllPageBlockTypeSummaries(EntityManager em) {
        String jpql = """
            SELECT DISTINCT b FROM PageBlockType b LEFT JOIN FETCH b.pageBlockTemplates WHERE b.archived = false ORDER BY b.name
            """;
        return em.createQuery(jpql, PageBlockType.class);
    }
}
```

FILE: getAllPageBlockTypeSummaries.jpql | JpqlQuery
```jpql
SELECT DISTINCT b FROM PageBlockType b LEFT JOIN FETCH b.pageBlockTemplates WHERE b.archived = false ORDER BY b.name
```

FILE: GetAllPageTemplateMicroSummariesQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllPageTemplateMicroSummariesQuery {

    public static TypedQuery<PageTemplate> getAllPageTemplateMicroSummaries(EntityManager em) {
        String jpql = """
            SELECT t FROM PageTemplate t WHERE t.archived = false ORDER BY t.fileName
            """;
        return em.createQuery(jpql, PageTemplate.class);
    }
}
```

FILE: getAllPageTemplateMicroSummaries.jpql | JpqlQuery
```jpql
SELECT t FROM PageTemplate t WHERE t.archived = false ORDER BY t.fileName
```

FILE: GetAllPageDirectoryRoutesQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllPageDirectoryRoutesQuery {

    public static TypedQuery<PageDirectory> getAllPageDirectoryRoutes(EntityManager em) {
        String jpql = """
            SELECT DISTINCT d FROM PageDirectory d LEFT JOIN FETCH d.accessRules LEFT JOIN FETCH d.pageDirectoryLocales
            """;
        return em.createQuery(jpql, PageDirectory.class);
    }
}
```

FILE: getAllPageDirectoryRoutes.jpql | JpqlQuery
```jpql
SELECT DISTINCT d FROM PageDirectory d LEFT JOIN FETCH d.accessRules LEFT JOIN FETCH d.pageDirectoryLocales
```

FILE: GetPageSummariesByIdRangeQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
import java.util.List;

public class GetPageSummariesByIdRangeQuery {

    public static TypedQuery<Page> getPageSummariesByIdRange(EntityManager em, short publishStatusQueryId, List<Integer> pageIds) {
        String jpql = """
            SELECT p FROM PagePublishStatusQuery q JOIN q.page p JOIN FETCH p.creator WHERE q.publishStatusQueryId = :publishStatusQueryId AND q.pageVersion.pageTemplate.archived = false AND p.pageId IN :pageIds
            """;
        TypedQuery<Page> query = em.createQuery(jpql, Page.class);
        query.setParameter("publishStatusQueryId", publishStatusQueryId);
        query.setParameter("pageIds", pageIds);
        return query;
    }
}
```

FILE: getPageSummariesByIdRange.jpql | JpqlQuery
```jpql
SELECT p FROM PagePublishStatusQuery q JOIN q.page p JOIN FETCH p.creator WHERE q.publishStatusQueryId = :publishStatusQueryId AND q.pageVersion.pageTemplate.archived = false AND p.pageId IN :pageIds
```

FILE: GetUpdatePageCommandByIdQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUpdatePageCommandByIdQuery {

    public static TypedQuery<Page> getUpdatePageCommandById(EntityManager em, int id) {
        String jpql = """
            SELECT DISTINCT p FROM Page p LEFT JOIN FETCH p.pageTags t LEFT JOIN FETCH t.tag WHERE p.pageId = :id
            """;
        TypedQuery<Page> query = em.createQuery(jpql, Page.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: getUpdatePageCommandById.jpql | JpqlQuery
```jpql
SELECT DISTINCT p FROM Page p LEFT JOIN FETCH p.pageTags t LEFT JOIN FETCH t.tag WHERE p.pageId = :id
```

FILE: GetInheritedPageDirectoryAccessRulesQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetInheritedPageDirectoryAccessRulesQuery {

    public static TypedQuery<PageDirectoryClosure> getInheritedPageDirectoryAccessRules(EntityManager em, int pageDirectoryId) {
        String jpql = """
            SELECT DISTINCT c FROM PageDirectoryClosure c JOIN FETCH c.ancestorPageDirectory a LEFT JOIN FETCH a.accessRules LEFT JOIN FETCH a.pageDirectoryPath WHERE c.descendantPageDirectoryId = :pageDirectoryId AND c.ancestorPageDirectoryId <> c.descendantPageDirectoryId AND EXISTS (SELECT r FROM PageDirectoryAccessRule r WHERE r.pageDirectoryId = c.ancestorPageDirectoryId) ORDER BY c.distance DESC
            """;
        TypedQuery<PageDirectoryClosure> query = em.createQuery(jpql, PageDirectoryClosure.class);
        query.setParameter("pageDirectoryId", pageDirectoryId);
        return query;
    }
}
```

FILE: getInheritedPageDirectoryAccessRules.jpql | JpqlQuery
```jpql
SELECT DISTINCT c FROM PageDirectoryClosure c JOIN FETCH c.ancestorPageDirectory a LEFT JOIN FETCH a.accessRules LEFT JOIN FETCH a.pageDirectoryPath WHERE c.descendantPageDirectoryId = :pageDirectoryId AND c.ancestorPageDirectoryId <> c.descendantPageDirectoryId AND EXISTS (SELECT r FROM PageDirectoryAccessRule r WHERE r.pageDirectoryId = c.ancestorPageDirectoryId) ORDER BY c.distance DESC
```

FILE: GetUserEmailByIdQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetUserEmailByIdQuery {

    public static Query getUserEmailById(EntityManager em, int userId) {
        String jpql = """
            SELECT u.email FROM User u WHERE u.userId = :userId
            """;
        Query query = em.createQuery(jpql);
        query.setParameter("userId", userId);
        return query;
    }
}
```

FILE: getUserEmailById.jpql | JpqlQuery
```jpql
SELECT u.email FROM User u WHERE u.userId = :userId
```

REPORT:

```json
{
  "model": "Claude, a large language model by Anthropic (exact version not stated by me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Scope: every table of the input is mapped as an entity (28 tables: EmailDomain, ImageAsset, ImageAssetGroup, ImageAssetGroupItem, ImageAssetTag, Locale, Page, PageAccessRule, PageBlockType, PageBlockTypeTemplate, PageDirectory, PageDirectoryAccessRule, PageDirectoryClosure, PageDirectoryLocale, PageDirectoryPath, PageGroup, PageGroupItem, PagePublishStatusQuery, PageTag, PageTemplate, PageTemplateRegion, PageVersion, PageVersionBlock, Permission, Role, RolePermission, Tag, User, UserArea).",
    "Not emitted as files: CofoundryDbContext and its DbSet properties, the *Map.cs configuration classes, and the helper extensions (CreateAuditableMappingHelper, UpdateAuditableMappingHelper, MapCofoundryContent, SettingMap, RewriteRuleMap). Their content is carried by the entity annotations; the persistence unit is built from the listed entity classes, and the ones the input only references (helpers, SettingMap, RewriteRuleMap, the initializer) were not given and are not translated.",
    "Only part of the data access is translated: 13 JPQL queries (getAllActiveLocales, getUserMicroSummaryByUsername, getUserMicroSummaryByEmail, getUserSummaryById, getUserForAuthentication, getPageDirectoryTree, getAllPageBlockTypeSummaries, getAllPageTemplateMicroSummaries, getAllPageDirectoryRoutes, getPageSummariesByIdRange, getUpdatePageCommandById, getInheritedPageDirectoryAccessRules, getUserEmailById). The other handlers' database queries (for example GetAllPageGroupSummaries, GetPageRouteLookup, GetPageRenderDetailsById, GetPageRenderSummaryById, GetPageVersionBlockRenderDetailsById, GetPageDetailsById, GetUpdateUserCommandById, the entity micro-summary range queries, the paged version summaries, and the role-code lookup) are not translated. No native SQL was written, so there are no SqlQuery files.",
    "Query naming: each query file is named <ClassName>Query.java with method camelCase of the handler query name without the suffix; each JPQL file is named after its method. Inline queries that have no query class (GetUserAsync, GetPagesAsync-style lookups) were named from their handler method.",
    "Query parameters are named as used in the handler's database query (uniqueUsername for the uniquified username, email for the normalized email, id for GetPatchableCommandByIdQuery.Id, pageIds for PageIds). Source query property names were not all visible, so these are inferred.",
    "getPageSummariesByIdRange takes a short publishStatusQueryId instead of the PublishStatusQuery.Latest constant, because the numeric value of that enum member is not in the input; the caller passes it.",
    "Single-result handlers (SingleOrDefault, FirstOrDefault) are translated to TypedQuery; the caller must handle NoResultException and NonUniqueResultException, as EF would return null or throw. getUserForAuthentication sets max results 1 to mirror FirstOrDefault.",
    "Queries that return a projection (getPageDirectoryTree, getUserEmailById) return jakarta.persistence.Query; results are Object[] rows or scalars, not mapped to the domain projection classes, which are not in the input.",
    "getPageDirectoryTree counts pages with a LEFT JOIN and GROUP BY instead of a correlated count subquery, for EclipseLink compatibility.",
    "Relationship handling: every foreign key is mapped twice, once as a writable basic column holding the id and once as a read-only ManyToOne with insertable=false, updatable=false. All associations are LAZY. Inverse collections are OneToMany(mappedBy) and are not loaded unless fetched.",
    "Composite keys use @IdClass with a nested public static Key class that has equals and hashCode, because EclipseLink needs an id class. Single-column integer keys use IDENTITY, because EF ValueGeneratedOnAdd is the default; composite keys carry no generation (ValueGeneratedNever).",
    "PageDirectoryPath uses a shared primary key with @PrimaryKeyJoinColumn to PageDirectory (one-to-one).",
    "Table User is quoted as \"User\" because USER is a reserved word in T-SQL; the session uses QUOTED_IDENTIFIER on, so the quotes are valid.",
    "Schema: every @Table uses schema = \"{{schema}}\" as required. Database triggers named in HasTrigger (Cofoundry.*_CascadeDelete) are not represented, because JPA has no trigger mapping; they remain in the database and are not touched.",
    "Column names follow the EF column names: property names, except ImageAsset.DefaultAnchorLocation -> ImageCropAnchorLocationId and PageGroup.ParentGroupId -> ParentPageGroupId. The audit columns CreatorId and UpdaterId are assumed to reference User.UserId, and CreateDate/UpdateDate are assumed to be named as the properties, because the audit helper mappings were not given.",
    "Dates are java.time.LocalDateTime (datetime2). The server and the process run in UTC and no conversion is done, so values are assumed to be UTC as IsUtc() intends.",
    "Strings: char(n) columns (VerificationToken, UserAreaCode, RoleCode, PermissionCode, EntityDefinitionCode, and the char(3)/char(6) keys) are mapped as String and may come back padded with spaces as SQL Server char values do. Unicode-default strings map to nvarchar by EF; IsUnicode(false) strings (CustomEntityDefinitionCode, PublishStatusCode in Page) are bound as nvarchar, which may give implicit conversion and lost index seeks but the same result under SQL_Latin1_General_CP1_CI_AS.",
    "nvarchar(max) columns (Description, Password, SecurityStamp, FullUrlPath, SerializedData, OpenGraphDescription) are mapped as plain String without @Lob, which the SQL Server driver reads directly.",
    "Boolean properties use isX getters (for example isActive, isArchived) and are referenced in JPQL by their field names (active, archived).",
    "The class-level comparisons in JPQL compare booleans with literals true and false, which EclipseLink translates to bit comparisons on SQL Server.",
    "getUserForAuthentication, getUserSummaryById, getUpdatePageCommandById and getInheritedPageDirectoryAccessRules use fetch joins; getInheritedPageDirectoryAccessRules and getUpdatePageCommandById use DISTINCT because collection fetches duplicate root rows.",
    "Ordering of ties is not defined in either EF or the JPQL, so result order for equal sort keys may differ.",
    "An empty pageIds list gives an IN with no values, which EclipseLink may reject; EF returns no rows for an empty Contains. The caller must avoid calling getPageSummariesByIdRange with an empty list.",
    "Non-mapped members (methods such as IsCustomEntityTemplate, IsAnonymousRole, IsSuperAdminRole, IsEnabled, CanSignIn, GetUniqueCode, GetId, GetVersionBlockId) and EF-only attributes ([Obsolete]) are not translated; [Obsolete] members are translated as plain mapped members.",
    "Input defects noted, not carried over: GetPageRegionDetailsByPageVersionIdQueryHandler.GetRegionsAsync returns an undefined variable and has no query; GetPageRenderDetailsByIdQueryHandler uses an undefined queryResult; GetPageVersionBlockRenderDetailsByIdQueryHandler.GetCustomTemplate always returns null; PageDirectoryLocale.PageDirectory and ImageAsset.Updater use nameof(Creator) in their exceptions; PageDirectoryAccessRule/PageDirectoryLocale navigation names are as in the input.",
    "The JPQL text exists twice: inside each Java query class as a text block and as the .jpql file. The two copies are identical, and the Java code does not read the file."
  ]
}
```