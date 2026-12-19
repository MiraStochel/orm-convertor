FILE: EmailDomain.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import org.hibernate.annotations.JdbcTypeCode;
import org.hibernate.type.SqlTypes;
import java.time.LocalDateTime;
import java.util.HashSet;
import java.util.Set;

@Entity
@Table(name = "EmailDomain", schema = "{{schema}}")
public class EmailDomain {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int emailDomainId;

    @Column(length = 255)
    private String name;

    private byte[] nameHash;

    private LocalDateTime createDate;

    @OneToMany(mappedBy = "emailDomain")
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
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import org.hibernate.annotations.JdbcTypeCode;
import org.hibernate.type.SqlTypes;
import java.time.LocalDateTime;
import java.util.HashSet;
import java.util.Set;

@Entity
@Table(name = "ImageAsset", schema = "{{schema}}")
public class ImageAsset {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int imageAssetId;

    @Column(length = 130)
    private String fileName;

    @Column(length = 50)
    private String fileNameOnDisk;

    @Column(length = 30)
    private String fileExtension;

    @JdbcTypeCode(SqlTypes.CHAR)
    @Column(length = 6)
    private String verificationToken;

    private int widthInPixels;
    private int heightInPixels;

    @Column(name = "ImageCropAnchorLocationId")
    private Integer defaultAnchorLocation;

    @Column(length = 130)
    private String title;

    private long fileSizeInBytes;
    private LocalDateTime fileUpdateDate;
    private LocalDateTime createDate;

    private int creatorId;
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User creator;

    private LocalDateTime updateDate;

    private int updaterId;
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "UpdaterId", insertable = false, updatable = false)
    private User updater;

    @OneToMany(mappedBy = "imageAsset")
    private Set<ImageAssetGroupItem> imageAssetGroupItems = new HashSet<>();

    @OneToMany(mappedBy = "imageAsset")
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
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.HashSet;
import java.util.Set;

@Entity
@Table(name = "ImageAssetGroup", schema = "{{schema}}")
public class ImageAssetGroup {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int imageAssetGroupId;

    @Column(length = 64)
    private String groupName;

    private Integer parentImageAssetGroupId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "ParentImageAssetGroupId", insertable = false, updatable = false)
    private ImageAssetGroup parentImageAssetGroup;

    private LocalDateTime createDate;

    private int creatorId;
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User creator;

    @OneToMany(mappedBy = "imageAssetGroup")
    private Set<ImageAssetGroupItem> imageAssetGroupItems = new HashSet<>();

    @OneToMany(mappedBy = "parentImageAssetGroup")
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

    private int creatorId;
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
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

    private int creatorId;
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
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
import java.util.HashSet;
import java.util.Set;

@Entity
@Table(name = "Locale", schema = "{{schema}}")
public class Locale {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int localeId;

    private Integer parentLocaleId;
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "ParentLocaleId", insertable = false, updatable = false)
    private Locale parentLocale;

    @Column(length = 16)
    private String ietfLanguageTag;

    @Column(length = 64)
    private String localeName;

    private boolean isActive;

    @OneToMany(mappedBy = "parentLocale")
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
    public boolean getIsActive() { return isActive; }
    public void setIsActive(boolean isActive) { this.isActive = isActive; }
    public Set<Locale> getChildLocales() { return childLocales; }
    public void setChildLocales(Set<Locale> childLocales) { this.childLocales = childLocales; }
}
```

FILE: Page.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import org.hibernate.annotations.JdbcTypeCode;
import org.hibernate.type.SqlTypes;
import java.time.LocalDateTime;
import java.util.HashSet;
import java.util.Set;

@Entity
@Table(name = "Page", schema = "{{schema}}")
public class Page {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int pageId;

    private int pageDirectoryId;
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageDirectoryId", insertable = false, updatable = false)
    private PageDirectory pageDirectory;

    private Integer localeId;
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "LocaleId", insertable = false, updatable = false)
    private Locale locale;

    @Column(length = 200)
    private String urlPath;

    private int pageTypeId;

    @JdbcTypeCode(SqlTypes.VARCHAR)
    @Column(length = 6)
    private String customEntityDefinitionCode;

    @JdbcTypeCode(SqlTypes.VARCHAR)
    @Column(length = 1)
    private String publishStatusCode;

    private LocalDateTime publishDate;
    private LocalDateTime lastPublishDate;
    private int accessRuleViolationActionId;
    private String userAreaCodeForSignInRedirect;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "UserAreaCodeForSignInRedirect", insertable = false, updatable = false)
    private UserArea userAreaForSignInRedirect;

    private LocalDateTime createDate;

    private int creatorId;
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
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
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import org.hibernate.annotations.JdbcTypeCode;
import org.hibernate.type.SqlTypes;
import java.time.LocalDateTime;

@Entity
@Table(name = "PageAccessRule", schema = "{{schema}}")
public class PageAccessRule {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int pageAccessRuleId;

    private int pageId;
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageId", insertable = false, updatable = false)
    private Page page;

    @JdbcTypeCode(SqlTypes.CHAR)
    @Column(length = 3)
    private String userAreaCode;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "UserAreaCode", insertable = false, updatable = false)
    private UserArea userArea;

    private Integer roleId;
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "RoleId", insertable = false, updatable = false)
    private Role role;

    private LocalDateTime createDate;

    private int creatorId;
    @ManyToOne(fetch = FetchType.LAZY)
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
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import org.hibernate.annotations.JdbcTypeCode;
import org.hibernate.type.SqlTypes;
import java.time.LocalDateTime;
import java.util.HashSet;
import java.util.Set;

@Entity
@Table(name = "PageBlockType", schema = "{{schema}}")
public class PageBlockType {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int pageBlockTypeId;

    @Column(length = 50)
    private String name;

    @JdbcTypeCode(SqlTypes.LONGNVARCHAR)
    private String description;

    @Column(length = 50)
    private String fileName;

    private boolean isArchived;
    private LocalDateTime createDate;
    private LocalDateTime updateDate;

    @OneToMany(mappedBy = "pageBlockType")
    private Set<PageBlockTypeTemplate> pageBlockTemplates = new HashSet<>();

    @OneToMany(mappedBy = "pageBlockType")
    private Set<PageVersionBlock> pageVersionBlocks = new HashSet<>();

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
    public Set<PageBlockTypeTemplate> getPageBlockTemplates() { return pageBlockTemplates; }
    public void setPageBlockTemplates(Set<PageBlockTypeTemplate> pageBlockTemplates) { this.pageBlockTemplates = pageBlockTemplates; }
    public Set<PageVersionBlock> getPageVersionBlocks() { return pageVersionBlocks; }
    public void setPageVersionBlocks(Set<PageVersionBlock> pageVersionBlocks) { this.pageVersionBlocks = pageVersionBlocks; }
}
```

FILE: PageBlockTypeTemplate.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import org.hibernate.annotations.JdbcTypeCode;
import org.hibernate.type.SqlTypes;
import java.time.LocalDateTime;

@Entity
@Table(name = "PageBlockTypeTemplate", schema = "{{schema}}")
public class PageBlockTypeTemplate {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int pageBlockTypeTemplateId;

    private int pageBlockTypeId;
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageBlockTypeId", insertable = false, updatable = false)
    private PageBlockType pageBlockType;

    @Column(length = 50)
    private String name;

    @JdbcTypeCode(SqlTypes.LONGNVARCHAR)
    private String description;

    @Column(length = 50)
    private String fileName;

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
import java.util.HashSet;
import java.util.Set;

@Entity
@Table(name = "PageDirectory", schema = "{{schema}}")
public class PageDirectory {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int pageDirectoryId;

    private Integer parentPageDirectoryId;
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "ParentPageDirectoryId", insertable = false, updatable = false)
    private PageDirectory parentPageDirectory;

    @Column(length = 200)
    private String name;

    @Column(length = 200)
    private String urlPath;

    private int accessRuleViolationActionId;
    private String userAreaCodeForSignInRedirect;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "UserAreaCodeForSignInRedirect", insertable = false, updatable = false)
    private UserArea userAreaForSignInRedirect;

    private LocalDateTime createDate;

    private int creatorId;
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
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
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import org.hibernate.annotations.JdbcTypeCode;
import org.hibernate.type.SqlTypes;
import java.time.LocalDateTime;

@Entity
@Table(name = "PageDirectoryAccessRule", schema = "{{schema}}")
public class PageDirectoryAccessRule {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int pageDirectoryAccessRuleId;

    private int pageDirectoryId;
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageDirectoryId", insertable = false, updatable = false)
    private PageDirectory pageDirectory;

    @JdbcTypeCode(SqlTypes.CHAR)
    @Column(length = 3)
    private String userAreaCode;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "UserAreaCode", insertable = false, updatable = false)
    private UserArea userArea;

    private Integer roleId;
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "RoleId", insertable = false, updatable = false)
    private Role role;

    private LocalDateTime createDate;

    private int creatorId;
    @ManyToOne(fetch = FetchType.LAZY)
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
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.io.Serializable;
import java.util.Objects;

@Entity
@Table(name = "PageDirectoryClosure", schema = "{{schema}}")
@IdClass(PageDirectoryClosure.Key.class)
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
    private int pageDirectoryLocaleId;

    private int pageDirectoryId;
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageDirectoryId", insertable = false, updatable = false)
    private PageDirectory pageDirectory;

    private int localeId;
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "LocaleId", insertable = false, updatable = false)
    private Locale locale;

    @Column(length = 64)
    private String urlPath;

    private LocalDateTime createDate;

    private int creatorId;
    @ManyToOne(fetch = FetchType.LAZY)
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
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import org.hibernate.annotations.JdbcTypeCode;
import org.hibernate.type.SqlTypes;

@Entity
@Table(name = "PageDirectoryPath", schema = "{{schema}}")
public class PageDirectoryPath {
    @Id
    private int pageDirectoryId;

    @OneToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageDirectoryId", insertable = false, updatable = false)
    private PageDirectory pageDirectory;

    private int depth;

    @JdbcTypeCode(SqlTypes.LONGNVARCHAR)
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
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.HashSet;
import java.util.Set;

@Entity
@Table(name = "PageGroup", schema = "{{schema}}")
public class PageGroup {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int pageGroupId;

    @Column(length = 64)
    private String groupName;

    @Column(name = "ParentPageGroupId")
    private Integer parentGroupId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "ParentPageGroupId", insertable = false, updatable = false)
    private PageGroup parentPageGroup;

    private LocalDateTime createDate;

    private int creatorId;
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User creator;

    @OneToMany(mappedBy = "pageGroup")
    private Set<PageGroupItem> pageGroupItems = new HashSet<>();

    @OneToMany(mappedBy = "parentPageGroup")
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

    private int creatorId;
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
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
    private int pageId;
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageId", insertable = false, updatable = false)
    private Page page;

    @Id
    private short publishStatusQueryId;

    private int pageVersionId;
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageVersionId", insertable = false, updatable = false)
    private PageVersion pageVersion;

    public int getPageId() { return pageId; }
    public void setPageId(int pageId) { this.pageId = pageId; }
    public Page getPage() { return page; }
    public void setPage(Page page) { this.page = page; }
    public short getPublishStatusQueryId() { return publishStatusQueryId; }
    public void setPublishStatusQueryId(short publishStatusQueryId) { this.publishStatusQueryId = publishStatusQueryId; }
    public int getPageVersionId() { return pageVersionId; }
    public void setPageVersionId(int pageVersionId) { this.pageVersionId = pageVersionId; }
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

    private int creatorId;
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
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
import org.hibernate.annotations.JdbcTypeCode;
import org.hibernate.type.SqlTypes;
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

    @Column(length = 100)
    private String fileName;

    @Column(length = 100)
    private String name;

    @Column(length = 400)
    private String fullPath;

    @JdbcTypeCode(SqlTypes.LONGNVARCHAR)
    private String description;

    @Column(length = 6)
    private String customEntityDefinitionCode;

    @Column(length = 400)
    private String customEntityModelType;

    private boolean isArchived;
    private LocalDateTime createDate;
    private LocalDateTime updateDate;

    @OneToMany(mappedBy = "pageTemplate")
    private Set<PageTemplateRegion> pageTemplateRegions = new HashSet<>();

    @OneToMany(mappedBy = "pageTemplate")
    private Set<PageVersion> pageVersions = new HashSet<>();

    public int getPageTemplateId() { return pageTemplateId; }
    public void setPageTemplateId(int pageTemplateId) { this.pageTemplateId = pageTemplateId; }
    public int getPageTypeId() { return pageTypeId; }
    public void setPageTypeId(int pageTypeId) { this.pageTypeId = pageTypeId; }
    public String getFileName() { return fileName; }
    public void setFileName(String fileName) { this.fileName = fileName; }
    public String getName() { return name; }
    public void setName(String name) { this.name = name; }
    public String getFullPath() { return fullPath; }
    public void setFullPath(String fullPath) { this.fullPath = fullPath; }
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
    public Set<PageTemplateRegion> getPageTemplateRegions() { return pageTemplateRegions; }
    public void setPageTemplateRegions(Set<PageTemplateRegion> pageTemplateRegions) { this.pageTemplateRegions = pageTemplateRegions; }
    public Set<PageVersion> getPageVersions() { return pageVersions; }
    public void setPageVersions(Set<PageVersion> pageVersions) { this.pageVersions = pageVersions; }
}
```

FILE: PageTemplateRegion.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.HashSet;
import java.util.Set;

@Entity
@Table(name = "PageTemplateRegion", schema = "{{schema}}")
public class PageTemplateRegion {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int pageTemplateRegionId;

    private int pageTemplateId;
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageTemplateId", insertable = false, updatable = false)
    private PageTemplate pageTemplate;

    @Column(length = 50)
    private String name;

    private boolean isCustomEntityRegion;
    private LocalDateTime createDate;
    private LocalDateTime updateDate;

    @OneToMany(mappedBy = "pageTemplateRegion")
    private Set<PageVersionBlock> pageVersionBlocks = new HashSet<>();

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
    public Set<PageVersionBlock> getPageVersionBlocks() { return pageVersionBlocks; }
    public void setPageVersionBlocks(Set<PageVersionBlock> pageVersionBlocks) { this.pageVersionBlocks = pageVersionBlocks; }
}
```

FILE: PageVersion.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import org.hibernate.annotations.JdbcTypeCode;
import org.hibernate.type.SqlTypes;
import java.time.LocalDateTime;
import java.util.HashSet;
import java.util.Set;

@Entity
@Table(name = "PageVersion", schema = "{{schema}}")
public class PageVersion {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int pageVersionId;

    private int pageId;
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageId", insertable = false, updatable = false)
    private Page page;

    private int pageTemplateId;
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageTemplateId", insertable = false, updatable = false)
    private PageTemplate pageTemplate;

    private int displayVersion;

    @Column(length = 300)
    private String title;

    @Column(length = 300)
    private String metaDescription;

    private int workFlowStatusId;
    private boolean excludeFromSitemap;

    @Column(length = 300)
    private String openGraphTitle;

    private String openGraphDescription;

    private Integer openGraphImageId;
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "OpenGraphImageId", insertable = false, updatable = false)
    private ImageAsset openGraphImageAsset;

    private LocalDateTime createDate;

    private int creatorId;
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User creator;

    @OneToMany(mappedBy = "pageVersion")
    private Set<PagePublishStatusQuery> pagePublishStatusQueries = new HashSet<>();

    @OneToMany(mappedBy = "pageVersion")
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
    public Set<PagePublishStatusQuery> getPagePublishStatusQueries() { return pagePublishStatusQueries; }
    public void setPagePublishStatusQueries(Set<PagePublishStatusQuery> pagePublishStatusQueries) { this.pagePublishStatusQueries = pagePublishStatusQueries; }
    public Set<PageVersionBlock> getPageVersionBlocks() { return pageVersionBlocks; }
    public void setPageVersionBlocks(Set<PageVersionBlock> pageVersionBlocks) { this.pageVersionBlocks = pageVersionBlocks; }
}
```

FILE: PageVersionBlock.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import org.hibernate.annotations.JdbcTypeCode;
import org.hibernate.type.SqlTypes;
import java.time.LocalDateTime;

@Entity
@Table(name = "PageVersionBlock", schema = "{{schema}}")
public class PageVersionBlock {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int pageVersionBlockId;

    private int pageVersionId;
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageVersionId", insertable = false, updatable = false)
    private PageVersion pageVersion;

    private int pageTemplateRegionId;
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageTemplateRegionId", insertable = false, updatable = false)
    private PageTemplateRegion pageTemplateRegion;

    private int pageBlockTypeId;
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageBlockTypeId", insertable = false, updatable = false)
    private PageBlockType pageBlockType;

    @JdbcTypeCode(SqlTypes.LONGNVARCHAR)
    private String serializedData;

    private int ordering;

    private Integer pageBlockTypeTemplateId;
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageBlockTypeTemplateId", insertable = false, updatable = false)
    private PageBlockTypeTemplate pageBlockTypeTemplate;

    private LocalDateTime createDate;

    private int creatorId;
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User creator;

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
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import org.hibernate.annotations.JdbcTypeCode;
import org.hibernate.type.SqlTypes;
import java.util.HashSet;
import java.util.Set;

@Entity
@Table(name = "Permission", schema = "{{schema}}")
public class Permission {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int permissionId;

    @JdbcTypeCode(SqlTypes.CHAR)
    @Column(length = 6)
    private String entityDefinitionCode;

    @JdbcTypeCode(SqlTypes.CHAR)
    @Column(length = 6)
    private String permissionCode;

    @OneToMany(mappedBy = "permission")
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
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import org.hibernate.annotations.JdbcTypeCode;
import org.hibernate.type.SqlTypes;
import java.util.HashSet;
import java.util.Set;

@Entity
@Table(name = "Role", schema = "{{schema}}")
public class Role {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int roleId;

    @Column(length = 50)
    private String title;

    @JdbcTypeCode(SqlTypes.CHAR)
    @Column(length = 3)
    private String roleCode;

    @JdbcTypeCode(SqlTypes.CHAR)
    @Column(length = 3)
    private String userAreaCode;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "UserAreaCode", insertable = false, updatable = false)
    private UserArea userArea;

    @OneToMany(mappedBy = "role")
    private Set<RolePermission> rolePermissions = new HashSet<>();

    @OneToMany(mappedBy = "role")
    private Set<PageAccessRule> pageAccessRules = new HashSet<>();

    @OneToMany(mappedBy = "role")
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
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.io.Serializable;
import java.util.Objects;

@Entity
@Table(name = "RolePermission", schema = "{{schema}}")
@IdClass(RolePermission.Key.class)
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

    public int getRoleId() { return roleId; }
    public void setRoleId(int roleId) { this.roleId = roleId; }
    public Role getRole() { return role; }
    public void setRole(Role role) { this.role = role; }
    public int getPermissionId() { return permissionId; }
    public void setPermissionId(int permissionId) { this.permissionId = permissionId; }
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
    private int tagId;

    @Column(length = 32)
    private String tagText;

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
import org.hibernate.annotations.JdbcTypeCode;
import org.hibernate.type.SqlTypes;
import java.time.LocalDateTime;

@Entity
@Table(name = "User", schema = "{{schema}}")
public class User {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int userId;

    @Column(length = 32)
    private String firstName;

    @Column(length = 32)
    private String lastName;

    @Column(length = 150)
    private String displayName;

    @Column(length = 150)
    private String email;

    @Column(length = 150)
    private String uniqueEmail;

    private Integer emailDomainId;
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "EmailDomainId", insertable = false, updatable = false)
    private EmailDomain emailDomain;

    @JdbcTypeCode(SqlTypes.LONGNVARCHAR)
    private String password;

    private Integer passwordHashVersion;

    @JdbcTypeCode(SqlTypes.LONGNVARCHAR)
    private String securityStamp;

    @Column(length = 150)
    private String username;

    @Column(length = 150)
    private String uniqueUsername;

    private LocalDateTime deletedDate;
    private LocalDateTime deactivatedDate;
    private LocalDateTime lastPasswordChangeDate;
    private LocalDateTime lastSignInDate;
    private LocalDateTime previousSignInDate;
    private boolean requirePasswordChange;

    private int roleId;
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "RoleId", insertable = false, updatable = false)
    private Role role;

    @JdbcTypeCode(SqlTypes.CHAR)
    @Column(length = 3)
    private String userAreaCode;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "UserAreaCode", insertable = false, updatable = false)
    private UserArea userArea;

    private boolean isSystemAccount;
    private LocalDateTime accountVerifiedDate;
    private LocalDateTime createDate;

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
    public String getUsername() { return username; }
    public void setUsername(String username) { this.username = username; }
    public String getUniqueUsername() { return uniqueUsername; }
    public void setUniqueUsername(String uniqueUsername) { this.uniqueUsername = uniqueUsername; }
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
    public boolean getIsSystemAccount() { return isSystemAccount; }
    public void setIsSystemAccount(boolean isSystemAccount) { this.isSystemAccount = isSystemAccount; }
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
import org.hibernate.annotations.JdbcTypeCode;
import org.hibernate.type.SqlTypes;
import java.util.HashSet;
import java.util.Set;

@Entity
@Table(name = "UserArea", schema = "{{schema}}")
public class UserArea {
    @Id
    @JdbcTypeCode(SqlTypes.CHAR)
    @Column(length = 3)
    private String userAreaCode;

    @Column(length = 20)
    private String name;

    @OneToMany(mappedBy = "userArea")
    private Set<User> users = new HashSet<>();

    @OneToMany(mappedBy = "userArea")
    private Set<PageAccessRule> pageAccessRules = new HashSet<>();

    @OneToMany(mappedBy = "userArea")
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

FILE: AuthenticateUserCredentialsGetUser.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AuthenticateUserCredentialsGetUser {
    public static TypedQuery<User> authenticateUserCredentialsGetUser(EntityManager em, String userAreaCode, String uniqueUsername) {
        String jpql = """
            select u from User u
            where u.userAreaCode = :userAreaCode
              and u.isSystemAccount = false
              and u.deletedDate is null
              and u.deactivatedDate is null
              and u.uniqueUsername = :uniqueUsername
            """;
        return em.createQuery(jpql, User.class)
                .setParameter("userAreaCode", userAreaCode)
                .setParameter("uniqueUsername", uniqueUsername);
    }
}
```

FILE: authenticateUserCredentialsGetUser.jpql | JpqlQuery
```
select u from User u
where u.userAreaCode = :userAreaCode
  and u.isSystemAccount = false
  and u.deletedDate is null
  and u.deactivatedDate is null
  and u.uniqueUsername = :uniqueUsername
```

FILE: GetAllActiveLocales.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllActiveLocales {
    public static TypedQuery<Locale> getAllActiveLocales(EntityManager em) {
        String jpql = """
            select l from Locale l
            where l.isActive = true
            order by l.localeName
            """;
        return em.createQuery(jpql, Locale.class);
    }
}
```

FILE: getAllActiveLocales.jpql | JpqlQuery
```
select l from Locale l
where l.isActive = true
order by l.localeName
```

FILE: GetAllPageBlockTypeSummaries.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllPageBlockTypeSummaries {
    public static TypedQuery<PageBlockType> getAllPageBlockTypeSummaries(EntityManager em) {
        String jpql = """
            select t from PageBlockType t
            left join fetch t.pageBlockTemplates
            where t.isArchived = false
            order by t.name
            """;
        return em.createQuery(jpql, PageBlockType.class);
    }
}
```

FILE: getAllPageBlockTypeSummaries.jpql | JpqlQuery
```
select t from PageBlockType t
left join fetch t.pageBlockTemplates
where t.isArchived = false
order by t.name
```

FILE: GetAllPageDirectoryRoutes.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllPageDirectoryRoutes {
    public static TypedQuery<PageDirectory> getAllPageDirectoryRoutes(EntityManager em) {
        String jpql = """
            select d from PageDirectory d
            left join fetch d.accessRules
            left join fetch d.pageDirectoryLocales
            """;
        return em.createQuery(jpql, PageDirectory.class);
    }
}
```

FILE: getAllPageDirectoryRoutes.jpql | JpqlQuery
```
select d from PageDirectory d
left join fetch d.accessRules
left join fetch d.pageDirectoryLocales
```

FILE: GetAllPageTemplateMicroSummaries.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllPageTemplateMicroSummaries {
    public static TypedQuery<PageTemplate> getAllPageTemplateMicroSummaries(EntityManager em) {
        String jpql = """
            select t from PageTemplate t
            where t.isArchived = false
            order by t.fileName
            """;
        return em.createQuery(jpql, PageTemplate.class);
    }
}
```

FILE: getAllPageTemplateMicroSummaries.jpql | JpqlQuery
```
select t from PageTemplate t
where t.isArchived = false
order by t.fileName
```

FILE: GetPageAccessRuleSetDetailsByPageId.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageAccessRuleSetDetailsByPageId {
    public static TypedQuery<Page> getPageAccessRuleSetDetailsByPageId(EntityManager em, int pageId) {
        String jpql = """
            select p from Page p
            left join fetch p.accessRules
            where p.pageId = :pageId
            """;
        return em.createQuery(jpql, Page.class)
                .setParameter("pageId", pageId);
    }
}
```

FILE: getPageAccessRuleSetDetailsByPageId.jpql | JpqlQuery
```
select p from Page p
left join fetch p.accessRules
where p.pageId = :pageId
```

FILE: GetPageAccessRuleSetDetailsByPageIdInherited.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageAccessRuleSetDetailsByPageIdInherited {
    public static TypedQuery<PageDirectoryClosure> getPageAccessRuleSetDetailsByPageIdInherited(EntityManager em, int pageDirectoryId) {
        String jpql = """
            select c from PageDirectoryClosure c
            join fetch c.ancestorPageDirectory a
            left join fetch a.accessRules
            left join fetch a.pageDirectoryPath
            where c.descendantPageDirectoryId = :pageDirectoryId
              and exists (select r.pageDirectoryAccessRuleId from PageDirectoryAccessRule r
                          where r.pageDirectoryId = c.ancestorPageDirectoryId)
            order by c.distance desc
            """;
        return em.createQuery(jpql, PageDirectoryClosure.class)
                .setParameter("pageDirectoryId", pageDirectoryId);
    }
}
```

FILE: getPageAccessRuleSetDetailsByPageIdInherited.jpql | JpqlQuery
```
select c from PageDirectoryClosure c
join fetch c.ancestorPageDirectory a
left join fetch a.accessRules
left join fetch a.pageDirectoryPath
where c.descendantPageDirectoryId = :pageDirectoryId
  and exists (select r.pageDirectoryAccessRuleId from PageDirectoryAccessRule r
              where r.pageDirectoryId = c.ancestorPageDirectoryId)
order by c.distance desc
```

FILE: GetPageDetailsByIdGetPageVersion.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageDetailsByIdGetPageVersion {
    public static TypedQuery<PageVersion> getPageDetailsByIdGetPageVersion(EntityManager em, int pageId) {
        String jpql = """
            select v from PageVersion v
            join fetch v.creator
            join fetch v.pageTemplate t
            join fetch v.page p
            join fetch p.creator
            left join fetch p.pageTags pt
            left join fetch pt.tag
            left join fetch v.openGraphImageAsset og
            left join fetch og.creator
            where t.isArchived = false
              and v.pageId = :pageId
            order by case when v.workFlowStatusId = 1 then 1 else 0 end desc,
                     case when v.workFlowStatusId = 2 then 1 else 0 end desc,
                     v.createDate desc
            """;
        return em.createQuery(jpql, PageVersion.class)
                .setParameter("pageId", pageId);
    }
}
```

FILE: getPageDetailsByIdGetPageVersion.jpql | JpqlQuery
```
select v from PageVersion v
join fetch v.creator
join fetch v.pageTemplate t
join fetch v.page p
join fetch p.creator
left join fetch p.pageTags pt
left join fetch pt.tag
left join fetch v.openGraphImageAsset og
left join fetch og.creator
where t.isArchived = false
  and v.pageId = :pageId
order by case when v.workFlowStatusId = 1 then 1 else 0 end desc,
         case when v.workFlowStatusId = 2 then 1 else 0 end desc,
         v.createDate desc
```

FILE: GetPageRenderDetailsByIdSpecificVersion.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageRenderDetailsByIdSpecificVersion {
    public static TypedQuery<PageVersion> getPageRenderDetailsByIdSpecificVersion(EntityManager em, int pageId, int pageVersionId) {
        String jpql = """
            select v from PageVersion v
            join fetch v.page
            left join fetch v.openGraphImageAsset og
            join fetch v.pageTemplate t
            left join fetch t.pageTemplateRegions r
            where t.isArchived = false
              and v.pageId = :pageId
              and v.pageVersionId = :pageVersionId
            """;
        return em.createQuery(jpql, PageVersion.class)
                .setParameter("pageId", pageId)
                .setParameter("pageVersionId", pageVersionId);
    }
}
```

FILE: getPageRenderDetailsByIdSpecificVersion.jpql | JpqlQuery
```
select v from PageVersion v
join fetch v.page
left join fetch v.openGraphImageAsset og
join fetch v.pageTemplate t
left join fetch t.pageTemplateRegions r
where t.isArchived = false
  and v.pageId = :pageId
  and v.pageVersionId = :pageVersionId
```

FILE: GetPageRenderDetailsByIdPageBlocks.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageRenderDetailsByIdPageBlocks {
    public static TypedQuery<PageVersionBlock> getPageRenderDetailsByIdPageBlocks(EntityManager em, int pageVersionId) {
        String jpql = """
            select b from PageVersionBlock b
            where b.pageBlockType.isArchived = false
              and b.pageVersionId = :pageVersionId
            """;
        return em.createQuery(jpql, PageVersionBlock.class)
                .setParameter("pageVersionId", pageVersionId);
    }
}
```

FILE: getPageRenderDetailsByIdPageBlocks.jpql | JpqlQuery
```
select b from PageVersionBlock b
where b.pageBlockType.isArchived = false
  and b.pageVersionId = :pageVersionId
```

FILE: GetPageRenderDetailsByIdRangePageBlocks.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
import java.util.Collection;

public class GetPageRenderDetailsByIdRangePageBlocks {
    public static TypedQuery<PageVersionBlock> getPageRenderDetailsByIdRangePageBlocks(EntityManager em, Collection<Integer> versionIds) {
        String jpql = """
            select b from PageVersionBlock b
            where b.pageBlockType.isArchived = false
              and b.pageVersionId in :versionIds
            """;
        return em.createQuery(jpql, PageVersionBlock.class)
                .setParameter("versionIds", versionIds);
    }
}
```

FILE: getPageRenderDetailsByIdRangePageBlocks.jpql | JpqlQuery
```
select b from PageVersionBlock b
where b.pageBlockType.isArchived = false
  and b.pageVersionId in :versionIds
```

FILE: GetPageRouteLookupGetPages.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageRouteLookupGetPages {
    public static TypedQuery<Page> getPageRouteLookupGetPages(EntityManager em) {
        String jpql = """
            select p from Page p
            left join fetch p.accessRules
            """;
        return em.createQuery(jpql, Page.class);
    }
}
```

FILE: getPageRouteLookupGetPages.jpql | JpqlQuery
```
select p from Page p
left join fetch p.accessRules
```

FILE: GetPageRouteLookupGetAccessRules.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageRouteLookupGetAccessRules {
    public static TypedQuery<PageAccessRule> getPageRouteLookupGetAccessRules(EntityManager em) {
        String jpql = """
            select r from PageAccessRule r
            order by r.userAreaCode, r.roleId
            """;
        return em.createQuery(jpql, PageAccessRule.class);
    }
}
```

FILE: getPageRouteLookupGetAccessRules.jpql | JpqlQuery
```
select r from PageAccessRule r
order by r.userAreaCode, r.roleId
```

FILE: GetPageSummariesByIdRange.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
import java.util.Collection;

public class GetPageSummariesByIdRange {
    public static TypedQuery<Page> getPageSummariesByIdRange(EntityManager em, Collection<Integer> pageIds) {
        String jpql = """
            select p from PagePublishStatusQuery q
            join q.page p
            join fetch p.creator
            where q.publishStatusQueryId = 1
              and q.pageVersion.pageTemplate.isArchived = false
              and p.pageId in :pageIds
            """;
        return em.createQuery(jpql, Page.class)
                .setParameter("pageIds", pageIds);
    }
}
```

FILE: getPageSummariesByIdRange.jpql | JpqlQuery
```
select p from PagePublishStatusQuery q
join q.page p
join fetch p.creator
where q.publishStatusQueryId = 1
  and q.pageVersion.pageTemplate.isArchived = false
  and p.pageId in :pageIds
```

FILE: GetPageVersionSummariesByPageId.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageVersionSummariesByPageId {
    public static TypedQuery<PageVersion> getPageVersionSummariesByPageId(EntityManager em, int pageId) {
        String jpql = """
            select v from PageVersion v
            join fetch v.creator
            join fetch v.pageTemplate t
            left join fetch v.openGraphImageAsset og
            where t.isArchived = false
              and v.pageId = :pageId
            order by case when v.workFlowStatusId = 1 then 1 else 0 end desc,
                     v.createDate desc
            """;
        return em.createQuery(jpql, PageVersion.class)
                .setParameter("pageId", pageId);
    }
}
```

FILE: getPageVersionSummariesByPageId.jpql | JpqlQuery
```
select v from PageVersion v
join fetch v.creator
join fetch v.pageTemplate t
left join fetch v.openGraphImageAsset og
where t.isArchived = false
  and v.pageId = :pageId
order by case when v.workFlowStatusId = 1 then 1 else 0 end desc,
         v.createDate desc
```

FILE: GetUserDetailsById.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserDetailsById {
    public static TypedQuery<User> getUserDetailsById(EntityManager em, int userId) {
        String jpql = """
            select u from User u
            left join fetch u.creator
            join fetch u.role
            where u.userId = :userId
            """;
        return em.createQuery(jpql, User.class)
                .setParameter("userId", userId);
    }
}
```

FILE: getUserDetailsById.jpql | JpqlQuery
```
select u from User u
left join fetch u.creator
join fetch u.role
where u.userId = :userId
```

FILE: GetPageVersionBlockRenderDetailsByIdOrderedBlockIds.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageVersionBlockRenderDetailsByIdOrderedBlockIds {
    public static Query getPageVersionBlockRenderDetailsByIdOrderedBlockIds(EntityManager em, int pageVersionId, int pageTemplateRegionId) {
        String jpql = """
            select b.pageVersionBlockId from PageVersionBlock b
            where b.pageBlockType.isArchived = false
              and b.pageVersionId = :pageVersionId
              and b.pageTemplateRegionId = :pageTemplateRegionId
            order by b.ordering
            """;
        return em.createQuery(jpql)
                .setParameter("pageVersionId", pageVersionId)
                .setParameter("pageTemplateRegionId", pageTemplateRegionId);
    }
}
```

FILE: getPageVersionBlockRenderDetailsByIdOrderedBlockIds.jpql | JpqlQuery
```
select b.pageVersionBlockId from PageVersionBlock b
where b.pageBlockType.isArchived = false
  and b.pageVersionId = :pageVersionId
  and b.pageTemplateRegionId = :pageTemplateRegionId
order by b.ordering
```

FILE: ValidateUserAccountVerificationByEmailGetEmail.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class ValidateUserAccountVerificationByEmailGetEmail {
    public static Query validateUserAccountVerificationByEmailGetEmail(EntityManager em, int userId) {
        String jpql = """
            select u.email from User u
            where u.userId = :userId
            """;
        return em.createQuery(jpql)
                .setParameter("userId", userId);
    }
}
```

FILE: validateUserAccountVerificationByEmailGetEmail.jpql | JpqlQuery
```
select u.email from User u
where u.userId = :userId
```

FILE: GetRoleDetailsByRoleCodeGetRoleCodes.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetRoleDetailsByRoleCodeGetRoleCodes {
    public static Query getRoleDetailsByRoleCodeGetRoleCodes(EntityManager em) {
        String jpql = """
            select r.roleCode, r.roleId from Role r
            where r.roleCode is not null
            """;
        return em.createQuery(jpql);
    }
}
```

FILE: getRoleDetailsByRoleCodeGetRoleCodes.jpql | JpqlQuery
```
select r.roleCode, r.roleId from Role r
where r.roleCode is not null
```

FILE: GetPageRegionDetailsByPageVersionIdPageBlocks.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageRegionDetailsByPageVersionIdPageBlocks {
    public static TypedQuery<PageVersionBlock> getPageRegionDetailsByPageVersionIdPageBlocks(EntityManager em, int pageVersionId) {
        String jpql = """
            select p from PageVersionBlock p
            where p.pageBlockType.isArchived = false
              and p.pageVersionId = :pageVersionId
            """;
        return em.createQuery(jpql, PageVersionBlock.class)
                .setParameter("pageVersionId", pageVersionId);
    }
}
```

FILE: getPageRegionDetailsByPageVersionIdPageBlocks.jpql | JpqlQuery
```
select p from PageVersionBlock p
where p.pageBlockType.isArchived = false
  and p.pageVersionId = :pageVersionId
```

REPORT:

```json
{
  "model": "Claude (Anthropic); the exact version is not stated anywhere in this conversation and I cannot determine it from inside it",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Scope is partial, not complete. Entities: all 28 entity classes of the excerpt are translated. Queries: 20 query files (with their JPQL files) cover the EF queries that map to JPQL. Not translated, so the rule 'translate every input file' is not met: GetAllPageGroupMicroSummaries and GetAllPageGroupSummaries (projections into classes outside the excerpt); GetAllPageDirectoryRoutes is translated but its mapper is not; GetPageDirectoryAccessDetailsByPageDirectoryId (direct and inherited); GetPageDirectoryEntityMicroSummariesByIdRange and GetPageVersionBlockEntityMicroSummariesByIdRange and GetPageVersionEntityMicroSummariesByIdRange (projections into ChildEntityMicroSummary/RootEntityMicroSummary, outside the excerpt); GetPageDirectoryTree (projection into PageDirectoryTreeNodeQueryModel); GetPageRegionDetailsByPageVersionIdQuery regions query (left out in the excerpt itself, the code does not compile there); GetPageRenderDetailsById else branch (dynamic choice by FilterByStatus, not in the excerpt); GetPageRenderDetailsByIdRange pages (same reason); GetPageRenderSummaryById (both branches, the else branch is missing in the excerpt); GetPageRouteLookup version and template projections (classes outside the excerpt); GetPageTemplateDetailsById (projection and CountAsync); GetPageVersionBlockRenderDetailsById main block query and template lookup; GetUpdate* command-projection queries (command classes outside the excerpt); GetUserMicroSummaryById/ByEmail/ByUsername, GetUserSummaryById and GetUpdateCurrentUserCommandById (projections or simple lookups not translated); the password rehash write of AuthenticateUserCredentials (a write, left out in the excerpt); the token validation in ValidateUserAccountVerificationByEmail (calls the domain repository, not EF).",
    "The CofoundryDbContext has no Java file: Hibernate has no DbContext equivalent and the role list has no role for it. The entity set is the set of the entity classes above; the persistence unit that lists them is not part of the answer, as the rules forbid configuration.",
    "The XxxMap.cs configuration classes are not separate files; their table, key, length, column, relation and character-type settings are expressed as annotations on the entity classes.",
    "Every table is written with schema = \"{{schema}}\" in @Table, as the rules require. No native SQL is used, so no SqlQuery file exists.",
    "Triggers named in HasTrigger calls (for example Cofoundry.Page_CascadeDelete) are not mapped; Hibernate does not model triggers and they keep working in the database.",
    "Column names default to property names, as in EF Core. Where an EF column name differs from the property name it is given explicitly: ImageCropAnchorLocationId for ImageAsset.DefaultAnchorLocation, and ParentPageGroupId for PageGroup.ParentGroupId (the corrected mapping of the excerpt).",
    "Every foreign key that also has a navigation property is mapped twice: a plain id field that owns the column, and a read-only @ManyToOne with insertable = false and updatable = false. Writes therefore go through the id fields, and navigations are only loaded.",
    "Composite keys use @IdClass with a nested static class named Key inside the entity file (for ImageAssetGroupItem, ImageAssetTag, PageDirectoryClosure, PageGroupItem, PagePublishStatusQuery, PageTag and RolePermission). The id fields are plain @Id fields without generation, as EF's ValueGeneratedNever specifies.",
    "Single identity keys (int, EF convention) use @GeneratedValue(strategy = IDENTITY). UserArea.userAreaCode and PageDirectoryPath.pageDirectoryId are assigned keys with no generation.",
    "Collections are Set, not List, so that fetching two collections in one query does not raise MultipleBagFetchException. Hibernate 6 and later removes duplicate root entities of fetch joins, so the queries omit DISTINCT; the rows returned are the same as EF's.",
    "Types: DateTime is LocalDateTime (datetime2), on the assumption that stored values are UTC as the EF IsUtc() setting implies; Instant would map to datetimeoffset and is not used. Nullable value types are Integer; bool properties are getters named getIsX/getX as the property names; char(n) columns use @JdbcTypeCode(SqlTypes.CHAR); unicode-false varchar uses SqlTypes.VARCHAR; nvarchar(max) columns use SqlTypes.LONGNVARCHAR.",
    "Non-mapped behaviour methods of the entities (for example Page.IsCustomEntityTemplate, Permission.GetUniqueCode, User.IsEnabled and CanSignIn, Role.IsSuperAdminRole) are not translated; only the mapped fields with their getters and setters are. Navigations to entities outside the excerpt (CustomEntityDefinition, EntityDefinition, CustomEntityVersionPageBlocks, and the DbSets left out) are not present, as the excerpt leaves them out.",
    "Package: all files use package Cofoundry.Domain.Data, the namespace of the entity classes in the input.",
    "Constant values written into JPQL, because the C# enums are not in the excerpt: WorkFlowStatus.Draft = 1 and WorkFlowStatus.Published = 2 (GetPageDetailsByIdGetPageVersion, GetPageVersionSummariesByPageId); PublishStatusQuery.Latest = 1 (GetPageSummariesByIdRange). If the enum values differ, these literals must change.",
    "Query methods return TypedQuery<Entity> for entity results and Query for scalar or projection results (GetPageVersionBlockRenderDetailsByIdOrderedBlockIds, ValidateUserAccountVerificationByEmailGetEmail, GetRoleDetailsByRoleCodeGetRoleCodes). The caller applies first result, max result and single-result selection; the methods do not run the query, as the rules require.",
    "Fetch joins on collections combined with single-result or first-result selection (GetPageDetailsByIdGetPageVersion, GetPageRenderDetailsByIdSpecificVersion) make Hibernate paginate in memory if the caller sets max results; the rows are the same as EF's FirstOrDefault, only the work done differs.",
    "Query method parameters follow the source names: query.PageId becomes pageId, query.UserId becomes userId, query.PageIds becomes pageIds, and the locally evaluated pageVersionId and pageDirectoryId take the names that the source passes to the filter methods.",
    "The inherited access-rule queries use the rewritten form of the excerpt (a correlated exists over PageDirectoryAccessRule), not the original count over the access-rule collection.",
    "The JPQL in each Java file and in its .jpql file is the same text; the Java string is a text block.",
    "Naming: each query class is named after its source handler and query (for example AuthenticateUserCredentialsGetUser), the method is the lower-camel form of the class name so the .jpql file names are unique, and the file name of the .jpql file is the method name."
  ]
}
```