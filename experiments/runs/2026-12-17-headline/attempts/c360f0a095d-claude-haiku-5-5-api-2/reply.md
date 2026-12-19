FILE: EmailDomain.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import java.time.LocalDateTime;
import java.util.HashSet;
import java.util.Set;

@Entity
@Table(name = "EmailDomain", schema = "{{schema}}")
public class EmailDomain {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int emailDomainId;

    private String name;
    private byte[] nameHash;
    private LocalDateTime createDate;

    @OneToMany(mappedBy = "emailDomain")
    private Set<User> users = new HashSet<>();

    public int getEmailDomainId() { return emailDomainId; } public void setEmailDomainId(int emailDomainId) { this.emailDomainId = emailDomainId; }
    public String getName() { return name; } public void setName(String name) { this.name = name; }
    public byte[] getNameHash() { return nameHash; } public void setNameHash(byte[] nameHash) { this.nameHash = nameHash; }
    public LocalDateTime getCreateDate() { return createDate; } public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
    public Set<User> getUsers() { return users; } public void setUsers(Set<User> users) { this.users = users; }
}
```

FILE: ImageAsset.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import java.time.LocalDateTime;
import java.util.HashSet;
import java.util.Set;

@Entity
@Table(name = "ImageAsset", schema = "{{schema}}")
public class ImageAsset {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int imageAssetId;

    private String fileName;
    private String fileNameOnDisk;
    private String fileExtension;
    private String verificationToken;
    private int widthInPixels;
    private int heightInPixels;

    @Column(name = "ImageCropAnchorLocationId")
    private Integer defaultAnchorLocation;

    private String title;
    private long fileSizeInBytes;
    private LocalDateTime fileUpdateDate;
    private LocalDateTime createDate;

    @Column(name = "CreatorId", insertable = false, updatable = false)
    private int creatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId")
    private User creator;

    private LocalDateTime updateDate;

    @Column(name = "UpdaterId", insertable = false, updatable = false)
    private int updaterId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "UpdaterId")
    private User updater;

    @OneToMany(mappedBy = "imageAsset")
    private Set<ImageAssetGroupItem> imageAssetGroupItems = new HashSet<>();

    @OneToMany(mappedBy = "imageAsset")
    private Set<ImageAssetTag> imageAssetTags = new HashSet<>();

    public int getImageAssetId() { return imageAssetId; } public void setImageAssetId(int imageAssetId) { this.imageAssetId = imageAssetId; }
    public String getFileName() { return fileName; } public void setFileName(String fileName) { this.fileName = fileName; }
    public String getFileNameOnDisk() { return fileNameOnDisk; } public void setFileNameOnDisk(String fileNameOnDisk) { this.fileNameOnDisk = fileNameOnDisk; }
    public String getFileExtension() { return fileExtension; } public void setFileExtension(String fileExtension) { this.fileExtension = fileExtension; }
    public String getVerificationToken() { return verificationToken; } public void setVerificationToken(String verificationToken) { this.verificationToken = verificationToken; }
    public int getWidthInPixels() { return widthInPixels; } public void setWidthInPixels(int widthInPixels) { this.widthInPixels = widthInPixels; }
    public int getHeightInPixels() { return heightInPixels; } public void setHeightInPixels(int heightInPixels) { this.heightInPixels = heightInPixels; }
    public Integer getDefaultAnchorLocation() { return defaultAnchorLocation; } public void setDefaultAnchorLocation(Integer defaultAnchorLocation) { this.defaultAnchorLocation = defaultAnchorLocation; }
    public String getTitle() { return title; } public void setTitle(String title) { this.title = title; }
    public long getFileSizeInBytes() { return fileSizeInBytes; } public void setFileSizeInBytes(long fileSizeInBytes) { this.fileSizeInBytes = fileSizeInBytes; }
    public LocalDateTime getFileUpdateDate() { return fileUpdateDate; } public void setFileUpdateDate(LocalDateTime fileUpdateDate) { this.fileUpdateDate = fileUpdateDate; }
    public LocalDateTime getCreateDate() { return createDate; } public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
    public int getCreatorId() { return creatorId; } public void setCreatorId(int creatorId) { this.creatorId = creatorId; }
    public User getCreator() { return creator; } public void setCreator(User creator) { this.creator = creator; }
    public LocalDateTime getUpdateDate() { return updateDate; } public void setUpdateDate(LocalDateTime updateDate) { this.updateDate = updateDate; }
    public int getUpdaterId() { return updaterId; } public void setUpdaterId(int updaterId) { this.updaterId = updaterId; }
    public User getUpdater() { return updater; } public void setUpdater(User updater) { this.updater = updater; }
    public Set<ImageAssetGroupItem> getImageAssetGroupItems() { return imageAssetGroupItems; } public void setImageAssetGroupItems(Set<ImageAssetGroupItem> imageAssetGroupItems) { this.imageAssetGroupItems = imageAssetGroupItems; }
    public Set<ImageAssetTag> getImageAssetTags() { return imageAssetTags; } public void setImageAssetTags(Set<ImageAssetTag> imageAssetTags) { this.imageAssetTags = imageAssetTags; }
}
```

FILE: ImageAssetGroup.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import java.time.LocalDateTime;
import java.util.HashSet;
import java.util.Set;

@Entity
@Table(name = "ImageAssetGroup", schema = "{{schema}}")
public class ImageAssetGroup {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int imageAssetGroupId;

    private String groupName;

    @Column(name = "ParentImageAssetGroupId", insertable = false, updatable = false)
    private Integer parentImageAssetGroupId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "ParentImageAssetGroupId")
    private ImageAssetGroup parentImageAssetGroup;

    private LocalDateTime createDate;

    @Column(name = "CreatorId", insertable = false, updatable = false)
    private int creatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId")
    private User creator;

    @OneToMany(mappedBy = "imageAssetGroup")
    private Set<ImageAssetGroupItem> imageAssetGroupItems = new HashSet<>();

    @OneToMany(mappedBy = "parentImageAssetGroup")
    private Set<ImageAssetGroup> childImageAssetGroups = new HashSet<>();

    public int getImageAssetGroupId() { return imageAssetGroupId; } public void setImageAssetGroupId(int imageAssetGroupId) { this.imageAssetGroupId = imageAssetGroupId; }
    public String getGroupName() { return groupName; } public void setGroupName(String groupName) { this.groupName = groupName; }
    public Integer getParentImageAssetGroupId() { return parentImageAssetGroupId; } public void setParentImageAssetGroupId(Integer parentImageAssetGroupId) { this.parentImageAssetGroupId = parentImageAssetGroupId; }
    public ImageAssetGroup getParentImageAssetGroup() { return parentImageAssetGroup; } public void setParentImageAssetGroup(ImageAssetGroup parentImageAssetGroup) { this.parentImageAssetGroup = parentImageAssetGroup; }
    public LocalDateTime getCreateDate() { return createDate; } public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
    public int getCreatorId() { return creatorId; } public void setCreatorId(int creatorId) { this.creatorId = creatorId; }
    public User getCreator() { return creator; } public void setCreator(User creator) { this.creator = creator; }
    public Set<ImageAssetGroupItem> getImageAssetGroupItems() { return imageAssetGroupItems; } public void setImageAssetGroupItems(Set<ImageAssetGroupItem> imageAssetGroupItems) { this.imageAssetGroupItems = imageAssetGroupItems; }
    public Set<ImageAssetGroup> getChildImageAssetGroups() { return childImageAssetGroups; } public void setChildImageAssetGroups(Set<ImageAssetGroup> childImageAssetGroups) { this.childImageAssetGroups = childImageAssetGroups; }
}
```

FILE: ImageAssetGroupItem.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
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
@IdClass(ImageAssetGroupItem.Pk.class)
public class ImageAssetGroupItem {

    @Id
    private int imageAssetId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "ImageAssetId", insertable = false, updatable = false)
    private ImageAsset imageAsset;

    @Id
    private int imageAssetGroupId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "ImageAssetGroupId", insertable = false, updatable = false)
    private ImageAssetGroup imageAssetGroup;

    private int ordering;
    private LocalDateTime createDate;

    @Column(name = "CreatorId", insertable = false, updatable = false)
    private int creatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId")
    private User creator;

    public static class Pk implements Serializable {
        private int imageAssetId;
        private int imageAssetGroupId;
        public Pk() { }
        public Pk(int imageAssetId, int imageAssetGroupId) { this.imageAssetId = imageAssetId; this.imageAssetGroupId = imageAssetGroupId; }
        @Override public boolean equals(Object o) { return o instanceof Pk p && p.imageAssetId == imageAssetId && p.imageAssetGroupId == imageAssetGroupId; }
        @Override public int hashCode() { return Objects.hash(imageAssetId, imageAssetGroupId); }
    }

    public int getImageAssetId() { return imageAssetId; } public void setImageAssetId(int imageAssetId) { this.imageAssetId = imageAssetId; }
    public ImageAsset getImageAsset() { return imageAsset; } public void setImageAsset(ImageAsset imageAsset) { this.imageAsset = imageAsset; }
    public int getImageAssetGroupId() { return imageAssetGroupId; } public void setImageAssetGroupId(int imageAssetGroupId) { this.imageAssetGroupId = imageAssetGroupId; }
    public ImageAssetGroup getImageAssetGroup() { return imageAssetGroup; } public void setImageAssetGroup(ImageAssetGroup imageAssetGroup) { this.imageAssetGroup = imageAssetGroup; }
    public int getOrdering() { return ordering; } public void setOrdering(int ordering) { this.ordering = ordering; }
    public LocalDateTime getCreateDate() { return createDate; } public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
    public int getCreatorId() { return creatorId; } public void setCreatorId(int creatorId) { this.creatorId = creatorId; }
    public User getCreator() { return creator; } public void setCreator(User creator) { this.creator = creator; }
}
```

FILE: ImageAssetTag.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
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
@IdClass(ImageAssetTag.Pk.class)
public class ImageAssetTag {

    @Id
    private int imageAssetId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "ImageAssetId", insertable = false, updatable = false)
    private ImageAsset imageAsset;

    @Id
    private int tagId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "TagId", insertable = false, updatable = false)
    private Tag tag;

    private LocalDateTime createDate;

    @Column(name = "CreatorId", insertable = false, updatable = false)
    private int creatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId")
    private User creator;

    public static class Pk implements Serializable {
        private int imageAssetId;
        private int tagId;
        public Pk() { }
        public Pk(int imageAssetId, int tagId) { this.imageAssetId = imageAssetId; this.tagId = tagId; }
        @Override public boolean equals(Object o) { return o instanceof Pk p && p.imageAssetId == imageAssetId && p.tagId == tagId; }
        @Override public int hashCode() { return Objects.hash(imageAssetId, tagId); }
    }

    public int getImageAssetId() { return imageAssetId; } public void setImageAssetId(int imageAssetId) { this.imageAssetId = imageAssetId; }
    public ImageAsset getImageAsset() { return imageAsset; } public void setImageAsset(ImageAsset imageAsset) { this.imageAsset = imageAsset; }
    public int getTagId() { return tagId; } public void setTagId(int tagId) { this.tagId = tagId; }
    public Tag getTag() { return tag; } public void setTag(Tag tag) { this.tag = tag; }
    public LocalDateTime getCreateDate() { return createDate; } public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
    public int getCreatorId() { return creatorId; } public void setCreatorId(int creatorId) { this.creatorId = creatorId; }
    public User getCreator() { return creator; } public void setCreator(User creator) { this.creator = creator; }
}
```

FILE: Locale.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import java.util.HashSet;
import java.util.Set;

@Entity
@Table(name = "Locale", schema = "{{schema}}")
public class Locale {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int localeId;

    @Column(name = "ParentLocaleId", insertable = false, updatable = false)
    private Integer parentLocaleId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "ParentLocaleId")
    private Locale parentLocale;

    private String IETFLanguageTag;
    private String localeName;
    private boolean isActive;

    @OneToMany(mappedBy = "parentLocale")
    private Set<Locale> childLocales = new HashSet<>();

    public int getLocaleId() { return localeId; } public void setLocaleId(int localeId) { this.localeId = localeId; }
    public Integer getParentLocaleId() { return parentLocaleId; } public void setParentLocaleId(Integer parentLocaleId) { this.parentLocaleId = parentLocaleId; }
    public Locale getParentLocale() { return parentLocale; } public void setParentLocale(Locale parentLocale) { this.parentLocale = parentLocale; }
    public String getIETFLanguageTag() { return IETFLanguageTag; } public void setIETFLanguageTag(String IETFLanguageTag) { this.IETFLanguageTag = IETFLanguageTag; }
    public String getLocaleName() { return localeName; } public void setLocaleName(String localeName) { this.localeName = localeName; }
    public boolean getIsActive() { return isActive; } public void setIsActive(boolean isActive) { this.isActive = isActive; }
    public Set<Locale> getChildLocales() { return childLocales; } public void setChildLocales(Set<Locale> childLocales) { this.childLocales = childLocales; }
}
```

FILE: Page.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import java.time.LocalDateTime;
import java.util.HashSet;
import java.util.Set;

@Entity
@Table(name = "Page", schema = "{{schema}}")
public class Page {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int pageId;

    @Column(name = "PageDirectoryId", insertable = false, updatable = false)
    private int pageDirectoryId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageDirectoryId")
    private PageDirectory pageDirectory;

    @Column(name = "LocaleId", insertable = false, updatable = false)
    private Integer localeId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "LocaleId")
    private Locale locale;

    private String urlPath;
    private int pageTypeId;
    private String customEntityDefinitionCode;
    private String publishStatusCode;
    private LocalDateTime publishDate;
    private LocalDateTime lastPublishDate;
    private int accessRuleViolationActionId;

    @Column(name = "UserAreaCodeForSignInRedirect", insertable = false, updatable = false)
    private String userAreaCodeForSignInRedirect;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "UserAreaCodeForSignInRedirect")
    private UserArea userAreaForSignInRedirect;

    private LocalDateTime createDate;

    @Column(name = "CreatorId", insertable = false, updatable = false)
    private int creatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId")
    private User creator;

    @OneToMany(mappedBy = "page")
    private Set<PageGroupItem> pageGroupItems = new HashSet<>();

    @OneToMany(mappedBy = "page")
    private Set<PageTag> pageTags = new HashSet<>();

    @OneToMany(mappedBy = "page")
    private Set<PageVersion> pageVersions = new HashSet<>();

    @OneToMany(mappedBy = "page")
    private Set<PagePublishStatusQuery> pagePublishStatusQueries = new HashSet<>();

    @OneToMany(mappedBy = "page")
    private Set<PageAccessRule> accessRules = new HashSet<>();

    public int getPageId() { return pageId; } public void setPageId(int pageId) { this.pageId = pageId; }
    public int getPageDirectoryId() { return pageDirectoryId; } public void setPageDirectoryId(int pageDirectoryId) { this.pageDirectoryId = pageDirectoryId; }
    public PageDirectory getPageDirectory() { return pageDirectory; } public void setPageDirectory(PageDirectory pageDirectory) { this.pageDirectory = pageDirectory; }
    public Integer getLocaleId() { return localeId; } public void setLocaleId(Integer localeId) { this.localeId = localeId; }
    public Locale getLocale() { return locale; } public void setLocale(Locale locale) { this.locale = locale; }
    public String getUrlPath() { return urlPath; } public void setUrlPath(String urlPath) { this.urlPath = urlPath; }
    public int getPageTypeId() { return pageTypeId; } public void setPageTypeId(int pageTypeId) { this.pageTypeId = pageTypeId; }
    public String getCustomEntityDefinitionCode() { return customEntityDefinitionCode; } public void setCustomEntityDefinitionCode(String customEntityDefinitionCode) { this.customEntityDefinitionCode = customEntityDefinitionCode; }
    public String getPublishStatusCode() { return publishStatusCode; } public void setPublishStatusCode(String publishStatusCode) { this.publishStatusCode = publishStatusCode; }
    public LocalDateTime getPublishDate() { return publishDate; } public void setPublishDate(LocalDateTime publishDate) { this.publishDate = publishDate; }
    public LocalDateTime getLastPublishDate() { return lastPublishDate; } public void setLastPublishDate(LocalDateTime lastPublishDate) { this.lastPublishDate = lastPublishDate; }
    public int getAccessRuleViolationActionId() { return accessRuleViolationActionId; } public void setAccessRuleViolationActionId(int accessRuleViolationActionId) { this.accessRuleViolationActionId = accessRuleViolationActionId; }
    public String getUserAreaCodeForSignInRedirect() { return userAreaCodeForSignInRedirect; } public void setUserAreaCodeForSignInRedirect(String userAreaCodeForSignInRedirect) { this.userAreaCodeForSignInRedirect = userAreaCodeForSignInRedirect; }
    public UserArea getUserAreaForSignInRedirect() { return userAreaForSignInRedirect; } public void setUserAreaForSignInRedirect(UserArea userAreaForSignInRedirect) { this.userAreaForSignInRedirect = userAreaForSignInRedirect; }
    public LocalDateTime getCreateDate() { return createDate; } public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
    public int getCreatorId() { return creatorId; } public void setCreatorId(int creatorId) { this.creatorId = creatorId; }
    public User getCreator() { return creator; } public void setCreator(User creator) { this.creator = creator; }
    public Set<PageGroupItem> getPageGroupItems() { return pageGroupItems; } public void setPageGroupItems(Set<PageGroupItem> pageGroupItems) { this.pageGroupItems = pageGroupItems; }
    public Set<PageTag> getPageTags() { return pageTags; } public void setPageTags(Set<PageTag> pageTags) { this.pageTags = pageTags; }
    public Set<PageVersion> getPageVersions() { return pageVersions; } public void setPageVersions(Set<PageVersion> pageVersions) { this.pageVersions = pageVersions; }
    public Set<PagePublishStatusQuery> getPagePublishStatusQueries() { return pagePublishStatusQueries; } public void setPagePublishStatusQueries(Set<PagePublishStatusQuery> pagePublishStatusQueries) { this.pagePublishStatusQueries = pagePublishStatusQueries; }
    public Set<PageAccessRule> getAccessRules() { return accessRules; } public void setAccessRules(Set<PageAccessRule> accessRules) { this.accessRules = accessRules; }
}
```

FILE: PageAccessRule.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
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
    private int pageAccessRuleId;

    @Column(name = "PageId", insertable = false, updatable = false)
    private int pageId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageId")
    private Page page;

    @Column(name = "UserAreaCode", insertable = false, updatable = false)
    private String userAreaCode;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "UserAreaCode")
    private UserArea userArea;

    @Column(name = "RoleId", insertable = false, updatable = false)
    private Integer roleId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "RoleId")
    private Role role;

    private LocalDateTime createDate;

    @Column(name = "CreatorId", insertable = false, updatable = false)
    private int creatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId")
    private User creator;

    public int getPageAccessRuleId() { return pageAccessRuleId; } public void setPageAccessRuleId(int pageAccessRuleId) { this.pageAccessRuleId = pageAccessRuleId; }
    public int getPageId() { return pageId; } public void setPageId(int pageId) { this.pageId = pageId; }
    public Page getPage() { return page; } public void setPage(Page page) { this.page = page; }
    public String getUserAreaCode() { return userAreaCode; } public void setUserAreaCode(String userAreaCode) { this.userAreaCode = userAreaCode; }
    public UserArea getUserArea() { return userArea; } public void setUserArea(UserArea userArea) { this.userArea = userArea; }
    public Integer getRoleId() { return roleId; } public void setRoleId(Integer roleId) { this.roleId = roleId; }
    public Role getRole() { return role; } public void setRole(Role role) { this.role = role; }
    public LocalDateTime getCreateDate() { return createDate; } public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
    public int getCreatorId() { return creatorId; } public void setCreatorId(int creatorId) { this.creatorId = creatorId; }
    public User getCreator() { return creator; } public void setCreator(User creator) { this.creator = creator; }
}
```

FILE: PageBlockType.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import java.time.LocalDateTime;
import java.util.HashSet;
import java.util.Set;

@Entity
@Table(name = "PageBlockType", schema = "{{schema}}")
public class PageBlockType {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int pageBlockTypeId;

    private String name;
    private String description;
    private String fileName;
    private boolean isArchived;
    private LocalDateTime createDate;
    private LocalDateTime updateDate;

    @OneToMany(mappedBy = "pageBlockType")
    private Set<PageBlockTypeTemplate> pageBlockTemplates = new HashSet<>();

    @OneToMany(mappedBy = "pageBlockType")
    private Set<PageVersionBlock> pageVersionBlocks = new HashSet<>();

    public int getPageBlockTypeId() { return pageBlockTypeId; } public void setPageBlockTypeId(int pageBlockTypeId) { this.pageBlockTypeId = pageBlockTypeId; }
    public String getName() { return name; } public void setName(String name) { this.name = name; }
    public String getDescription() { return description; } public void setDescription(String description) { this.description = description; }
    public String getFileName() { return fileName; } public void setFileName(String fileName) { this.fileName = fileName; }
    public boolean getIsArchived() { return isArchived; } public void setIsArchived(boolean isArchived) { this.isArchived = isArchived; }
    public LocalDateTime getCreateDate() { return createDate; } public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
    public LocalDateTime getUpdateDate() { return updateDate; } public void setUpdateDate(LocalDateTime updateDate) { this.updateDate = updateDate; }
    public Set<PageBlockTypeTemplate> getPageBlockTemplates() { return pageBlockTemplates; } public void setPageBlockTemplates(Set<PageBlockTypeTemplate> pageBlockTemplates) { this.pageBlockTemplates = pageBlockTemplates; }
    public Set<PageVersionBlock> getPageVersionBlocks() { return pageVersionBlocks; } public void setPageVersionBlocks(Set<PageVersionBlock> pageVersionBlocks) { this.pageVersionBlocks = pageVersionBlocks; }
}
```

FILE: PageBlockTypeTemplate.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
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
    private int pageBlockTypeTemplateId;

    @Column(name = "PageBlockTypeId", insertable = false, updatable = false)
    private int pageBlockTypeId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageBlockTypeId")
    private PageBlockType pageBlockType;

    private String name;
    private String description;
    private String fileName;
    private LocalDateTime createDate;

    public int getPageBlockTypeTemplateId() { return pageBlockTypeTemplateId; } public void setPageBlockTypeTemplateId(int pageBlockTypeTemplateId) { this.pageBlockTypeTemplateId = pageBlockTypeTemplateId; }
    public int getPageBlockTypeId() { return pageBlockTypeId; } public void setPageBlockTypeId(int pageBlockTypeId) { this.pageBlockTypeId = pageBlockTypeId; }
    public PageBlockType getPageBlockType() { return pageBlockType; } public void setPageBlockType(PageBlockType pageBlockType) { this.pageBlockType = pageBlockType; }
    public String getName() { return name; } public void setName(String name) { this.name = name; }
    public String getDescription() { return description; } public void setDescription(String description) { this.description = description; }
    public String getFileName() { return fileName; } public void setFileName(String fileName) { this.fileName = fileName; }
    public LocalDateTime getCreateDate() { return createDate; } public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
}
```

FILE: PageDirectory.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.OneToMany;
import jakarta.persistence.OneToOne;
import jakarta.persistence.Table;
import java.time.LocalDateTime;
import java.util.HashSet;
import java.util.Set;

@Entity
@Table(name = "PageDirectory", schema = "{{schema}}")
public class PageDirectory {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int pageDirectoryId;

    @Column(name = "ParentPageDirectoryId", insertable = false, updatable = false)
    private Integer parentPageDirectoryId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "ParentPageDirectoryId")
    private PageDirectory parentPageDirectory;

    private String name;
    private String urlPath;
    private int accessRuleViolationActionId;

    @Column(name = "UserAreaCodeForSignInRedirect", insertable = false, updatable = false)
    private String userAreaCodeForSignInRedirect;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "UserAreaCodeForSignInRedirect")
    private UserArea userAreaForSignInRedirect;

    private LocalDateTime createDate;

    @Column(name = "CreatorId", insertable = false, updatable = false)
    private int creatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId")
    private User creator;

    @OneToMany(mappedBy = "pageDirectory")
    private Set<Page> pages = new HashSet<>();

    @OneToMany(mappedBy = "parentPageDirectory")
    private Set<PageDirectory> childPageDirectories = new HashSet<>();

    @OneToMany(mappedBy = "pageDirectory")
    private Set<PageDirectoryLocale> pageDirectoryLocales = new HashSet<>();

    @OneToMany(mappedBy = "pageDirectory")
    private Set<PageDirectoryAccessRule> accessRules = new HashSet<>();

    @OneToMany(mappedBy = "descendantPageDirectory")
    private Set<PageDirectoryClosure> ancestorPageDirectories = new HashSet<>();

    @OneToMany(mappedBy = "ancestorPageDirectory")
    private Set<PageDirectoryClosure> descendantPageDirectories = new HashSet<>();

    @OneToOne(mappedBy = "pageDirectory", fetch = FetchType.LAZY)
    private PageDirectoryPath pageDirectoryPath;

    public int getPageDirectoryId() { return pageDirectoryId; } public void setPageDirectoryId(int pageDirectoryId) { this.pageDirectoryId = pageDirectoryId; }
    public Integer getParentPageDirectoryId() { return parentPageDirectoryId; } public void setParentPageDirectoryId(Integer parentPageDirectoryId) { this.parentPageDirectoryId = parentPageDirectoryId; }
    public PageDirectory getParentPageDirectory() { return parentPageDirectory; } public void setParentPageDirectory(PageDirectory parentPageDirectory) { this.parentPageDirectory = parentPageDirectory; }
    public String getName() { return name; } public void setName(String name) { this.name = name; }
    public String getUrlPath() { return urlPath; } public void setUrlPath(String urlPath) { this.urlPath = urlPath; }
    public int getAccessRuleViolationActionId() { return accessRuleViolationActionId; } public void setAccessRuleViolationActionId(int accessRuleViolationActionId) { this.accessRuleViolationActionId = accessRuleViolationActionId; }
    public String getUserAreaCodeForSignInRedirect() { return userAreaCodeForSignInRedirect; } public void setUserAreaCodeForSignInRedirect(String userAreaCodeForSignInRedirect) { this.userAreaCodeForSignInRedirect = userAreaCodeForSignInRedirect; }
    public UserArea getUserAreaForSignInRedirect() { return userAreaForSignInRedirect; } public void setUserAreaForSignInRedirect(UserArea userAreaForSignInRedirect) { this.userAreaForSignInRedirect = userAreaForSignInRedirect; }
    public LocalDateTime getCreateDate() { return createDate; } public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
    public int getCreatorId() { return creatorId; } public void setCreatorId(int creatorId) { this.creatorId = creatorId; }
    public User getCreator() { return creator; } public void setCreator(User creator) { this.creator = creator; }
    public Set<Page> getPages() { return pages; } public void setPages(Set<Page> pages) { this.pages = pages; }
    public Set<PageDirectory> getChildPageDirectories() { return childPageDirectories; } public void setChildPageDirectories(Set<PageDirectory> childPageDirectories) { this.childPageDirectories = childPageDirectories; }
    public Set<PageDirectoryLocale> getPageDirectoryLocales() { return pageDirectoryLocales; } public void setPageDirectoryLocales(Set<PageDirectoryLocale> pageDirectoryLocales) { this.pageDirectoryLocales = pageDirectoryLocales; }
    public Set<PageDirectoryAccessRule> getAccessRules() { return accessRules; } public void setAccessRules(Set<PageDirectoryAccessRule> accessRules) { this.accessRules = accessRules; }
    public Set<PageDirectoryClosure> getAncestorPageDirectories() { return ancestorPageDirectories; } public void setAncestorPageDirectories(Set<PageDirectoryClosure> ancestorPageDirectories) { this.ancestorPageDirectories = ancestorPageDirectories; }
    public Set<PageDirectoryClosure> getDescendantPageDirectories() { return descendantPageDirectories; } public void setDescendantPageDirectories(Set<PageDirectoryClosure> descendantPageDirectories) { this.descendantPageDirectories = descendantPageDirectories; }
    public PageDirectoryPath getPageDirectoryPath() { return pageDirectoryPath; } public void setPageDirectoryPath(PageDirectoryPath pageDirectoryPath) { this.pageDirectoryPath = pageDirectoryPath; }
}
```

FILE: PageDirectoryAccessRule.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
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
    private int pageDirectoryAccessRuleId;

    @Column(name = "PageDirectoryId", insertable = false, updatable = false)
    private int pageDirectoryId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageDirectoryId")
    private PageDirectory pageDirectory;

    @Column(name = "UserAreaCode", insertable = false, updatable = false)
    private String userAreaCode;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "UserAreaCode")
    private UserArea userArea;

    @Column(name = "RoleId", insertable = false, updatable = false)
    private Integer roleId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "RoleId")
    private Role role;

    private LocalDateTime createDate;

    @Column(name = "CreatorId", insertable = false, updatable = false)
    private int creatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId")
    private User creator;

    public int getPageDirectoryAccessRuleId() { return pageDirectoryAccessRuleId; } public void setPageDirectoryAccessRuleId(int pageDirectoryAccessRuleId) { this.pageDirectoryAccessRuleId = pageDirectoryAccessRuleId; }
    public int getPageDirectoryId() { return pageDirectoryId; } public void setPageDirectoryId(int pageDirectoryId) { this.pageDirectoryId = pageDirectoryId; }
    public PageDirectory getPageDirectory() { return pageDirectory; } public void setPageDirectory(PageDirectory pageDirectory) { this.pageDirectory = pageDirectory; }
    public String getUserAreaCode() { return userAreaCode; } public void setUserAreaCode(String userAreaCode) { this.userAreaCode = userAreaCode; }
    public UserArea getUserArea() { return userArea; } public void setUserArea(UserArea userArea) { this.userArea = userArea; }
    public Integer getRoleId() { return roleId; } public void setRoleId(Integer roleId) { this.roleId = roleId; }
    public Role getRole() { return role; } public void setRole(Role role) { this.role = role; }
    public LocalDateTime getCreateDate() { return createDate; } public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
    public int getCreatorId() { return creatorId; } public void setCreatorId(int creatorId) { this.creatorId = creatorId; }
    public User getCreator() { return creator; } public void setCreator(User creator) { this.creator = creator; }
}
```

FILE: PageDirectoryClosure.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;
import java.io.Serializable;
import java.util.Objects;

@Entity
@Table(name = "PageDirectoryClosure", schema = "{{schema}}")
@IdClass(PageDirectoryClosure.Pk.class)
public class PageDirectoryClosure {

    @Id
    private int ancestorPageDirectoryId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "AncestorPageDirectoryId", insertable = false, updatable = false)
    private PageDirectory ancestorPageDirectory;

    @Id
    private int descendantPageDirectoryId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "DescendantPageDirectoryId", insertable = false, updatable = false)
    private PageDirectory descendantPageDirectory;

    private int distance;

    public static class Pk implements Serializable {
        private int ancestorPageDirectoryId;
        private int descendantPageDirectoryId;
        public Pk() { }
        public Pk(int ancestorPageDirectoryId, int descendantPageDirectoryId) { this.ancestorPageDirectoryId = ancestorPageDirectoryId; this.descendantPageDirectoryId = descendantPageDirectoryId; }
        @Override public boolean equals(Object o) { return o instanceof Pk p && p.ancestorPageDirectoryId == ancestorPageDirectoryId && p.descendantPageDirectoryId == descendantPageDirectoryId; }
        @Override public int hashCode() { return Objects.hash(ancestorPageDirectoryId, descendantPageDirectoryId); }
    }

    public int getAncestorPageDirectoryId() { return ancestorPageDirectoryId; } public void setAncestorPageDirectoryId(int ancestorPageDirectoryId) { this.ancestorPageDirectoryId = ancestorPageDirectoryId; }
    public PageDirectory getAncestorPageDirectory() { return ancestorPageDirectory; } public void setAncestorPageDirectory(PageDirectory ancestorPageDirectory) { this.ancestorPageDirectory = ancestorPageDirectory; }
    public int getDescendantPageDirectoryId() { return descendantPageDirectoryId; } public void setDescendantPageDirectoryId(int descendantPageDirectoryId) { this.descendantPageDirectoryId = descendantPageDirectoryId; }
    public PageDirectory getDescendantPageDirectory() { return descendantPageDirectory; } public void setDescendantPageDirectory(PageDirectory descendantPageDirectory) { this.descendantPageDirectory = descendantPageDirectory; }
    public int getDistance() { return distance; } public void setDistance(int distance) { this.distance = distance; }
}
```

FILE: PageDirectoryLocale.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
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
    private int pageDirectoryLocaleId;

    @Column(name = "PageDirectoryId", insertable = false, updatable = false)
    private int pageDirectoryId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageDirectoryId")
    private PageDirectory pageDirectory;

    @Column(name = "LocaleId", insertable = false, updatable = false)
    private int localeId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "LocaleId")
    private Locale locale;

    private String urlPath;
    private LocalDateTime createDate;

    @Column(name = "CreatorId", insertable = false, updatable = false)
    private int creatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId")
    private User creator;

    public int getPageDirectoryLocaleId() { return pageDirectoryLocaleId; } public void setPageDirectoryLocaleId(int pageDirectoryLocaleId) { this.pageDirectoryLocaleId = pageDirectoryLocaleId; }
    public int getPageDirectoryId() { return pageDirectoryId; } public void setPageDirectoryId(int pageDirectoryId) { this.pageDirectoryId = pageDirectoryId; }
    public PageDirectory getPageDirectory() { return pageDirectory; } public void setPageDirectory(PageDirectory pageDirectory) { this.pageDirectory = pageDirectory; }
    public int getLocaleId() { return localeId; } public void setLocaleId(int localeId) { this.localeId = localeId; }
    public Locale getLocale() { return locale; } public void setLocale(Locale locale) { this.locale = locale; }
    public String getUrlPath() { return urlPath; } public void setUrlPath(String urlPath) { this.urlPath = urlPath; }
    public LocalDateTime getCreateDate() { return createDate; } public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
    public int getCreatorId() { return creatorId; } public void setCreatorId(int creatorId) { this.creatorId = creatorId; }
    public User getCreator() { return creator; } public void setCreator(User creator) { this.creator = creator; }
}
```

FILE: PageDirectoryPath.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.OneToOne;
import jakarta.persistence.Table;

@Entity
@Table(name = "PageDirectoryPath", schema = "{{schema}}")
public class PageDirectoryPath {

    @Id
    private int pageDirectoryId;

    @OneToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageDirectoryId", insertable = false, updatable = false)
    private PageDirectory pageDirectory;

    private int depth;
    private String fullUrlPath;

    public int getPageDirectoryId() { return pageDirectoryId; } public void setPageDirectoryId(int pageDirectoryId) { this.pageDirectoryId = pageDirectoryId; }
    public PageDirectory getPageDirectory() { return pageDirectory; } public void setPageDirectory(PageDirectory pageDirectory) { this.pageDirectory = pageDirectory; }
    public int getDepth() { return depth; } public void setDepth(int depth) { this.depth = depth; }
    public String getFullUrlPath() { return fullUrlPath; } public void setFullUrlPath(String fullUrlPath) { this.fullUrlPath = fullUrlPath; }
}
```

FILE: PageGroup.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import java.time.LocalDateTime;
import java.util.HashSet;
import java.util.Set;

@Entity
@Table(name = "PageGroup", schema = "{{schema}}")
public class PageGroup {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int pageGroupId;

    private String groupName;

    @Column(name = "ParentPageGroupId", insertable = false, updatable = false)
    private Integer parentGroupId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "ParentPageGroupId")
    private PageGroup parentPageGroup;

    private LocalDateTime createDate;

    @Column(name = "CreatorId", insertable = false, updatable = false)
    private int creatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId")
    private User creator;

    @OneToMany(mappedBy = "pageGroup")
    private Set<PageGroupItem> pageGroupItems = new HashSet<>();

    @OneToMany(mappedBy = "parentPageGroup")
    private Set<PageGroup> childPageGroups = new HashSet<>();

    public int getPageGroupId() { return pageGroupId; } public void setPageGroupId(int pageGroupId) { this.pageGroupId = pageGroupId; }
    public String getGroupName() { return groupName; } public void setGroupName(String groupName) { this.groupName = groupName; }
    public Integer getParentGroupId() { return parentGroupId; } public void setParentGroupId(Integer parentGroupId) { this.parentGroupId = parentGroupId; }
    public PageGroup getParentPageGroup() { return parentPageGroup; } public void setParentPageGroup(PageGroup parentPageGroup) { this.parentPageGroup = parentPageGroup; }
    public LocalDateTime getCreateDate() { return createDate; } public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
    public int getCreatorId() { return creatorId; } public void setCreatorId(int creatorId) { this.creatorId = creatorId; }
    public User getCreator() { return creator; } public void setCreator(User creator) { this.creator = creator; }
    public Set<PageGroupItem> getPageGroupItems() { return pageGroupItems; } public void setPageGroupItems(Set<PageGroupItem> pageGroupItems) { this.pageGroupItems = pageGroupItems; }
    public Set<PageGroup> getChildPageGroups() { return childPageGroups; } public void setChildPageGroups(Set<PageGroup> childPageGroups) { this.childPageGroups = childPageGroups; }
}
```

FILE: PageGroupItem.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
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
@IdClass(PageGroupItem.Pk.class)
public class PageGroupItem {

    @Id
    private int pageId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageId", insertable = false, updatable = false)
    private Page page;

    @Id
    private int pageGroupId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageGroupId", insertable = false, updatable = false)
    private PageGroup pageGroup;

    private int ordering;
    private LocalDateTime createDate;

    @Column(name = "CreatorId", insertable = false, updatable = false)
    private int creatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId")
    private User creator;

    public static class Pk implements Serializable {
        private int pageId;
        private int pageGroupId;
        public Pk() { }
        public Pk(int pageId, int pageGroupId) { this.pageId = pageId; this.pageGroupId = pageGroupId; }
        @Override public boolean equals(Object o) { return o instanceof Pk p && p.pageId == pageId && p.pageGroupId == pageGroupId; }
        @Override public int hashCode() { return Objects.hash(pageId, pageGroupId); }
    }

    public int getPageId() { return pageId; } public void setPageId(int pageId) { this.pageId = pageId; }
    public Page getPage() { return page; } public void setPage(Page page) { this.page = page; }
    public int getPageGroupId() { return pageGroupId; } public void setPageGroupId(int pageGroupId) { this.pageGroupId = pageGroupId; }
    public PageGroup getPageGroup() { return pageGroup; } public void setPageGroup(PageGroup pageGroup) { this.pageGroup = pageGroup; }
    public int getOrdering() { return ordering; } public void setOrdering(int ordering) { this.ordering = ordering; }
    public LocalDateTime getCreateDate() { return createDate; } public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
    public int getCreatorId() { return creatorId; } public void setCreatorId(int creatorId) { this.creatorId = creatorId; }
    public User getCreator() { return creator; } public void setCreator(User creator) { this.creator = creator; }
}
```

FILE: PagePublishStatusQuery.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;
import java.io.Serializable;
import java.util.Objects;

@Entity
@Table(name = "PagePublishStatusQuery", schema = "{{schema}}")
@IdClass(PagePublishStatusQuery.Pk.class)
public class PagePublishStatusQuery {

    @Id
    private int pageId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageId", insertable = false, updatable = false)
    private Page page;

    @Id
    private short publishStatusQueryId;

    @Column(name = "PageVersionId", insertable = false, updatable = false)
    private int pageVersionId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageVersionId")
    private PageVersion pageVersion;

    public static class Pk implements Serializable {
        private int pageId;
        private short publishStatusQueryId;
        public Pk() { }
        public Pk(int pageId, short publishStatusQueryId) { this.pageId = pageId; this.publishStatusQueryId = publishStatusQueryId; }
        @Override public boolean equals(Object o) { return o instanceof Pk p && p.pageId == pageId && p.publishStatusQueryId == publishStatusQueryId; }
        @Override public int hashCode() { return Objects.hash(pageId, publishStatusQueryId); }
    }

    public int getPageId() { return pageId; } public void setPageId(int pageId) { this.pageId = pageId; }
    public Page getPage() { return page; } public void setPage(Page page) { this.page = page; }
    public short getPublishStatusQueryId() { return publishStatusQueryId; } public void setPublishStatusQueryId(short publishStatusQueryId) { this.publishStatusQueryId = publishStatusQueryId; }
    public int getPageVersionId() { return pageVersionId; } public void setPageVersionId(int pageVersionId) { this.pageVersionId = pageVersionId; }
    public PageVersion getPageVersion() { return pageVersion; } public void setPageVersion(PageVersion pageVersion) { this.pageVersion = pageVersion; }
}
```

FILE: PageTag.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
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
@IdClass(PageTag.Pk.class)
public class PageTag {

    @Id
    private int pageId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageId", insertable = false, updatable = false)
    private Page page;

    @Id
    private int tagId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "TagId", insertable = false, updatable = false)
    private Tag tag;

    private LocalDateTime createDate;

    @Column(name = "CreatorId", insertable = false, updatable = false)
    private int creatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId")
    private User creator;

    public static class Pk implements Serializable {
        private int pageId;
        private int tagId;
        public Pk() { }
        public Pk(int pageId, int tagId) { this.pageId = pageId; this.tagId = tagId; }
        @Override public boolean equals(Object o) { return o instanceof Pk p && p.pageId == pageId && p.tagId == tagId; }
        @Override public int hashCode() { return Objects.hash(pageId, tagId); }
    }

    public int getPageId() { return pageId; } public void setPageId(int pageId) { this.pageId = pageId; }
    public Page getPage() { return page; } public void setPage(Page page) { this.page = page; }
    public int getTagId() { return tagId; } public void setTagId(int tagId) { this.tagId = tagId; }
    public Tag getTag() { return tag; } public void setTag(Tag tag) { this.tag = tag; }
    public LocalDateTime getCreateDate() { return createDate; } public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
    public int getCreatorId() { return creatorId; } public void setCreatorId(int creatorId) { this.creatorId = creatorId; }
    public User getCreator() { return creator; } public void setCreator(User creator) { this.creator = creator; }
}
```

FILE: PageTemplate.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import java.time.LocalDateTime;
import java.util.HashSet;
import java.util.Set;

@Entity
@Table(name = "PageTemplate", schema = "{{schema}}")
public class PageTemplate {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int pageTemplateId;

    private int pageTypeId;
    private String fileName;
    private String fullPath;
    private String name;
    private String description;
    private String customEntityDefinitionCode;
    private String customEntityModelType;
    private boolean isArchived;
    private LocalDateTime createDate;
    private LocalDateTime updateDate;

    @OneToMany(mappedBy = "pageTemplate")
    private Set<PageTemplateRegion> pageTemplateRegions = new HashSet<>();

    @OneToMany(mappedBy = "pageTemplate")
    private Set<PageVersion> pageVersions = new HashSet<>();

    public boolean isCustomEntityTemplate() { return customEntityDefinitionCode != null && !customEntityDefinitionCode.isBlank(); }

    public int getPageTemplateId() { return pageTemplateId; } public void setPageTemplateId(int pageTemplateId) { this.pageTemplateId = pageTemplateId; }
    public int getPageTypeId() { return pageTypeId; } public void setPageTypeId(int pageTypeId) { this.pageTypeId = pageTypeId; }
    public String getFileName() { return fileName; } public void setFileName(String fileName) { this.fileName = fileName; }
    public String getFullPath() { return fullPath; } public void setFullPath(String fullPath) { this.fullPath = fullPath; }
    public String getName() { return name; } public void setName(String name) { this.name = name; }
    public String getDescription() { return description; } public void setDescription(String description) { this.description = description; }
    public String getCustomEntityDefinitionCode() { return customEntityDefinitionCode; } public void setCustomEntityDefinitionCode(String customEntityDefinitionCode) { this.customEntityDefinitionCode = customEntityDefinitionCode; }
    public String getCustomEntityModelType() { return customEntityModelType; } public void setCustomEntityModelType(String customEntityModelType) { this.customEntityModelType = customEntityModelType; }
    public boolean getIsArchived() { return isArchived; } public void setIsArchived(boolean isArchived) { this.isArchived = isArchived; }
    public LocalDateTime getCreateDate() { return createDate; } public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
    public LocalDateTime getUpdateDate() { return updateDate; } public void setUpdateDate(LocalDateTime updateDate) { this.updateDate = updateDate; }
    public Set<PageTemplateRegion> getPageTemplateRegions() { return pageTemplateRegions; } public void setPageTemplateRegions(Set<PageTemplateRegion> pageTemplateRegions) { this.pageTemplateRegions = pageTemplateRegions; }
    public Set<PageVersion> getPageVersions() { return pageVersions; } public void setPageVersions(Set<PageVersion> pageVersions) { this.pageVersions = pageVersions; }
}
```

FILE: PageTemplateRegion.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import java.time.LocalDateTime;
import java.util.HashSet;
import java.util.Set;

@Entity
@Table(name = "PageTemplateRegion", schema = "{{schema}}")
public class PageTemplateRegion {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int pageTemplateRegionId;

    @Column(name = "PageTemplateId", insertable = false, updatable = false)
    private int pageTemplateId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageTemplateId")
    private PageTemplate pageTemplate;

    private String name;
    private boolean isCustomEntityRegion;
    private LocalDateTime createDate;
    private LocalDateTime updateDate;

    @OneToMany(mappedBy = "pageTemplateRegion")
    private Set<PageVersionBlock> pageVersionBlocks = new HashSet<>();

    public int getPageTemplateRegionId() { return pageTemplateRegionId; } public void setPageTemplateRegionId(int pageTemplateRegionId) { this.pageTemplateRegionId = pageTemplateRegionId; }
    public int getPageTemplateId() { return pageTemplateId; } public void setPageTemplateId(int pageTemplateId) { this.pageTemplateId = pageTemplateId; }
    public PageTemplate getPageTemplate() { return pageTemplate; } public void setPageTemplate(PageTemplate pageTemplate) { this.pageTemplate = pageTemplate; }
    public String getName() { return name; } public void setName(String name) { this.name = name; }
    public boolean getIsCustomEntityRegion() { return isCustomEntityRegion; } public void setIsCustomEntityRegion(boolean isCustomEntityRegion) { this.isCustomEntityRegion = isCustomEntityRegion; }
    public LocalDateTime getCreateDate() { return createDate; } public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
    public LocalDateTime getUpdateDate() { return updateDate; } public void setUpdateDate(LocalDateTime updateDate) { this.updateDate = updateDate; }
    public Set<PageVersionBlock> getPageVersionBlocks() { return pageVersionBlocks; } public void setPageVersionBlocks(Set<PageVersionBlock> pageVersionBlocks) { this.pageVersionBlocks = pageVersionBlocks; }
}
```

FILE: PageVersion.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import java.time.LocalDateTime;
import java.util.HashSet;
import java.util.Set;

@Entity
@Table(name = "PageVersion", schema = "{{schema}}")
public class PageVersion {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int pageVersionId;

    @Column(name = "PageId", insertable = false, updatable = false)
    private int pageId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageId")
    private Page page;

    @Column(name = "PageTemplateId", insertable = false, updatable = false)
    private int pageTemplateId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageTemplateId")
    private PageTemplate pageTemplate;

    private int displayVersion;
    private String title;
    private String metaDescription;
    private int workFlowStatusId;
    private boolean excludeFromSitemap;
    private String openGraphTitle;
    private String openGraphDescription;

    @Column(name = "OpenGraphImageId", insertable = false, updatable = false)
    private Integer openGraphImageId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "OpenGraphImageId")
    private ImageAsset openGraphImageAsset;

    private LocalDateTime createDate;

    @Column(name = "CreatorId", insertable = false, updatable = false)
    private int creatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId")
    private User creator;

    @OneToMany(mappedBy = "pageVersion")
    private Set<PagePublishStatusQuery> pagePublishStatusQueries = new HashSet<>();

    @OneToMany(mappedBy = "pageVersion")
    private Set<PageVersionBlock> pageVersionBlocks = new HashSet<>();

    public int getPageVersionId() { return pageVersionId; } public void setPageVersionId(int pageVersionId) { this.pageVersionId = pageVersionId; }
    public int getPageId() { return pageId; } public void setPageId(int pageId) { this.pageId = pageId; }
    public Page getPage() { return page; } public void setPage(Page page) { this.page = page; }
    public int getPageTemplateId() { return pageTemplateId; } public void setPageTemplateId(int pageTemplateId) { this.pageTemplateId = pageTemplateId; }
    public PageTemplate getPageTemplate() { return pageTemplate; } public void setPageTemplate(PageTemplate pageTemplate) { this.pageTemplate = pageTemplate; }
    public int getDisplayVersion() { return displayVersion; } public void setDisplayVersion(int displayVersion) { this.displayVersion = displayVersion; }
    public String getTitle() { return title; } public void setTitle(String title) { this.title = title; }
    public String getMetaDescription() { return metaDescription; } public void setMetaDescription(String metaDescription) { this.metaDescription = metaDescription; }
    public int getWorkFlowStatusId() { return workFlowStatusId; } public void setWorkFlowStatusId(int workFlowStatusId) { this.workFlowStatusId = workFlowStatusId; }
    public boolean getExcludeFromSitemap() { return excludeFromSitemap; } public void setExcludeFromSitemap(boolean excludeFromSitemap) { this.excludeFromSitemap = excludeFromSitemap; }
    public String getOpenGraphTitle() { return openGraphTitle; } public void setOpenGraphTitle(String openGraphTitle) { this.openGraphTitle = openGraphTitle; }
    public String getOpenGraphDescription() { return openGraphDescription; } public void setOpenGraphDescription(String openGraphDescription) { this.openGraphDescription = openGraphDescription; }
    public Integer getOpenGraphImageId() { return openGraphImageId; } public void setOpenGraphImageId(Integer openGraphImageId) { this.openGraphImageId = openGraphImageId; }
    public ImageAsset getOpenGraphImageAsset() { return openGraphImageAsset; } public void setOpenGraphImageAsset(ImageAsset openGraphImageAsset) { this.openGraphImageAsset = openGraphImageAsset; }
    public LocalDateTime getCreateDate() { return createDate; } public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
    public int getCreatorId() { return creatorId; } public void setCreatorId(int creatorId) { this.creatorId = creatorId; }
    public User getCreator() { return creator; } public void setCreator(User creator) { this.creator = creator; }
    public Set<PagePublishStatusQuery> getPagePublishStatusQueries() { return pagePublishStatusQueries; } public void setPagePublishStatusQueries(Set<PagePublishStatusQuery> pagePublishStatusQueries) { this.pagePublishStatusQueries = pagePublishStatusQueries; }
    public Set<PageVersionBlock> getPageVersionBlocks() { return pageVersionBlocks; } public void setPageVersionBlocks(Set<PageVersionBlock> pageVersionBlocks) { this.pageVersionBlocks = pageVersionBlocks; }
}
```

FILE: PageVersionBlock.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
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
    private int pageVersionBlockId;

    @Column(name = "PageVersionId", insertable = false, updatable = false)
    private int pageVersionId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageVersionId")
    private PageVersion pageVersion;

    @Column(name = "PageTemplateRegionId", insertable = false, updatable = false)
    private int pageTemplateRegionId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageTemplateRegionId")
    private PageTemplateRegion pageTemplateRegion;

    @Column(name = "PageBlockTypeId", insertable = false, updatable = false)
    private int pageBlockTypeId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageBlockTypeId")
    private PageBlockType pageBlockType;

    private String serializedData;
    private int ordering;

    @Column(name = "PageBlockTypeTemplateId", insertable = false, updatable = false)
    private Integer pageBlockTypeTemplateId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageBlockTypeTemplateId")
    private PageBlockTypeTemplate pageBlockTypeTemplate;

    private LocalDateTime createDate;

    @Column(name = "CreatorId", insertable = false, updatable = false)
    private int creatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId")
    private User creator;

    private LocalDateTime updateDate;

    public int getPageVersionBlockId() { return pageVersionBlockId; } public void setPageVersionBlockId(int pageVersionBlockId) { this.pageVersionBlockId = pageVersionBlockId; }
    public int getPageVersionId() { return pageVersionId; } public void setPageVersionId(int pageVersionId) { this.pageVersionId = pageVersionId; }
    public PageVersion getPageVersion() { return pageVersion; } public void setPageVersion(PageVersion pageVersion) { this.pageVersion = pageVersion; }
    public int getPageTemplateRegionId() { return pageTemplateRegionId; } public void setPageTemplateRegionId(int pageTemplateRegionId) { this.pageTemplateRegionId = pageTemplateRegionId; }
    public PageTemplateRegion getPageTemplateRegion() { return pageTemplateRegion; } public void setPageTemplateRegion(PageTemplateRegion pageTemplateRegion) { this.pageTemplateRegion = pageTemplateRegion; }
    public int getPageBlockTypeId() { return pageBlockTypeId; } public void setPageBlockTypeId(int pageBlockTypeId) { this.pageBlockTypeId = pageBlockTypeId; }
    public PageBlockType getPageBlockType() { return pageBlockType; } public void setPageBlockType(PageBlockType pageBlockType) { this.pageBlockType = pageBlockType; }
    public String getSerializedData() { return serializedData; } public void setSerializedData(String serializedData) { this.serializedData = serializedData; }
    public int getOrdering() { return ordering; } public void setOrdering(int ordering) { this.ordering = ordering; }
    public Integer getPageBlockTypeTemplateId() { return pageBlockTypeTemplateId; } public void setPageBlockTypeTemplateId(Integer pageBlockTypeTemplateId) { this.pageBlockTypeTemplateId = pageBlockTypeTemplateId; }
    public PageBlockTypeTemplate getPageBlockTypeTemplate() { return pageBlockTypeTemplate; } public void setPageBlockTypeTemplate(PageBlockTypeTemplate pageBlockTypeTemplate) { this.pageBlockTypeTemplate = pageBlockTypeTemplate; }
    public LocalDateTime getCreateDate() { return createDate; } public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
    public int getCreatorId() { return creatorId; } public void setCreatorId(int creatorId) { this.creatorId = creatorId; }
    public User getCreator() { return creator; } public void setCreator(User creator) { this.creator = creator; }
    public LocalDateTime getUpdateDate() { return updateDate; } public void setUpdateDate(LocalDateTime updateDate) { this.updateDate = updateDate; }
}
```

FILE: Permission.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import java.util.HashSet;
import java.util.Set;

@Entity
@Table(name = "Permission", schema = "{{schema}}")
public class Permission {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int permissionId;

    private String entityDefinitionCode;
    private String permissionCode;

    @OneToMany(mappedBy = "permission")
    private Set<RolePermission> rolePermissions = new HashSet<>();

    public int getPermissionId() { return permissionId; } public void setPermissionId(int permissionId) { this.permissionId = permissionId; }
    public String getEntityDefinitionCode() { return entityDefinitionCode; } public void setEntityDefinitionCode(String entityDefinitionCode) { this.entityDefinitionCode = entityDefinitionCode; }
    public String getPermissionCode() { return permissionCode; } public void setPermissionCode(String permissionCode) { this.permissionCode = permissionCode; }
    public Set<RolePermission> getRolePermissions() { return rolePermissions; } public void setRolePermissions(Set<RolePermission> rolePermissions) { this.rolePermissions = rolePermissions; }
}
```

FILE: Role.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import java.util.HashSet;
import java.util.Set;

@Entity
@Table(name = "Role", schema = "{{schema}}")
public class Role {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int roleId;

    private String title;
    private String roleCode;

    @Column(name = "UserAreaCode", insertable = false, updatable = false)
    private String userAreaCode;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "UserAreaCode")
    private UserArea userArea;

    @OneToMany(mappedBy = "role")
    private Set<RolePermission> rolePermissions = new HashSet<>();

    @OneToMany(mappedBy = "role")
    private Set<PageAccessRule> pageAccessRules = new HashSet<>();

    @OneToMany(mappedBy = "role")
    private Set<PageDirectoryAccessRule> pageDirectoryAccessRules = new HashSet<>();

    public int getRoleId() { return roleId; } public void setRoleId(int roleId) { this.roleId = roleId; }
    public String getTitle() { return title; } public void setTitle(String title) { this.title = title; }
    public String getRoleCode() { return roleCode; } public void setRoleCode(String roleCode) { this.roleCode = roleCode; }
    public String getUserAreaCode() { return userAreaCode; } public void setUserAreaCode(String userAreaCode) { this.userAreaCode = userAreaCode; }
    public UserArea getUserArea() { return userArea; } public void setUserArea(UserArea userArea) { this.userArea = userArea; }
    public Set<RolePermission> getRolePermissions() { return rolePermissions; } public void setRolePermissions(Set<RolePermission> rolePermissions) { this.rolePermissions = rolePermissions; }
    public Set<PageAccessRule> getPageAccessRules() { return pageAccessRules; } public void setPageAccessRules(Set<PageAccessRule> pageAccessRules) { this.pageAccessRules = pageAccessRules; }
    public Set<PageDirectoryAccessRule> getPageDirectoryAccessRules() { return pageDirectoryAccessRules; } public void setPageDirectoryAccessRules(Set<PageDirectoryAccessRule> pageDirectoryAccessRules) { this.pageDirectoryAccessRules = pageDirectoryAccessRules; }
}
```

FILE: RolePermission.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;
import java.io.Serializable;
import java.util.Objects;

@Entity
@Table(name = "RolePermission", schema = "{{schema}}")
@IdClass(RolePermission.Pk.class)
public class RolePermission {

    @Id
    private int roleId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "RoleId", insertable = false, updatable = false)
    private Role role;

    @Id
    private int permissionId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PermissionId", insertable = false, updatable = false)
    private Permission permission;

    public static class Pk implements Serializable {
        private int roleId;
        private int permissionId;
        public Pk() { }
        public Pk(int roleId, int permissionId) { this.roleId = roleId; this.permissionId = permissionId; }
        @Override public boolean equals(Object o) { return o instanceof Pk p && p.roleId == roleId && p.permissionId == permissionId; }
        @Override public int hashCode() { return Objects.hash(roleId, permissionId); }
    }

    public int getRoleId() { return roleId; } public void setRoleId(int roleId) { this.roleId = roleId; }
    public Role getRole() { return role; } public void setRole(Role role) { this.role = role; }
    public int getPermissionId() { return permissionId; } public void setPermissionId(int permissionId) { this.permissionId = permissionId; }
    public Permission getPermission() { return permission; } public void setPermission(Permission permission) { this.permission = permission; }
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

@Entity
@Table(name = "Tag", schema = "{{schema}}")
public class Tag {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int tagId;

    private String tagText;
    private LocalDateTime createDate;

    public int getTagId() { return tagId; } public void setTagId(int tagId) { this.tagId = tagId; }
    public String getTagText() { return tagText; } public void setTagText(String tagText) { this.tagText = tagText; }
    public LocalDateTime getCreateDate() { return createDate; } public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
}
```

FILE: User.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;
import java.time.LocalDateTime;

@Entity
@Table(name = "`User`", schema = "{{schema}}")
public class User {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int userId;

    private String firstName;
    private String lastName;
    private String displayName;
    private String email;
    private String uniqueEmail;
    private String username;
    private String uniqueUsername;

    @Column(name = "EmailDomainId", insertable = false, updatable = false)
    private Integer emailDomainId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "EmailDomainId")
    private EmailDomain emailDomain;

    private String password;
    private Integer passwordHashVersion;
    private String securityStamp;
    private LocalDateTime deletedDate;
    private LocalDateTime deactivatedDate;
    private LocalDateTime lastPasswordChangeDate;
    private LocalDateTime lastSignInDate;
    private LocalDateTime previousSignInDate;
    private boolean requirePasswordChange;

    @Column(name = "RoleId", insertable = false, updatable = false)
    private int roleId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "RoleId")
    private Role role;

    @Column(name = "UserAreaCode", insertable = false, updatable = false)
    private String userAreaCode;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "UserAreaCode")
    private UserArea userArea;

    private boolean isSystemAccount;
    private LocalDateTime accountVerifiedDate;
    private LocalDateTime createDate;

    @Column(name = "CreatorId", insertable = false, updatable = false)
    private Integer creatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId")
    private User creator;

    public boolean isEnabled() { return deletedDate == null && deactivatedDate == null; }

    public boolean canSignIn() { return !isSystemAccount && deletedDate == null && deactivatedDate == null; }

    public int getUserId() { return userId; } public void setUserId(int userId) { this.userId = userId; }
    public String getFirstName() { return firstName; } public void setFirstName(String firstName) { this.firstName = firstName; }
    public String getLastName() { return lastName; } public void setLastName(String lastName) { this.lastName = lastName; }
    public String getDisplayName() { return displayName; } public void setDisplayName(String displayName) { this.displayName = displayName; }
    public String getEmail() { return email; } public void setEmail(String email) { this.email = email; }
    public String getUniqueEmail() { return uniqueEmail; } public void setUniqueEmail(String uniqueEmail) { this.uniqueEmail = uniqueEmail; }
    public String getUsername() { return username; } public void setUsername(String username) { this.username = username; }
    public String getUniqueUsername() { return uniqueUsername; } public void setUniqueUsername(String uniqueUsername) { this.uniqueUsername = uniqueUsername; }
    public Integer getEmailDomainId() { return emailDomainId; } public void setEmailDomainId(Integer emailDomainId) { this.emailDomainId = emailDomainId; }
    public EmailDomain getEmailDomain() { return emailDomain; } public void setEmailDomain(EmailDomain emailDomain) { this.emailDomain = emailDomain; }
    public String getPassword() { return password; } public void setPassword(String password) { this.password = password; }
    public Integer getPasswordHashVersion() { return passwordHashVersion; } public void setPasswordHashVersion(Integer passwordHashVersion) { this.passwordHashVersion = passwordHashVersion; }
    public String getSecurityStamp() { return securityStamp; } public void setSecurityStamp(String securityStamp) { this.securityStamp = securityStamp; }
    public LocalDateTime getDeletedDate() { return deletedDate; } public void setDeletedDate(LocalDateTime deletedDate) { this.deletedDate = deletedDate; }
    public LocalDateTime getDeactivatedDate() { return deactivatedDate; } public void setDeactivatedDate(LocalDateTime deactivatedDate) { this.deactivatedDate = deactivatedDate; }
    public LocalDateTime getLastPasswordChangeDate() { return lastPasswordChangeDate; } public void setLastPasswordChangeDate(LocalDateTime lastPasswordChangeDate) { this.lastPasswordChangeDate = lastPasswordChangeDate; }
    public LocalDateTime getLastSignInDate() { return lastSignInDate; } public void setLastSignInDate(LocalDateTime lastSignInDate) { this.lastSignInDate = lastSignInDate; }
    public LocalDateTime getPreviousSignInDate() { return previousSignInDate; } public void setPreviousSignInDate(LocalDateTime previousSignInDate) { this.previousSignInDate = previousSignInDate; }
    public boolean getRequirePasswordChange() { return requirePasswordChange; } public void setRequirePasswordChange(boolean requirePasswordChange) { this.requirePasswordChange = requirePasswordChange; }
    public int getRoleId() { return roleId; } public void setRoleId(int roleId) { this.roleId = roleId; }
    public Role getRole() { return role; } public void setRole(Role role) { this.role = role; }
    public String getUserAreaCode() { return userAreaCode; } public void setUserAreaCode(String userAreaCode) { this.userAreaCode = userAreaCode; }
    public UserArea getUserArea() { return userArea; } public void setUserArea(UserArea userArea) { this.userArea = userArea; }
    public boolean getIsSystemAccount() { return isSystemAccount; } public void setIsSystemAccount(boolean isSystemAccount) { this.isSystemAccount = isSystemAccount; }
    public LocalDateTime getAccountVerifiedDate() { return accountVerifiedDate; } public void setAccountVerifiedDate(LocalDateTime accountVerifiedDate) { this.accountVerifiedDate = accountVerifiedDate; }
    public LocalDateTime getCreateDate() { return createDate; } public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
    public Integer getCreatorId() { return creatorId; } public void setCreatorId(Integer creatorId) { this.creatorId = creatorId; }
    public User getCreator() { return creator; } public void setCreator(User creator) { this.creator = creator; }
}
```

FILE: UserArea.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import java.util.HashSet;
import java.util.Set;

@Entity
@Table(name = "UserArea", schema = "{{schema}}")
public class UserArea {

    @Id
    private String userAreaCode;

    private String name;

    @OneToMany(mappedBy = "userArea")
    private Set<User> users = new HashSet<>();

    @OneToMany(mappedBy = "userArea")
    private Set<PageAccessRule> pageAccessRules = new HashSet<>();

    @OneToMany(mappedBy = "userArea")
    private Set<PageDirectoryAccessRule> pageDirectoryAccessRules = new HashSet<>();

    public String getUserAreaCode() { return userAreaCode; } public void setUserAreaCode(String userAreaCode) { this.userAreaCode = userAreaCode; }
    public String getName() { return name; } public void setName(String name) { this.name = name; }
    public Set<User> getUsers() { return users; } public void setUsers(Set<User> users) { this.users = users; }
    public Set<PageAccessRule> getPageAccessRules() { return pageAccessRules; } public void setPageAccessRules(Set<PageAccessRule> pageAccessRules) { this.pageAccessRules = pageAccessRules; }
    public Set<PageDirectoryAccessRule> getPageDirectoryAccessRules() { return pageDirectoryAccessRules; } public void setPageDirectoryAccessRules(Set<PageDirectoryAccessRule> pageDirectoryAccessRules) { this.pageDirectoryAccessRules = pageDirectoryAccessRules; }
}
```

FILE: GetUserForSignIn.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserForSignIn {

    private static final String jpql = """
        select u from User u
        where u.userAreaCode = :userAreaCode
          and u.isSystemAccount = false
          and u.deletedDate is null
          and u.deactivatedDate is null
          and u.uniqueUsername = :uniqueUsername
        """;

    public static TypedQuery<User> getUserForSignIn(EntityManager em, String userAreaCode, String uniqueUsername) {
        TypedQuery<User> query = em.createQuery(jpql, User.class);
        query.setParameter("userAreaCode", userAreaCode);
        query.setParameter("uniqueUsername", uniqueUsername);
        return query;
    }
}
```

FILE: GetUserForSignIn.jpql | JpqlQuery
```text
select u from User u
where u.userAreaCode = :userAreaCode
  and u.isSystemAccount = false
  and u.deletedDate is null
  and u.deactivatedDate is null
  and u.uniqueUsername = :uniqueUsername
```

FILE: GetAllActiveLocales.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllActiveLocales {

    private static final String jpql = """
        select l from Locale l
        where l.isActive = true
        order by l.localeName
        """;

    public static TypedQuery<Locale> getAllActiveLocales(EntityManager em) {
        return em.createQuery(jpql, Locale.class);
    }
}
```

FILE: GetAllActiveLocales.jpql | JpqlQuery
```text
select l from Locale l
where l.isActive = true
order by l.localeName
```

FILE: GetAllPageBlockTypes.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllPageBlockTypes {

    private static final String jpql = """
        select b from PageBlockType b
        left join fetch b.pageBlockTemplates
        where b.isArchived = false
        order by b.name
        """;

    public static TypedQuery<PageBlockType> getAllPageBlockTypes(EntityManager em) {
        return em.createQuery(jpql, PageBlockType.class);
    }
}
```

FILE: GetAllPageBlockTypes.jpql | JpqlQuery
```text
select b from PageBlockType b
left join fetch b.pageBlockTemplates
where b.isArchived = false
order by b.name
```

FILE: GetAllPageDirectories.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllPageDirectories {

    private static final String jpql = """
        select d from PageDirectory d
        left join fetch d.accessRules
        left join fetch d.pageDirectoryLocales
        """;

    public static TypedQuery<PageDirectory> getAllPageDirectories(EntityManager em) {
        return em.createQuery(jpql, PageDirectory.class);
    }
}
```

FILE: GetAllPageDirectories.jpql | JpqlQuery
```text
select d from PageDirectory d
left join fetch d.accessRules
left join fetch d.pageDirectoryLocales
```

FILE: GetAllPageGroupMicroSummaries.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetAllPageGroupMicroSummaries {

    private static final String jpql = """
        select g.groupName, g.pageGroupId, g.parentGroupId
        from PageGroup g
        order by g.groupName
        """;

    public static Query getAllPageGroupMicroSummaries(EntityManager em) {
        return em.createQuery(jpql);
    }
}
```

FILE: GetAllPageGroupMicroSummaries.jpql | JpqlQuery
```text
select g.groupName, g.pageGroupId, g.parentGroupId
from PageGroup g
order by g.groupName
```

FILE: GetAllPageGroupSummaries.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetAllPageGroupSummaries {

    private static final String jpql = """
        select g, c, (select count(i) from PageGroupItem i where i.pageGroup = g)
        from PageGroup g
        join g.creator c
        order by g.groupName
        """;

    public static Query getAllPageGroupSummaries(EntityManager em) {
        return em.createQuery(jpql);
    }
}
```

FILE: GetAllPageGroupSummaries.jpql | JpqlQuery
```text
select g, c, (select count(i) from PageGroupItem i where i.pageGroup = g)
from PageGroup g
join g.creator c
order by g.groupName
```

FILE: GetAllActivePageTemplates.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllActivePageTemplates {

    private static final String jpql = """
        select t from PageTemplate t
        where t.isArchived = false
        order by t.fileName
        """;

    public static TypedQuery<PageTemplate> getAllActivePageTemplates(EntityManager em) {
        return em.createQuery(jpql, PageTemplate.class);
    }
}
```

FILE: GetAllActivePageTemplates.jpql | JpqlQuery
```text
select t from PageTemplate t
where t.isArchived = false
order by t.fileName
```

FILE: GetPageWithAccessRules.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageWithAccessRules {

    private static final String jpql = """
        select p from Page p
        left join fetch p.accessRules
        where p.pageId = :pageId
        """;

    public static TypedQuery<Page> getPageWithAccessRules(EntityManager em, int pageId) {
        TypedQuery<Page> query = em.createQuery(jpql, Page.class);
        query.setParameter("pageId", pageId);
        return query;
    }
}
```

FILE: GetPageWithAccessRules.jpql | JpqlQuery
```text
select p from Page p
left join fetch p.accessRules
where p.pageId = :pageId
```

FILE: GetInheritedPageAccessRules.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetInheritedPageAccessRules {

    private static final String jpql = """
        select c from PageDirectoryClosure c
        left join fetch c.ancestorPageDirectory a
        left join fetch a.accessRules
        left join fetch a.pageDirectoryPath
        where c.descendantPageDirectoryId = :pageDirectoryId
          and exists (select r from PageDirectoryAccessRule r
                      where r.pageDirectory.pageDirectoryId = c.ancestorPageDirectoryId)
        order by c.distance desc
        """;

    public static TypedQuery<PageDirectoryClosure> getInheritedPageAccessRules(EntityManager em, int pageDirectoryId) {
        TypedQuery<PageDirectoryClosure> query = em.createQuery(jpql, PageDirectoryClosure.class);
        query.setParameter("pageDirectoryId", pageDirectoryId);
        return query;
    }
}
```

FILE: GetInheritedPageAccessRules.jpql | JpqlQuery
```text
select c from PageDirectoryClosure c
left join fetch c.ancestorPageDirectory a
left join fetch a.accessRules
left join fetch a.pageDirectoryPath
where c.descendantPageDirectoryId = :pageDirectoryId
  and exists (select r from PageDirectoryAccessRule r
              where r.pageDirectory.pageDirectoryId = c.ancestorPageDirectoryId)
order by c.distance desc
```

FILE: GetInheritedPageDirectoryAccessRules.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetInheritedPageDirectoryAccessRules {

    private static final String jpql = """
        select c from PageDirectoryClosure c
        left join fetch c.ancestorPageDirectory a
        left join fetch a.accessRules
        left join fetch a.pageDirectoryPath
        where c.descendantPageDirectoryId = :pageDirectoryId
          and c.ancestorPageDirectoryId <> c.descendantPageDirectoryId
          and exists (select r from PageDirectoryAccessRule r
                      where r.pageDirectory.pageDirectoryId = c.ancestorPageDirectoryId)
        order by c.distance desc
        """;

    public static TypedQuery<PageDirectoryClosure> getInheritedPageDirectoryAccessRules(EntityManager em, int pageDirectoryId) {
        TypedQuery<PageDirectoryClosure> query = em.createQuery(jpql, PageDirectoryClosure.class);
        query.setParameter("pageDirectoryId", pageDirectoryId);
        return query;
    }
}
```

FILE: GetInheritedPageDirectoryAccessRules.jpql | JpqlQuery
```text
select c from PageDirectoryClosure c
left join fetch c.ancestorPageDirectory a
left join fetch a.accessRules
left join fetch a.pageDirectoryPath
where c.descendantPageDirectoryId = :pageDirectoryId
  and c.ancestorPageDirectoryId <> c.descendantPageDirectoryId
  and exists (select r from PageDirectoryAccessRule r
              where r.pageDirectory.pageDirectoryId = c.ancestorPageDirectoryId)
order by c.distance desc
```

FILE: GetPageDirectoryWithAccessRules.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageDirectoryWithAccessRules {

    private static final String jpql = """
        select d from PageDirectory d
        left join fetch d.accessRules
        where d.pageDirectoryId = :pageDirectoryId
        """;

    public static TypedQuery<PageDirectory> getPageDirectoryWithAccessRules(EntityManager em, int pageDirectoryId) {
        TypedQuery<PageDirectory> query = em.createQuery(jpql, PageDirectory.class);
        query.setParameter("pageDirectoryId", pageDirectoryId);
        return query;
    }
}
```

FILE: GetPageDirectoryWithAccessRules.jpql | JpqlQuery
```text
select d from PageDirectory d
left join fetch d.accessRules
where d.pageDirectoryId = :pageDirectoryId
```

FILE: GetPageVersionForDetails.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageVersionForDetails {

    private static final String jpql = """
        select v from PageVersion v
        join fetch v.creator
        join fetch v.pageTemplate t
        join fetch v.page p
        join fetch p.creator
        left join fetch p.pageTags pt
        left join fetch pt.tag
        left join fetch v.openGraphImageAsset ia
        left join fetch ia.creator
        where t.isArchived = false
          and p.pageId = :pageId
        order by case when v.workFlowStatusId = 1 then 1 else 0 end desc,
                 case when v.workFlowStatusId = 2 then 1 else 0 end desc,
                 v.createDate desc
        """;

    public static TypedQuery<PageVersion> getPageVersionForDetails(EntityManager em, int pageId) {
        TypedQuery<PageVersion> query = em.createQuery(jpql, PageVersion.class);
        query.setParameter("pageId", pageId);
        return query;
    }
}
```

FILE: GetPageVersionForDetails.jpql | JpqlQuery
```text
select v from PageVersion v
join fetch v.creator
join fetch v.pageTemplate t
join fetch v.page p
join fetch p.creator
left join fetch p.pageTags pt
left join fetch pt.tag
left join fetch v.openGraphImageAsset ia
left join fetch ia.creator
where t.isArchived = false
  and p.pageId = :pageId
order by case when v.workFlowStatusId = 1 then 1 else 0 end desc,
         case when v.workFlowStatusId = 2 then 1 else 0 end desc,
         v.createDate desc
```

FILE: GetPageVersionForSpecificRender.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageVersionForSpecificRender {

    private static final String jpql = """
        select v from PageVersion v
        join fetch v.page p
        left join fetch v.openGraphImageAsset
        join fetch v.pageTemplate t
        left join fetch t.pageTemplateRegions
        where t.isArchived = false
          and p.pageId = :pageId
          and v.pageVersionId = :pageVersionId
        """;

    public static TypedQuery<PageVersion> getPageVersionForSpecificRender(EntityManager em, int pageId, int pageVersionId) {
        TypedQuery<PageVersion> query = em.createQuery(jpql, PageVersion.class);
        query.setParameter("pageId", pageId);
        query.setParameter("pageVersionId", pageVersionId);
        return query;
    }
}
```

FILE: GetPageVersionForSpecificRender.jpql | JpqlQuery
```text
select v from PageVersion v
join fetch v.page p
left join fetch v.openGraphImageAsset
join fetch v.pageTemplate t
left join fetch t.pageTemplateRegions
where t.isArchived = false
  and p.pageId = :pageId
  and v.pageVersionId = :pageVersionId
```

FILE: GetActivePageVersionBlocks.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetActivePageVersionBlocks {

    private static final String jpql = """
        select b from PageVersionBlock b
        where b.pageBlockType.isArchived = false
          and b.pageVersionId = :pageVersionId
        """;

    public static TypedQuery<PageVersionBlock> getActivePageVersionBlocks(EntityManager em, int pageVersionId) {
        TypedQuery<PageVersionBlock> query = em.createQuery(jpql, PageVersionBlock.class);
        query.setParameter("pageVersionId", pageVersionId);
        return query;
    }
}
```

FILE: GetActivePageVersionBlocks.jpql | JpqlQuery
```text
select b from PageVersionBlock b
where b.pageBlockType.isArchived = false
  and b.pageVersionId = :pageVersionId
```

FILE: GetPageVersionBlocksForVersions.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
import java.util.Collection;

public class GetPageVersionBlocksForVersions {

    private static final String jpql = """
        select b from PageVersionBlock b
        where b.pageBlockType.isArchived = false
          and b.pageVersionId in :pageVersionIds
        """;

    public static TypedQuery<PageVersionBlock> getPageVersionBlocksForVersions(EntityManager em, Collection<Integer> pageVersionIds) {
        TypedQuery<PageVersionBlock> query = em.createQuery(jpql, PageVersionBlock.class);
        query.setParameter("pageVersionIds", pageVersionIds);
        return query;
    }
}
```

FILE: GetPageVersionBlocksForVersions.jpql | JpqlQuery
```text
select b from PageVersionBlock b
where b.pageBlockType.isArchived = false
  and b.pageVersionId in :pageVersionIds
```

FILE: GetSpecificPageVersionSummary.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetSpecificPageVersionSummary {

    private static final String jpql = """
        select v from PageVersion v
        left join fetch v.openGraphImageAsset
        join v.pageTemplate t
        where t.isArchived = false
          and v.page.pageId = :pageId
          and v.pageVersionId = :pageVersionId
        """;

    public static TypedQuery<PageVersion> getSpecificPageVersionSummary(EntityManager em, int pageId, int pageVersionId) {
        TypedQuery<PageVersion> query = em.createQuery(jpql, PageVersion.class);
        query.setParameter("pageId", pageId);
        query.setParameter("pageVersionId", pageVersionId);
        return query;
    }
}
```

FILE: GetSpecificPageVersionSummary.jpql | JpqlQuery
```text
select v from PageVersion v
left join fetch v.openGraphImageAsset
join v.pageTemplate t
where t.isArchived = false
  and v.page.pageId = :pageId
  and v.pageVersionId = :pageVersionId
```

FILE: GetPageRouteLookupPages.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageRouteLookupPages {

    private static final String jpql = """
        select p from Page p
        left join fetch p.accessRules
        """;

    public static TypedQuery<Page> getPageRouteLookupPages(EntityManager em) {
        return em.createQuery(jpql, Page.class);
    }
}
```

FILE: GetPageRouteLookupPages.jpql | JpqlQuery
```text
select p from Page p
left join fetch p.accessRules
```

FILE: GetPageVersionRouteRows.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageVersionRouteRows {

    private static final String jpql = """
        select v.pageId, v.pageVersionId, v.title, v.workFlowStatusId, v.createDate, v.excludeFromSitemap, v.pageTemplateId
        from PageVersion v
        where v.pageTemplate.isArchived = false
        """;

    public static Query getPageVersionRouteRows(EntityManager em) {
        return em.createQuery(jpql);
    }
}
```

FILE: GetPageVersionRouteRows.jpql | JpqlQuery
```text
select v.pageId, v.pageVersionId, v.title, v.workFlowStatusId, v.createDate, v.excludeFromSitemap, v.pageTemplateId
from PageVersion v
where v.pageTemplate.isArchived = false
```

FILE: GetPageTemplateRegionCounts.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageTemplateRegionCounts {

    private static final String jpql = """
        select t.pageTemplateId,
               (select count(r) from PageTemplateRegion r where r.pageTemplate = t and r.isCustomEntityRegion = false),
               (select count(r) from PageTemplateRegion r where r.pageTemplate = t and r.isCustomEntityRegion = true)
        from PageTemplate t
        where t.isArchived = false
        """;

    public static Query getPageTemplateRegionCounts(EntityManager em) {
        return em.createQuery(jpql);
    }
}
```

FILE: GetPageTemplateRegionCounts.jpql | JpqlQuery
```text
select t.pageTemplateId,
       (select count(r) from PageTemplateRegion r where r.pageTemplate = t and r.isCustomEntityRegion = false),
       (select count(r) from PageTemplateRegion r where r.pageTemplate = t and r.isCustomEntityRegion = true)
from PageTemplate t
where t.isArchived = false
```

FILE: GetPageAccessRulesInOrder.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageAccessRulesInOrder {

    private static final String jpql = """
        select r from PageAccessRule r
        order by r.userAreaCode, r.roleId
        """;

    public static TypedQuery<PageAccessRule> getPageAccessRulesInOrder(EntityManager em) {
        return em.createQuery(jpql, PageAccessRule.class);
    }
}
```

FILE: GetPageAccessRulesInOrder.jpql | JpqlQuery
```text
select r from PageAccessRule r
order by r.userAreaCode, r.roleId
```

FILE: GetPageVersionSummariesByPageId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageVersionSummariesByPageId {

    private static final String jpql = """
        select v from PageVersion v
        left join fetch v.creator
        join fetch v.pageTemplate t
        left join fetch v.openGraphImageAsset
        where t.isArchived = false
          and v.page.pageId = :pageId
        order by case when v.workFlowStatusId = 1 then 1 else 0 end desc,
                 v.createDate desc
        """;

    public static TypedQuery<PageVersion> getPageVersionSummariesByPageId(EntityManager em, int pageId, int pageNumber, int pageSize) {
        TypedQuery<PageVersion> query = em.createQuery(jpql, PageVersion.class);
        query.setParameter("pageId", pageId);
        query.setFirstResult((pageNumber - 1) * pageSize);
        query.setMaxResults(pageSize);
        return query;
    }
}
```

FILE: GetPageVersionSummariesByPageId.jpql | JpqlQuery
```text
select v from PageVersion v
left join fetch v.creator
join fetch v.pageTemplate t
left join fetch v.openGraphImageAsset
where t.isArchived = false
  and v.page.pageId = :pageId
order by case when v.workFlowStatusId = 1 then 1 else 0 end desc,
         v.createDate desc
```

FILE: GetRoleCodes.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetRoleCodes {

    private static final String jpql = """
        select r.roleCode, r.roleId
        from Role r
        where r.roleCode is not null
        """;

    public static Query getRoleCodes(EntityManager em) {
        return em.createQuery(jpql);
    }
}
```

FILE: GetRoleCodes.jpql | JpqlQuery
```text
select r.roleCode, r.roleId
from Role r
where r.roleCode is not null
```

FILE: GetCurrentUserForUpdate.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetCurrentUserForUpdate {

    private static final String jpql = """
        select u.email, u.firstName, u.lastName
        from User u
        where u.isSystemAccount = false
          and u.deletedDate is null
          and u.deactivatedDate is null
          and u.userId = :userId
        """;

    public static Query getCurrentUserForUpdate(EntityManager em, int userId) {
        Query query = em.createQuery(jpql);
        query.setParameter("userId", userId);
        return query;
    }
}
```

FILE: GetCurrentUserForUpdate.jpql | JpqlQuery
```text
select u.email, u.firstName, u.lastName
from User u
where u.isSystemAccount = false
  and u.deletedDate is null
  and u.deactivatedDate is null
  and u.userId = :userId
```

FILE: GetPageWithTagsById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageWithTagsById {

    private static final String jpql = """
        select p from Page p
        left join fetch p.pageTags pt
        left join fetch pt.tag
        where p.pageId = :pageId
        """;

    public static TypedQuery<Page> getPageWithTagsById(EntityManager em, int pageId) {
        TypedQuery<Page> query = em.createQuery(jpql, Page.class);
        query.setParameter("pageId", pageId);
        return query;
    }
}
```

FILE: GetPageWithTagsById.jpql | JpqlQuery
```text
select p from Page p
left join fetch p.pageTags pt
left join fetch pt.tag
where p.pageId = :pageId
```

FILE: GetPageDraftVersionForUpdate.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageDraftVersionForUpdate {

    private static final String jpql = """
        select v.metaDescription, v.openGraphDescription, v.openGraphImageId, v.openGraphTitle,
               v.pageId, v.excludeFromSitemap, v.title
        from PageVersion v
        where v.pageTemplate.isArchived = false
          and v.pageId = :pageId
          and v.workFlowStatusId = 1
        """;

    public static Query getPageDraftVersionForUpdate(EntityManager em, int pageId) {
        Query query = em.createQuery(jpql);
        query.setParameter("pageId", pageId);
        return query;
    }
}
```

FILE: GetPageDraftVersionForUpdate.jpql | JpqlQuery
```text
select v.metaDescription, v.openGraphDescription, v.openGraphImageId, v.openGraphTitle,
       v.pageId, v.excludeFromSitemap, v.title
from PageVersion v
where v.pageTemplate.isArchived = false
  and v.pageId = :pageId
  and v.workFlowStatusId = 1
```

FILE: GetPageVersionBlockForUpdate.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageVersionBlockForUpdate {

    private static final String jpql = """
        select b, b.pageBlockType.fileName
        from PageVersionBlock b
        where b.pageVersionBlockId = :pageVersionBlockId
        """;

    public static Query getPageVersionBlockForUpdate(EntityManager em, int pageVersionBlockId) {
        Query query = em.createQuery(jpql);
        query.setParameter("pageVersionBlockId", pageVersionBlockId);
        return query;
    }
}
```

FILE: GetPageVersionBlockForUpdate.jpql | JpqlQuery
```text
select b, b.pageBlockType.fileName
from PageVersionBlock b
where b.pageVersionBlockId = :pageVersionBlockId
```

FILE: GetUserForUpdate.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserForUpdate {

    private static final String jpql = """
        select u from User u
        where u.deletedDate is null
          and u.isSystemAccount = false
          and u.userId = :userId
        """;

    public static TypedQuery<User> getUserForUpdate(EntityManager em, int userId) {
        TypedQuery<User> query = em.createQuery(jpql, User.class);
        query.setParameter("userId", userId);
        return query;
    }
}
```

FILE: GetUserForUpdate.jpql | JpqlQuery
```text
select u from User u
where u.deletedDate is null
  and u.isSystemAccount = false
  and u.userId = :userId
```

FILE: GetUserWithRoleAndCreator.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserWithRoleAndCreator {

    private static final String jpql = """
        select u from User u
        join fetch u.role
        left join fetch u.creator
        where u.userId = :userId
        """;

    public static TypedQuery<User> getUserWithRoleAndCreator(EntityManager em, int userId) {
        TypedQuery<User> query = em.createQuery(jpql, User.class);
        query.setParameter("userId", userId);
        return query;
    }
}
```

FILE: GetUserWithRoleAndCreator.jpql | JpqlQuery
```text
select u from User u
join fetch u.role
left join fetch u.creator
where u.userId = :userId
```

FILE: GetUserMicroSummaryById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserMicroSummaryById {

    private static final String jpql = """
        select u from User u
        where u.userId = :userId
        """;

    public static TypedQuery<User> getUserMicroSummaryById(EntityManager em, int userId) {
        TypedQuery<User> query = em.createQuery(jpql, User.class);
        query.setParameter("userId", userId);
        return query;
    }
}
```

FILE: GetUserMicroSummaryById.jpql | JpqlQuery
```text
select u from User u
where u.userId = :userId
```

FILE: GetUserMicroSummaryByEmail.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserMicroSummaryByEmail {

    private static final String jpql = """
        select u from User u
        where u.userAreaCode = :userAreaCode
          and u.email = :email
        """;

    public static TypedQuery<User> getUserMicroSummaryByEmail(EntityManager em, String userAreaCode, String email) {
        TypedQuery<User> query = em.createQuery(jpql, User.class);
        query.setParameter("userAreaCode", userAreaCode);
        query.setParameter("email", email);
        return query;
    }
}
```

FILE: GetUserMicroSummaryByEmail.jpql | JpqlQuery
```text
select u from User u
where u.userAreaCode = :userAreaCode
  and u.email = :email
```

FILE: GetUserMicroSummaryByUsername.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserMicroSummaryByUsername {

    private static final String jpql = """
        select u from User u
        where u.userAreaCode = :userAreaCode
          and u.uniqueUsername = :uniqueUsername
        """;

    public static TypedQuery<User> getUserMicroSummaryByUsername(EntityManager em, String userAreaCode, String uniqueUsername) {
        TypedQuery<User> query = em.createQuery(jpql, User.class);
        query.setParameter("userAreaCode", userAreaCode);
        query.setParameter("uniqueUsername", uniqueUsername);
        return query;
    }
}
```

FILE: GetUserMicroSummaryByUsername.jpql | JpqlQuery
```text
select u from User u
where u.userAreaCode = :userAreaCode
  and u.uniqueUsername = :uniqueUsername
```

FILE: GetUserEmailById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetUserEmailById {

    private static final String jpql = """
        select u.email from User u
        where u.userId = :userId
        """;

    public static Query getUserEmailById(EntityManager em, int userId) {
        Query query = em.createQuery(jpql);
        query.setParameter("userId", userId);
        return query;
    }
}
```

FILE: GetUserEmailById.jpql | JpqlQuery
```text
select u.email from User u
where u.userId = :userId
```

FILE: GetLatestPageSummaries.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
import java.util.Collection;

public class GetLatestPageSummaries {

    private static final String jpql = """
        select p from PagePublishStatusQuery q
        join q.page p
        join fetch p.creator
        where q.publishStatusQueryId = 1
          and q.pageVersion.pageTemplate.isArchived = false
          and q.pageId in :pageIds
        """;

    public static TypedQuery<Page> getLatestPageSummaries(EntityManager em, Collection<Integer> pageIds) {
        TypedQuery<Page> query = em.createQuery(jpql, Page.class);
        query.setParameter("pageIds", pageIds);
        return query;
    }
}
```

FILE: GetLatestPageSummaries.jpql | JpqlQuery
```text
select p from PagePublishStatusQuery q
join q.page p
join fetch p.creator
where q.publishStatusQueryId = 1
  and q.pageVersion.pageTemplate.isArchived = false
  and q.pageId in :pageIds
```

FILE: GetPageTemplateWithRegions.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageTemplateWithRegions {

    private static final String jpql = """
        select t from PageTemplate t
        left join fetch t.pageTemplateRegions
        where t.pageTemplateId = :pageTemplateId
        """;

    public static TypedQuery<PageTemplate> getPageTemplateWithRegions(EntityManager em, int pageTemplateId) {
        TypedQuery<PageTemplate> query = em.createQuery(jpql, PageTemplate.class);
        query.setParameter("pageTemplateId", pageTemplateId);
        return query;
    }
}
```

FILE: GetPageTemplateWithRegions.jpql | JpqlQuery
```text
select t from PageTemplate t
left join fetch t.pageTemplateRegions
where t.pageTemplateId = :pageTemplateId
```

FILE: CountPagesUsingTemplate.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class CountPagesUsingTemplate {

    private static final String jpql = """
        select count(distinct v.page.pageId)
        from PageVersion v
        where v.pageTemplate.pageTemplateId = :pageTemplateId
        """;

    public static Query countPagesUsingTemplate(EntityManager em, int pageTemplateId) {
        Query query = em.createQuery(jpql);
        query.setParameter("pageTemplateId", pageTemplateId);
        return query;
    }
}
```

FILE: CountPagesUsingTemplate.jpql | JpqlQuery
```text
select count(distinct v.page.pageId)
from PageVersion v
where v.pageTemplate.pageTemplateId = :pageTemplateId
```

FILE: GetPageVersionBlockEntityRows.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;
import java.util.Collection;

public class GetPageVersionBlockEntityRows {

    private static final String jpql = """
        select b.pageVersionBlockId, v.pageId, v.title,
               (select count(q) from PagePublishStatusQuery q where q.pageVersion = v)
        from PageVersionBlock b
        join b.pageVersion v
        where b.pageBlockType.isArchived = false
          and b.pageVersionBlockId in :pageVersionBlockIds
        """;

    public static Query getPageVersionBlockEntityRows(EntityManager em, Collection<Integer> pageVersionBlockIds) {
        Query query = em.createQuery(jpql);
        query.setParameter("pageVersionBlockIds", pageVersionBlockIds);
        return query;
    }
}
```

FILE: GetPageVersionBlockEntityRows.jpql | JpqlQuery
```text
select b.pageVersionBlockId, v.pageId, v.title,
       (select count(q) from PagePublishStatusQuery q where q.pageVersion = v)
from PageVersionBlock b
join b.pageVersion v
where b.pageBlockType.isArchived = false
  and b.pageVersionBlockId in :pageVersionBlockIds
```

FILE: GetPageVersionEntityRows.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;
import java.util.Collection;

public class GetPageVersionEntityRows {

    private static final String jpql = """
        select v.pageVersionId, v.pageId, v.title,
               (select count(q) from PagePublishStatusQuery q where q.pageVersion = v)
        from PageVersion v
        where v.pageVersionId in :pageVersionIds
        """;

    public static Query getPageVersionEntityRows(EntityManager em, Collection<Integer> pageVersionIds) {
        Query query = em.createQuery(jpql);
        query.setParameter("pageVersionIds", pageVersionIds);
        return query;
    }
}
```

FILE: GetPageVersionEntityRows.jpql | JpqlQuery
```text
select v.pageVersionId, v.pageId, v.title,
       (select count(q) from PagePublishStatusQuery q where q.pageVersion = v)
from PageVersion v
where v.pageVersionId in :pageVersionIds
```

FILE: GetPageVersionBlockForRender.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageVersionBlockForRender {

    private static final String jpql = """
        select b, b.pageBlockType.fileName
        from PageVersionBlock b
        where b.pageBlockType.isArchived = false
          and b.pageVersionBlockId = :pageVersionBlockId
        """;

    public static Query getPageVersionBlockForRender(EntityManager em, int pageVersionBlockId) {
        Query query = em.createQuery(jpql);
        query.setParameter("pageVersionBlockId", pageVersionBlockId);
        return query;
    }
}
```

FILE: GetPageVersionBlockForRender.jpql | JpqlQuery
```text
select b, b.pageBlockType.fileName
from PageVersionBlock b
where b.pageBlockType.isArchived = false
  and b.pageVersionBlockId = :pageVersionBlockId
```

FILE: GetOrderedPageVersionBlockIds.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetOrderedPageVersionBlockIds {

    private static final String jpql = """
        select b.pageVersionBlockId
        from PageVersionBlock b
        where b.pageBlockType.isArchived = false
          and b.pageVersionId = :pageVersionId
          and b.pageTemplateRegionId = :pageTemplateRegionId
        order by b.ordering
        """;

    public static Query getOrderedPageVersionBlockIds(EntityManager em, int pageVersionId, int pageTemplateRegionId) {
        Query query = em.createQuery(jpql);
        query.setParameter("pageVersionId", pageVersionId);
        query.setParameter("pageTemplateRegionId", pageTemplateRegionId);
        return query;
    }
}
```

FILE: GetOrderedPageVersionBlockIds.jpql | JpqlQuery
```text
select b.pageVersionBlockId
from PageVersionBlock b
where b.pageBlockType.isArchived = false
  and b.pageVersionId = :pageVersionId
  and b.pageTemplateRegionId = :pageTemplateRegionId
order by b.ordering
```

FILE: GetPageRegionsForVersion.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageRegionsForVersion {

    private static final String jpql = """
        select r.pageTemplateRegionId, r.name
        from PageVersion v
        join v.pageTemplate t
        join t.pageTemplateRegions r
        where t.isArchived = false
          and v.pageVersionId = :pageVersionId
          and r.isCustomEntityRegion = false
        order by r.updateDate
        """;

    public static Query getPageRegionsForVersion(EntityManager em, int pageVersionId) {
        Query query = em.createQuery(jpql);
        query.setParameter("pageVersionId", pageVersionId);
        return query;
    }
}
```

FILE: GetPageRegionsForVersion.jpql | JpqlQuery
```text
select r.pageTemplateRegionId, r.name
from PageVersion v
join v.pageTemplate t
join t.pageTemplateRegions r
where t.isArchived = false
  and v.pageVersionId = :pageVersionId
  and r.isCustomEntityRegion = false
order by r.updateDate
```

FILE: GetPageDirectoryTreeRows.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageDirectoryTreeRows {

    private static final String jpql = """
        select d, c, (select count(p) from Page p where p.pageDirectory = d)
        from PageDirectory d
        join d.creator c
        """;

    public static Query getPageDirectoryTreeRows(EntityManager em) {
        return em.createQuery(jpql);
    }
}
```

FILE: GetPageDirectoryTreeRows.jpql | JpqlQuery
```text
select d, c, (select count(p) from Page p where p.pageDirectory = d)
from PageDirectory d
join d.creator c
```

FILE: GetPageDirectorySummariesByIds.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;
import java.util.Collection;

public class GetPageDirectorySummariesByIds {

    private static final String jpql = """
        select d.pageDirectoryId, coalesce(d.name, d.urlPath)
        from PageDirectory d
        where d.pageDirectoryId in :pageDirectoryIds
        """;

    public static Query getPageDirectorySummariesByIds(EntityManager em, Collection<Integer> pageDirectoryIds) {
        Query query = em.createQuery(jpql);
        query.setParameter("pageDirectoryIds", pageDirectoryIds);
        return query;
    }
}
```

FILE: GetPageDirectorySummariesByIds.jpql | JpqlQuery
```text
select d.pageDirectoryId, coalesce(d.name, d.urlPath)
from PageDirectory d
where d.pageDirectoryId in :pageDirectoryIds
```

FILE: GetPageDirectoryById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageDirectoryById {

    private static final String jpql = """
        select d from PageDirectory d
        where d.pageDirectoryId = :pageDirectoryId
        """;

    public static TypedQuery<PageDirectory> getPageDirectoryById(EntityManager em, int pageDirectoryId) {
        TypedQuery<PageDirectory> query = em.createQuery(jpql, PageDirectory.class);
        query.setParameter("pageDirectoryId", pageDirectoryId);
        return query;
    }
}
```

FILE: GetPageDirectoryById.jpql | JpqlQuery
```text
select d from PageDirectory d
where d.pageDirectoryId = :pageDirectoryId
```

REPORT:

```json
{
  "model": "Claude, a large language model by Anthropic (exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "CofoundryDbContext has no file of its own: the DbSets become the entity classes, and the EntityManager replaces the context. The configuration classes (*Map.cs) have no file: their table names, keys, lengths and relations went into the annotations and the JPQL. No persistence.xml or configuration is produced.",
    "Every @Table carries the schema placeholder {{schema}}. The table User is a T-SQL reserved word, so its name is given in backticks, which Hibernate renders quoted for SQL Server.",
    "DateTime maps to java.time.LocalDateTime (datetime2); the IsUtc conversions are not translated and the stored values are assumed to be UTC by convention.",
    "int identity keys use GenerationType.IDENTITY. Keys that the source marks ValueGeneratedNever, and the non-identity key of UserArea and PageDirectoryPath, have no generation strategy.",
    "Composite keys use @IdClass with a nested public static class Pk (equals and hashCode included) inside the entity file, so no extra file is needed.",
    "Every foreign key is mapped twice: a scalar with insertable=false, updatable=false and a ManyToOne association that carries the writes. Where the foreign key is part of the key, the association is read-only and the scalar is the writable key field.",
    "Collections are java.util.Set, not List, to avoid MultipleBagFetchException when two collections are fetched in one query; Hibernate 6 removes the duplicates that fetch joins produce, so no DISTINCT is written.",
    "All ManyToOne and OneToOne associations are LAZY; the fetch joins of each query load what the source loads with Include.",
    "Lengths, nullability and max-length settings, and the IsCharType, IsNVarCharMaxType and ValueGeneratedNever settings, are not mapped (no DDL is created). Char columns are String fields; comparisons rely on SQL Server char semantics.",
    "The EF trigger declarations (HasTrigger) are not mapped; the triggers stay in the database.",
    "PageGroup.ParentGroupId is mapped to the column ParentPageGroupId, as the excerpt's correction states.",
    "AsNoTracking has no JPA counterpart in the query files; the caller may use a read-only session or hint if it needs that behaviour.",
    "WorkFlowStatus.Draft is taken as 1 and WorkFlowStatus.Published as 2, and PublishStatusQuery.Latest as 1; these enum values are not in the excerpt and must be checked against the enums.",
    "Queries that return rows of several entities or of scalars are returned as jakarta.persistence.Query, and the caller reads Object[] rows in the order of the select list. Boolean results of the source (IsPreviousVersion, HasPageRegions, HasCustomEntityRegions) are returned as counts; the caller compares them with zero.",
    "Single-result queries return TypedQuery without setMaxResults, so the caller calls getSingleResult or takes the first element of getResultList. Only the paged query sets first result and max results; its pageNumber is 1-based and pageSize is the page size, both assumed.",
    "The status-dependent branches of GetPageRenderDetailsById, GetPageRenderDetailsByIdRange and GetPageRenderSummaryById (FilterByStatus with its publish-date rule) are not translated because the excerpt does not contain that filter; the specific-version branches are translated.",
    "The count query of ToPagedResultAsync in GetPageVersionSummariesByPageId is not translated; only the page query is. CountPagesUsingTemplate is the translation of the CountAsync in GetPageTemplateDetailsById.",
    "The regions query that the excerpt left out of GetPageRegionDetailsByPageVersionId is translated as GetPageRegionsForVersion, since the JPQL path it needs is expressible.",
    "The in-memory work of the handlers (mapping, GroupBy, dictionaries, OrderByLatest, role-code dictionaries, custom template lookup, route assembly) is not in the queries; it belongs to the caller. The CustomTemplate lookup of GetPageVersionBlockRenderDetails is left out because it works on a summary object outside the excerpt.",
    "Business methods of the entities are translated only where they need nothing outside the excerpt (PageTemplate.isCustomEntityTemplate, User.isEnabled, User.canSignIn). Role.IsAnonymousRole and IsSuperAdminRole depend on constants of classes outside the excerpt, and Permission.GetUniqueCode, GetRequiredUniqueCode and the GetId members of the interfaces are not translated.",
    "The writes of the handlers (RehashPasswordIfNeeded and its helper) and the query HasExceededMaxAuthenticationAttemptsQuery, which is not in the input, are not translated.",
    "The query methods take the entity manager first and then the source's parameters under their source names where the source has a name (userAreaCode, uniqueUsername, email, pageId, pageVersionId, pageVersionBlockId, pageDirectoryId, pageDirectoryIds, pageIds, pageVersionIds, pageVersionBlockIds, userId, pageTemplateId, pageTemplateRegionId, pageNumber, pageSize). The Java names of the id parameters of the update handlers are the names of the id they load.",
    "Some queries are shared where two handlers run the same query: GetPageWithAccessRules (page access details and page access command), GetPageDirectoryWithAccessRules, GetUserWithRoleAndCreator (user details and user summary), GetActivePageVersionBlocks (render and region details)."
  ]
}
```