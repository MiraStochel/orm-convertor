FILE: EmailDomain.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "\"EmailDomain\"", schema = "{{schema}}")
public class EmailDomain {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "EmailDomainId")
    private Integer emailDomainId;

    @Column(name = "Name", nullable = false, length = 255)
    private String name;

    @Column(name = "NameHash", nullable = false, length = 32)
    private byte[] nameHash;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime createDate;

    @OneToMany(mappedBy = "emailDomain", fetch = FetchType.LAZY)
    private List<User> users = new ArrayList<>();

    public Integer getEmailDomainId() { return emailDomainId; }
    public void setEmailDomainId(Integer emailDomainId) { this.emailDomainId = emailDomainId; }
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
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "\"ImageAsset\"", schema = "{{schema}}")
public class ImageAsset {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "ImageAssetId")
    private Integer imageAssetId;

    @Column(name = "FileName", nullable = false, length = 130)
    private String fileName;

    @Column(name = "FileNameOnDisk", nullable = false, length = 50)
    private String fileNameOnDisk;

    @Column(name = "FileExtension", nullable = false, length = 30)
    private String fileExtension;

    @Column(name = "VerificationToken", nullable = false, length = 6)
    private String verificationToken;

    @Column(name = "WidthInPixels", nullable = false)
    private Integer widthInPixels;

    @Column(name = "HeightInPixels", nullable = false)
    private Integer heightInPixels;

    @Column(name = "ImageCropAnchorLocationId")
    private Integer defaultAnchorLocation;

    @Column(name = "Title", nullable = false, length = 130)
    private String title;

    @Column(name = "FileSizeInBytes", nullable = false)
    private Long fileSizeInBytes;

    @Column(name = "FileUpdateDate", nullable = false)
    private LocalDateTime fileUpdateDate;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime createDate;

    @Column(name = "CreatorId", nullable = false)
    private Integer creatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User creator;

    @Column(name = "UpdateDate", nullable = false)
    private LocalDateTime updateDate;

    @Column(name = "UpdaterId", nullable = false)
    private Integer updaterId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "UpdaterId", insertable = false, updatable = false)
    private User updater;

    @OneToMany(mappedBy = "imageAsset", fetch = FetchType.LAZY)
    private List<ImageAssetGroupItem> imageAssetGroupItems = new ArrayList<>();

    @OneToMany(mappedBy = "imageAsset", fetch = FetchType.LAZY)
    private List<ImageAssetTag> imageAssetTags = new ArrayList<>();

    public Integer getImageAssetId() { return imageAssetId; }
    public void setImageAssetId(Integer imageAssetId) { this.imageAssetId = imageAssetId; }
    public String getFileName() { return fileName; }
    public void setFileName(String fileName) { this.fileName = fileName; }
    public String getFileNameOnDisk() { return fileNameOnDisk; }
    public void setFileNameOnDisk(String fileNameOnDisk) { this.fileNameOnDisk = fileNameOnDisk; }
    public String getFileExtension() { return fileExtension; }
    public void setFileExtension(String fileExtension) { this.fileExtension = fileExtension; }
    public String getVerificationToken() { return verificationToken; }
    public void setVerificationToken(String verificationToken) { this.verificationToken = verificationToken; }
    public Integer getWidthInPixels() { return widthInPixels; }
    public void setWidthInPixels(Integer widthInPixels) { this.widthInPixels = widthInPixels; }
    public Integer getHeightInPixels() { return heightInPixels; }
    public void setHeightInPixels(Integer heightInPixels) { this.heightInPixels = heightInPixels; }
    public Integer getDefaultAnchorLocation() { return defaultAnchorLocation; }
    public void setDefaultAnchorLocation(Integer defaultAnchorLocation) { this.defaultAnchorLocation = defaultAnchorLocation; }
    public String getTitle() { return title; }
    public void setTitle(String title) { this.title = title; }
    public Long getFileSizeInBytes() { return fileSizeInBytes; }
    public void setFileSizeInBytes(Long fileSizeInBytes) { this.fileSizeInBytes = fileSizeInBytes; }
    public LocalDateTime getFileUpdateDate() { return fileUpdateDate; }
    public void setFileUpdateDate(LocalDateTime fileUpdateDate) { this.fileUpdateDate = fileUpdateDate; }
    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
    public Integer getCreatorId() { return creatorId; }
    public void setCreatorId(Integer creatorId) { this.creatorId = creatorId; }
    public User getCreator() { return creator; }
    public void setCreator(User creator) { this.creator = creator; }
    public LocalDateTime getUpdateDate() { return updateDate; }
    public void setUpdateDate(LocalDateTime updateDate) { this.updateDate = updateDate; }
    public Integer getUpdaterId() { return updaterId; }
    public void setUpdaterId(Integer updaterId) { this.updaterId = updaterId; }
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
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "\"ImageAssetGroup\"", schema = "{{schema}}")
public class ImageAssetGroup {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "ImageAssetGroupId")
    private Integer imageAssetGroupId;

    @Column(name = "GroupName", nullable = false, length = 64)
    private String groupName;

    @Column(name = "ParentImageAssetGroupId")
    private Integer parentImageAssetGroupId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "ParentImageAssetGroupId", insertable = false, updatable = false)
    private ImageAssetGroup parentImageAssetGroup;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime createDate;

    @Column(name = "CreatorId", nullable = false)
    private Integer creatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User creator;

    @OneToMany(mappedBy = "imageAssetGroup", fetch = FetchType.LAZY)
    private List<ImageAssetGroupItem> imageAssetGroupItems = new ArrayList<>();

    @OneToMany(mappedBy = "parentImageAssetGroup", fetch = FetchType.LAZY)
    private List<ImageAssetGroup> childImageAssetGroups = new ArrayList<>();

    public Integer getImageAssetGroupId() { return imageAssetGroupId; }
    public void setImageAssetGroupId(Integer imageAssetGroupId) { this.imageAssetGroupId = imageAssetGroupId; }
    public String getGroupName() { return groupName; }
    public void setGroupName(String groupName) { this.groupName = groupName; }
    public Integer getParentImageAssetGroupId() { return parentImageAssetGroupId; }
    public void setParentImageAssetGroupId(Integer parentImageAssetGroupId) { this.parentImageAssetGroupId = parentImageAssetGroupId; }
    public ImageAssetGroup getParentImageAssetGroup() { return parentImageAssetGroup; }
    public void setParentImageAssetGroup(ImageAssetGroup parentImageAssetGroup) { this.parentImageAssetGroup = parentImageAssetGroup; }
    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
    public Integer getCreatorId() { return creatorId; }
    public void setCreatorId(Integer creatorId) { this.creatorId = creatorId; }
    public User getCreator() { return creator; }
    public void setCreator(User creator) { this.creator = creator; }
    public List<ImageAssetGroupItem> getImageAssetGroupItems() { return imageAssetGroupItems; }
    public void setImageAssetGroupItems(List<ImageAssetGroupItem> imageAssetGroupItems) { this.imageAssetGroupItems = imageAssetGroupItems; }
    public List<ImageAssetGroup> getChildImageAssetGroups() { return childImageAssetGroups; }
    public void setChildImageAssetGroups(List<ImageAssetGroup> childImageAssetGroups) { this.childImageAssetGroups = childImageAssetGroups; }
}
```

FILE: ImageAssetGroupItem.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@IdClass(ImageAssetGroupItemKey.class)
@Table(name = "\"ImageAssetGroupItem\"", schema = "{{schema}}")
public class ImageAssetGroupItem {
    @Id
    @Column(name = "ImageAssetId")
    private Integer imageAssetId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "ImageAssetId", insertable = false, updatable = false)
    private ImageAsset imageAsset;

    @Id
    @Column(name = "ImageAssetGroupId")
    private Integer imageAssetGroupId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "ImageAssetGroupId", insertable = false, updatable = false)
    private ImageAssetGroup imageAssetGroup;

    @Column(name = "Ordering", nullable = false)
    private Integer ordering;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime createDate;

    @Column(name = "CreatorId", nullable = false)
    private Integer creatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User creator;

    public Integer getImageAssetId() { return imageAssetId; }
    public void setImageAssetId(Integer imageAssetId) { this.imageAssetId = imageAssetId; }
    public ImageAsset getImageAsset() { return imageAsset; }
    public void setImageAsset(ImageAsset imageAsset) { this.imageAsset = imageAsset; }
    public Integer getImageAssetGroupId() { return imageAssetGroupId; }
    public void setImageAssetGroupId(Integer imageAssetGroupId) { this.imageAssetGroupId = imageAssetGroupId; }
    public ImageAssetGroup getImageAssetGroup() { return imageAssetGroup; }
    public void setImageAssetGroup(ImageAssetGroup imageAssetGroup) { this.imageAssetGroup = imageAssetGroup; }
    public Integer getOrdering() { return ordering; }
    public void setOrdering(Integer ordering) { this.ordering = ordering; }
    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
    public Integer getCreatorId() { return creatorId; }
    public void setCreatorId(Integer creatorId) { this.creatorId = creatorId; }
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
    private static final long serialVersionUID = 1L;

    private Integer imageAssetId;
    private Integer imageAssetGroupId;

    public ImageAssetGroupItemKey() { }

    public ImageAssetGroupItemKey(Integer imageAssetId, Integer imageAssetGroupId) {
        this.imageAssetId = imageAssetId;
        this.imageAssetGroupId = imageAssetGroupId;
    }

    public Integer getImageAssetId() { return imageAssetId; }
    public void setImageAssetId(Integer imageAssetId) { this.imageAssetId = imageAssetId; }
    public Integer getImageAssetGroupId() { return imageAssetGroupId; }
    public void setImageAssetGroupId(Integer imageAssetGroupId) { this.imageAssetGroupId = imageAssetGroupId; }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (!(o instanceof ImageAssetGroupItemKey other)) return false;
        return Objects.equals(imageAssetId, other.imageAssetId) && Objects.equals(imageAssetGroupId, other.imageAssetGroupId);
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
@IdClass(ImageAssetTagKey.class)
@Table(name = "\"ImageAssetTag\"", schema = "{{schema}}")
public class ImageAssetTag {
    @Id
    @Column(name = "ImageAssetId")
    private Integer imageAssetId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "ImageAssetId", insertable = false, updatable = false)
    private ImageAsset imageAsset;

    @Id
    @Column(name = "TagId")
    private Integer tagId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "TagId", insertable = false, updatable = false)
    private Tag tag;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime createDate;

    @Column(name = "CreatorId", nullable = false)
    private Integer creatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User creator;

    public Integer getImageAssetId() { return imageAssetId; }
    public void setImageAssetId(Integer imageAssetId) { this.imageAssetId = imageAssetId; }
    public ImageAsset getImageAsset() { return imageAsset; }
    public void setImageAsset(ImageAsset imageAsset) { this.imageAsset = imageAsset; }
    public Integer getTagId() { return tagId; }
    public void setTagId(Integer tagId) { this.tagId = tagId; }
    public Tag getTag() { return tag; }
    public void setTag(Tag tag) { this.tag = tag; }
    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
    public Integer getCreatorId() { return creatorId; }
    public void setCreatorId(Integer creatorId) { this.creatorId = creatorId; }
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
    private static final long serialVersionUID = 1L;

    private Integer imageAssetId;
    private Integer tagId;

    public ImageAssetTagKey() { }

    public ImageAssetTagKey(Integer imageAssetId, Integer tagId) {
        this.imageAssetId = imageAssetId;
        this.tagId = tagId;
    }

    public Integer getImageAssetId() { return imageAssetId; }
    public void setImageAssetId(Integer imageAssetId) { this.imageAssetId = imageAssetId; }
    public Integer getTagId() { return tagId; }
    public void setTagId(Integer tagId) { this.tagId = tagId; }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (!(o instanceof ImageAssetTagKey other)) return false;
        return Objects.equals(imageAssetId, other.imageAssetId) && Objects.equals(tagId, other.tagId);
    }

    @Override
    public int hashCode() { return Objects.hash(imageAssetId, tagId); }
}
```

FILE: Locale.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "\"Locale\"", schema = "{{schema}}")
public class Locale {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "LocaleId")
    private Integer localeId;

    @Column(name = "ParentLocaleId")
    private Integer parentLocaleId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "ParentLocaleId", insertable = false, updatable = false)
    private Locale parentLocale;

    @Column(name = "IETFLanguageTag", nullable = false, length = 16)
    private String ietfLanguageTag;

    @Column(name = "LocaleName", nullable = false, length = 64)
    private String localeName;

    @Column(name = "IsActive", nullable = false)
    private Boolean isActive;

    @OneToMany(mappedBy = "parentLocale", fetch = FetchType.LAZY)
    private List<Locale> childLocales = new ArrayList<>();

    public Integer getLocaleId() { return localeId; }
    public void setLocaleId(Integer localeId) { this.localeId = localeId; }
    public Integer getParentLocaleId() { return parentLocaleId; }
    public void setParentLocaleId(Integer parentLocaleId) { this.parentLocaleId = parentLocaleId; }
    public Locale getParentLocale() { return parentLocale; }
    public void setParentLocale(Locale parentLocale) { this.parentLocale = parentLocale; }
    public String getIetfLanguageTag() { return ietfLanguageTag; }
    public void setIetfLanguageTag(String ietfLanguageTag) { this.ietfLanguageTag = ietfLanguageTag; }
    public String getLocaleName() { return localeName; }
    public void setLocaleName(String localeName) { this.localeName = localeName; }
    public Boolean getIsActive() { return isActive; }
    public void setIsActive(Boolean isActive) { this.isActive = isActive; }
    public List<Locale> getChildLocales() { return childLocales; }
    public void setChildLocales(List<Locale> childLocales) { this.childLocales = childLocales; }
}
```

FILE: Page.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "\"Page\"", schema = "{{schema}}")
public class Page {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageId")
    private Integer pageId;

    @Column(name = "PageDirectoryId", nullable = false)
    private Integer pageDirectoryId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageDirectoryId", insertable = false, updatable = false)
    private PageDirectory pageDirectory;

    @Column(name = "LocaleId")
    private Integer localeId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "LocaleId", insertable = false, updatable = false)
    private Locale locale;

    @Column(name = "UrlPath", nullable = false, length = 200)
    private String urlPath;

    @Column(name = "PageTypeId", nullable = false)
    private Integer pageTypeId;

    @Column(name = "CustomEntityDefinitionCode", length = 6)
    private String customEntityDefinitionCode;

    @Column(name = "PublishStatusCode", nullable = false, length = 1)
    private String publishStatusCode;

    @Column(name = "PublishDate")
    private LocalDateTime publishDate;

    @Column(name = "LastPublishDate")
    private LocalDateTime lastPublishDate;

    @Column(name = "AccessRuleViolationActionId", nullable = false)
    private Integer accessRuleViolationActionId;

    @Column(name = "UserAreaCodeForSignInRedirect", length = 3)
    private String userAreaCodeForSignInRedirect;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "UserAreaCodeForSignInRedirect", insertable = false, updatable = false)
    private UserArea userAreaForSignInRedirect;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime createDate;

    @Column(name = "CreatorId", nullable = false)
    private Integer creatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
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

    public Integer getPageId() { return pageId; }
    public void setPageId(Integer pageId) { this.pageId = pageId; }
    public Integer getPageDirectoryId() { return pageDirectoryId; }
    public void setPageDirectoryId(Integer pageDirectoryId) { this.pageDirectoryId = pageDirectoryId; }
    public PageDirectory getPageDirectory() { return pageDirectory; }
    public void setPageDirectory(PageDirectory pageDirectory) { this.pageDirectory = pageDirectory; }
    public Integer getLocaleId() { return localeId; }
    public void setLocaleId(Integer localeId) { this.localeId = localeId; }
    public Locale getLocale() { return locale; }
    public void setLocale(Locale locale) { this.locale = locale; }
    public String getUrlPath() { return urlPath; }
    public void setUrlPath(String urlPath) { this.urlPath = urlPath; }
    public Integer getPageTypeId() { return pageTypeId; }
    public void setPageTypeId(Integer pageTypeId) { this.pageTypeId = pageTypeId; }
    public String getCustomEntityDefinitionCode() { return customEntityDefinitionCode; }
    public void setCustomEntityDefinitionCode(String customEntityDefinitionCode) { this.customEntityDefinitionCode = customEntityDefinitionCode; }
    public String getPublishStatusCode() { return publishStatusCode; }
    public void setPublishStatusCode(String publishStatusCode) { this.publishStatusCode = publishStatusCode; }
    public LocalDateTime getPublishDate() { return publishDate; }
    public void setPublishDate(LocalDateTime publishDate) { this.publishDate = publishDate; }
    public LocalDateTime getLastPublishDate() { return lastPublishDate; }
    public void setLastPublishDate(LocalDateTime lastPublishDate) { this.lastPublishDate = lastPublishDate; }
    public Integer getAccessRuleViolationActionId() { return accessRuleViolationActionId; }
    public void setAccessRuleViolationActionId(Integer accessRuleViolationActionId) { this.accessRuleViolationActionId = accessRuleViolationActionId; }
    public String getUserAreaCodeForSignInRedirect() { return userAreaCodeForSignInRedirect; }
    public void setUserAreaCodeForSignInRedirect(String userAreaCodeForSignInRedirect) { this.userAreaCodeForSignInRedirect = userAreaCodeForSignInRedirect; }
    public UserArea getUserAreaForSignInRedirect() { return userAreaForSignInRedirect; }
    public void setUserAreaForSignInRedirect(UserArea userAreaForSignInRedirect) { this.userAreaForSignInRedirect = userAreaForSignInRedirect; }
    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
    public Integer getCreatorId() { return creatorId; }
    public void setCreatorId(Integer creatorId) { this.creatorId = creatorId; }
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
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@Table(name = "\"PageAccessRule\"", schema = "{{schema}}")
public class PageAccessRule {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageAccessRuleId")
    private Integer pageAccessRuleId;

    @Column(name = "PageId", nullable = false)
    private Integer pageId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageId", insertable = false, updatable = false)
    private Page page;

    @Column(name = "UserAreaCode", nullable = false, length = 3)
    private String userAreaCode;

    @ManyToOne(fetch = FetchType.LAZY)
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
    private Integer creatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User creator;

    public Integer getPageAccessRuleId() { return pageAccessRuleId; }
    public void setPageAccessRuleId(Integer pageAccessRuleId) { this.pageAccessRuleId = pageAccessRuleId; }
    public Integer getPageId() { return pageId; }
    public void setPageId(Integer pageId) { this.pageId = pageId; }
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
    public Integer getCreatorId() { return creatorId; }
    public void setCreatorId(Integer creatorId) { this.creatorId = creatorId; }
    public User getCreator() { return creator; }
    public void setCreator(User creator) { this.creator = creator; }
}
```

FILE: PageBlockType.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "\"PageBlockType\"", schema = "{{schema}}")
public class PageBlockType {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageBlockTypeId")
    private Integer pageBlockTypeId;

    @Column(name = "Name", nullable = false, length = 50)
    private String name;

    @Column(name = "Description")
    private String description;

    @Column(name = "FileName", nullable = false, length = 50)
    private String fileName;

    @Column(name = "IsArchived", nullable = false)
    private Boolean isArchived;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime createDate;

    @Column(name = "UpdateDate", nullable = false)
    private LocalDateTime updateDate;

    @OneToMany(mappedBy = "pageBlockType", fetch = FetchType.LAZY)
    private List<PageBlockTypeTemplate> pageBlockTemplates = new ArrayList<>();

    @OneToMany(mappedBy = "pageBlockType", fetch = FetchType.LAZY)
    private List<PageVersionBlock> pageVersionBlocks = new ArrayList<>();

    public Integer getPageBlockTypeId() { return pageBlockTypeId; }
    public void setPageBlockTypeId(Integer pageBlockTypeId) { this.pageBlockTypeId = pageBlockTypeId; }
    public String getName() { return name; }
    public void setName(String name) { this.name = name; }
    public String getDescription() { return description; }
    public void setDescription(String description) { this.description = description; }
    public String getFileName() { return fileName; }
    public void setFileName(String fileName) { this.fileName = fileName; }
    public Boolean getIsArchived() { return isArchived; }
    public void setIsArchived(Boolean isArchived) { this.isArchived = isArchived; }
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
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@Table(name = "\"PageBlockTypeTemplate\"", schema = "{{schema}}")
public class PageBlockTypeTemplate {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageBlockTypeTemplateId")
    private Integer pageBlockTypeTemplateId;

    @Column(name = "PageBlockTypeId", nullable = false)
    private Integer pageBlockTypeId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageBlockTypeId", insertable = false, updatable = false)
    private PageBlockType pageBlockType;

    @Column(name = "Name", nullable = false, length = 50)
    private String name;

    @Column(name = "Description")
    private String description;

    @Column(name = "FileName", nullable = false, length = 50)
    private String fileName;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime createDate;

    public Integer getPageBlockTypeTemplateId() { return pageBlockTypeTemplateId; }
    public void setPageBlockTypeTemplateId(Integer pageBlockTypeTemplateId) { this.pageBlockTypeTemplateId = pageBlockTypeTemplateId; }
    public Integer getPageBlockTypeId() { return pageBlockTypeId; }
    public void setPageBlockTypeId(Integer pageBlockTypeId) { this.pageBlockTypeId = pageBlockTypeId; }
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
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "\"PageDirectory\"", schema = "{{schema}}")
public class PageDirectory {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageDirectoryId")
    private Integer pageDirectoryId;

    @Column(name = "ParentPageDirectoryId")
    private Integer parentPageDirectoryId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "ParentPageDirectoryId", insertable = false, updatable = false)
    private PageDirectory parentPageDirectory;

    @Column(name = "Name", length = 200)
    private String name;

    @Column(name = "UrlPath", nullable = false, length = 200)
    private String urlPath;

    @Column(name = "AccessRuleViolationActionId")
    private Integer accessRuleViolationActionId;

    @Column(name = "UserAreaCodeForSignInRedirect", length = 3)
    private String userAreaCodeForSignInRedirect;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "UserAreaCodeForSignInRedirect", insertable = false, updatable = false)
    private UserArea userAreaForSignInRedirect;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime createDate;

    @Column(name = "CreatorId", nullable = false)
    private Integer creatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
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

    public Integer getPageDirectoryId() { return pageDirectoryId; }
    public void setPageDirectoryId(Integer pageDirectoryId) { this.pageDirectoryId = pageDirectoryId; }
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
    public Integer getCreatorId() { return creatorId; }
    public void setCreatorId(Integer creatorId) { this.creatorId = creatorId; }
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
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@Table(name = "\"PageDirectoryAccessRule\"", schema = "{{schema}}")
public class PageDirectoryAccessRule {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageDirectoryAccessRuleId")
    private Integer pageDirectoryAccessRuleId;

    @Column(name = "PageDirectoryId", nullable = false)
    private Integer pageDirectoryId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageDirectoryId", insertable = false, updatable = false)
    private PageDirectory pageDirectory;

    @Column(name = "UserAreaCode", nullable = false, length = 3)
    private String userAreaCode;

    @ManyToOne(fetch = FetchType.LAZY)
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
    private Integer creatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User creator;

    public Integer getPageDirectoryAccessRuleId() { return pageDirectoryAccessRuleId; }
    public void setPageDirectoryAccessRuleId(Integer pageDirectoryAccessRuleId) { this.pageDirectoryAccessRuleId = pageDirectoryAccessRuleId; }
    public Integer getPageDirectoryId() { return pageDirectoryId; }
    public void setPageDirectoryId(Integer pageDirectoryId) { this.pageDirectoryId = pageDirectoryId; }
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
    public Integer getCreatorId() { return creatorId; }
    public void setCreatorId(Integer creatorId) { this.creatorId = creatorId; }
    public User getCreator() { return creator; }
    public void setCreator(User creator) { this.creator = creator; }
}
```

FILE: PageDirectoryClosure.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;

@Entity
@IdClass(PageDirectoryClosureKey.class)
@Table(name = "\"PageDirectoryClosure\"", schema = "{{schema}}")
public class PageDirectoryClosure {
    @Id
    @Column(name = "AncestorPageDirectoryId")
    private Integer ancestorPageDirectoryId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "AncestorPageDirectoryId", insertable = false, updatable = false)
    private PageDirectory ancestorPageDirectory;

    @Id
    @Column(name = "DescendantPageDirectoryId")
    private Integer descendantPageDirectoryId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "DescendantPageDirectoryId", insertable = false, updatable = false)
    private PageDirectory descendantPageDirectory;

    @Column(name = "Distance", nullable = false)
    private Integer distance;

    public Integer getAncestorPageDirectoryId() { return ancestorPageDirectoryId; }
    public void setAncestorPageDirectoryId(Integer ancestorPageDirectoryId) { this.ancestorPageDirectoryId = ancestorPageDirectoryId; }
    public PageDirectory getAncestorPageDirectory() { return ancestorPageDirectory; }
    public void setAncestorPageDirectory(PageDirectory ancestorPageDirectory) { this.ancestorPageDirectory = ancestorPageDirectory; }
    public Integer getDescendantPageDirectoryId() { return descendantPageDirectoryId; }
    public void setDescendantPageDirectoryId(Integer descendantPageDirectoryId) { this.descendantPageDirectoryId = descendantPageDirectoryId; }
    public PageDirectory getDescendantPageDirectory() { return descendantPageDirectory; }
    public void setDescendantPageDirectory(PageDirectory descendantPageDirectory) { this.descendantPageDirectory = descendantPageDirectory; }
    public Integer getDistance() { return distance; }
    public void setDistance(Integer distance) { this.distance = distance; }
}
```

FILE: PageDirectoryClosureKey.java | JavaEntity
```java
package Shop;

import java.io.Serializable;
import java.util.Objects;

public class PageDirectoryClosureKey implements Serializable {
    private static final long serialVersionUID = 1L;

    private Integer ancestorPageDirectoryId;
    private Integer descendantPageDirectoryId;

    public PageDirectoryClosureKey() { }

    public PageDirectoryClosureKey(Integer ancestorPageDirectoryId, Integer descendantPageDirectoryId) {
        this.ancestorPageDirectoryId = ancestorPageDirectoryId;
        this.descendantPageDirectoryId = descendantPageDirectoryId;
    }

    public Integer getAncestorPageDirectoryId() { return ancestorPageDirectoryId; }
    public void setAncestorPageDirectoryId(Integer ancestorPageDirectoryId) { this.ancestorPageDirectoryId = ancestorPageDirectoryId; }
    public Integer getDescendantPageDirectoryId() { return descendantPageDirectoryId; }
    public void setDescendantPageDirectoryId(Integer descendantPageDirectoryId) { this.descendantPageDirectoryId = descendantPageDirectoryId; }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (!(o instanceof PageDirectoryClosureKey other)) return false;
        return Objects.equals(ancestorPageDirectoryId, other.ancestorPageDirectoryId) && Objects.equals(descendantPageDirectoryId, other.descendantPageDirectoryId);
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
@Table(name = "\"PageDirectoryLocale\"", schema = "{{schema}}")
public class PageDirectoryLocale {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageDirectoryLocaleId")
    private Integer pageDirectoryLocaleId;

    @Column(name = "PageDirectoryId", nullable = false)
    private Integer pageDirectoryId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageDirectoryId", insertable = false, updatable = false)
    private PageDirectory pageDirectory;

    @Column(name = "LocaleId", nullable = false)
    private Integer localeId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "LocaleId", insertable = false, updatable = false)
    private Locale locale;

    @Column(name = "UrlPath", nullable = false, length = 64)
    private String urlPath;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime createDate;

    @Column(name = "CreatorId", nullable = false)
    private Integer creatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User creator;

    public Integer getPageDirectoryLocaleId() { return pageDirectoryLocaleId; }
    public void setPageDirectoryLocaleId(Integer pageDirectoryLocaleId) { this.pageDirectoryLocaleId = pageDirectoryLocaleId; }
    public Integer getPageDirectoryId() { return pageDirectoryId; }
    public void setPageDirectoryId(Integer pageDirectoryId) { this.pageDirectoryId = pageDirectoryId; }
    public PageDirectory getPageDirectory() { return pageDirectory; }
    public void setPageDirectory(PageDirectory pageDirectory) { this.pageDirectory = pageDirectory; }
    public Integer getLocaleId() { return localeId; }
    public void setLocaleId(Integer localeId) { this.localeId = localeId; }
    public Locale getLocale() { return locale; }
    public void setLocale(Locale locale) { this.locale = locale; }
    public String getUrlPath() { return urlPath; }
    public void setUrlPath(String urlPath) { this.urlPath = urlPath; }
    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
    public Integer getCreatorId() { return creatorId; }
    public void setCreatorId(Integer creatorId) { this.creatorId = creatorId; }
    public User getCreator() { return creator; }
    public void setCreator(User creator) { this.creator = creator; }
}
```

FILE: PageDirectoryPath.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;

@Entity
@Table(name = "\"PageDirectoryPath\"", schema = "{{schema}}")
public class PageDirectoryPath {
    @Id
    @Column(name = "PageDirectoryId")
    private Integer pageDirectoryId;

    @OneToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageDirectoryId", insertable = false, updatable = false)
    private PageDirectory pageDirectory;

    @Column(name = "Depth", nullable = false)
    private Integer depth;

    @Column(name = "FullUrlPath", nullable = false)
    private String fullUrlPath;

    public Integer getPageDirectoryId() { return pageDirectoryId; }
    public void setPageDirectoryId(Integer pageDirectoryId) { this.pageDirectoryId = pageDirectoryId; }
    public PageDirectory getPageDirectory() { return pageDirectory; }
    public void setPageDirectory(PageDirectory pageDirectory) { this.pageDirectory = pageDirectory; }
    public Integer getDepth() { return depth; }
    public void setDepth(Integer depth) { this.depth = depth; }
    public String getFullUrlPath() { return fullUrlPath; }
    public void setFullUrlPath(String fullUrlPath) { this.fullUrlPath = fullUrlPath; }
}
```

FILE: PageGroup.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "\"PageGroup\"", schema = "{{schema}}")
public class PageGroup {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageGroupId")
    private Integer pageGroupId;

    @Column(name = "GroupName", nullable = false, length = 64)
    private String groupName;

    @Column(name = "ParentPageGroupId")
    private Integer parentGroupId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "ParentPageGroupId", insertable = false, updatable = false)
    private PageGroup parentPageGroup;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime createDate;

    @Column(name = "CreatorId", nullable = false)
    private Integer creatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User creator;

    @OneToMany(mappedBy = "pageGroup", fetch = FetchType.LAZY)
    private List<PageGroupItem> pageGroupItems = new ArrayList<>();

    @OneToMany(mappedBy = "parentPageGroup", fetch = FetchType.LAZY)
    private List<PageGroup> childPageGroups = new ArrayList<>();

    public Integer getPageGroupId() { return pageGroupId; }
    public void setPageGroupId(Integer pageGroupId) { this.pageGroupId = pageGroupId; }
    public String getGroupName() { return groupName; }
    public void setGroupName(String groupName) { this.groupName = groupName; }
    public Integer getParentGroupId() { return parentGroupId; }
    public void setParentGroupId(Integer parentGroupId) { this.parentGroupId = parentGroupId; }
    public PageGroup getParentPageGroup() { return parentPageGroup; }
    public void setParentPageGroup(PageGroup parentPageGroup) { this.parentPageGroup = parentPageGroup; }
    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
    public Integer getCreatorId() { return creatorId; }
    public void setCreatorId(Integer creatorId) { this.creatorId = creatorId; }
    public User getCreator() { return creator; }
    public void setCreator(User creator) { this.creator = creator; }
    public List<PageGroupItem> getPageGroupItems() { return pageGroupItems; }
    public void setPageGroupItems(List<PageGroupItem> pageGroupItems) { this.pageGroupItems = pageGroupItems; }
    public List<PageGroup> getChildPageGroups() { return childPageGroups; }
    public void setChildPageGroups(List<PageGroup> childPageGroups) { this.childPageGroups = childPageGroups; }
}
```

FILE: PageGroupItem.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@IdClass(PageGroupItemKey.class)
@Table(name = "\"PageGroupItem\"", schema = "{{schema}}")
public class PageGroupItem {
    @Id
    @Column(name = "PageId")
    private Integer pageId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageId", insertable = false, updatable = false)
    private Page page;

    @Id
    @Column(name = "PageGroupId")
    private Integer pageGroupId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageGroupId", insertable = false, updatable = false)
    private PageGroup pageGroup;

    @Column(name = "Ordering", nullable = false)
    private Integer ordering;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime createDate;

    @Column(name = "CreatorId", nullable = false)
    private Integer creatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User creator;

    public Integer getPageId() { return pageId; }
    public void setPageId(Integer pageId) { this.pageId = pageId; }
    public Page getPage() { return page; }
    public void setPage(Page page) { this.page = page; }
    public Integer getPageGroupId() { return pageGroupId; }
    public void setPageGroupId(Integer pageGroupId) { this.pageGroupId = pageGroupId; }
    public PageGroup getPageGroup() { return pageGroup; }
    public void setPageGroup(PageGroup pageGroup) { this.pageGroup = pageGroup; }
    public Integer getOrdering() { return ordering; }
    public void setOrdering(Integer ordering) { this.ordering = ordering; }
    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
    public Integer getCreatorId() { return creatorId; }
    public void setCreatorId(Integer creatorId) { this.creatorId = creatorId; }
    public User getCreator() { return creator; }
    public void setCreator(User creator) { this.creator = creator; }
}
```

FILE: PageGroupItemKey.java | JavaEntity
```java
package Shop;

import java.io.Serializable;
import java.util.Objects;

public class PageGroupItemKey implements Serializable {
    private static final long serialVersionUID = 1L;

    private Integer pageId;
    private Integer pageGroupId;

    public PageGroupItemKey() { }

    public PageGroupItemKey(Integer pageId, Integer pageGroupId) {
        this.pageId = pageId;
        this.pageGroupId = pageGroupId;
    }

    public Integer getPageId() { return pageId; }
    public void setPageId(Integer pageId) { this.pageId = pageId; }
    public Integer getPageGroupId() { return pageGroupId; }
    public void setPageGroupId(Integer pageGroupId) { this.pageGroupId = pageGroupId; }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (!(o instanceof PageGroupItemKey other)) return false;
        return Objects.equals(pageId, other.pageId) && Objects.equals(pageGroupId, other.pageGroupId);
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
@IdClass(PagePublishStatusQueryKey.class)
@Table(name = "\"PagePublishStatusQuery\"", schema = "{{schema}}")
public class PagePublishStatusQuery {
    @Id
    @Column(name = "PageId")
    private Integer pageId;

    @Id
    @Column(name = "PublishStatusQueryId")
    private Short publishStatusQueryId;

    @Column(name = "PageVersionId", nullable = false)
    private Integer pageVersionId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageId", insertable = false, updatable = false)
    private Page page;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageVersionId", insertable = false, updatable = false)
    private PageVersion pageVersion;

    public Integer getPageId() { return pageId; }
    public void setPageId(Integer pageId) { this.pageId = pageId; }
    public Short getPublishStatusQueryId() { return publishStatusQueryId; }
    public void setPublishStatusQueryId(Short publishStatusQueryId) { this.publishStatusQueryId = publishStatusQueryId; }
    public Integer getPageVersionId() { return pageVersionId; }
    public void setPageVersionId(Integer pageVersionId) { this.pageVersionId = pageVersionId; }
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
    private static final long serialVersionUID = 1L;

    private Integer pageId;
    private Short publishStatusQueryId;

    public PagePublishStatusQueryKey() { }

    public PagePublishStatusQueryKey(Integer pageId, Short publishStatusQueryId) {
        this.pageId = pageId;
        this.publishStatusQueryId = publishStatusQueryId;
    }

    public Integer getPageId() { return pageId; }
    public void setPageId(Integer pageId) { this.pageId = pageId; }
    public Short getPublishStatusQueryId() { return publishStatusQueryId; }
    public void setPublishStatusQueryId(Short publishStatusQueryId) { this.publishStatusQueryId = publishStatusQueryId; }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (!(o instanceof PagePublishStatusQueryKey other)) return false;
        return Objects.equals(pageId, other.pageId) && Objects.equals(publishStatusQueryId, other.publishStatusQueryId);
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
@IdClass(PageTagKey.class)
@Table(name = "\"PageTag\"", schema = "{{schema}}")
public class PageTag {
    @Id
    @Column(name = "PageId")
    private Integer pageId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageId", insertable = false, updatable = false)
    private Page page;

    @Id
    @Column(name = "TagId")
    private Integer tagId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "TagId", insertable = false, updatable = false)
    private Tag tag;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime createDate;

    @Column(name = "CreatorId", nullable = false)
    private Integer creatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User creator;

    public Integer getPageId() { return pageId; }
    public void setPageId(Integer pageId) { this.pageId = pageId; }
    public Page getPage() { return page; }
    public void setPage(Page page) { this.page = page; }
    public Integer getTagId() { return tagId; }
    public void setTagId(Integer tagId) { this.tagId = tagId; }
    public Tag getTag() { return tag; }
    public void setTag(Tag tag) { this.tag = tag; }
    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
    public Integer getCreatorId() { return creatorId; }
    public void setCreatorId(Integer creatorId) { this.creatorId = creatorId; }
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
    private static final long serialVersionUID = 1L;

    private Integer pageId;
    private Integer tagId;

    public PageTagKey() { }

    public PageTagKey(Integer pageId, Integer tagId) {
        this.pageId = pageId;
        this.tagId = tagId;
    }

    public Integer getPageId() { return pageId; }
    public void setPageId(Integer pageId) { this.pageId = pageId; }
    public Integer getTagId() { return tagId; }
    public void setTagId(Integer tagId) { this.tagId = tagId; }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (!(o instanceof PageTagKey other)) return false;
        return Objects.equals(pageId, other.pageId) && Objects.equals(tagId, other.tagId);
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
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "\"PageTemplate\"", schema = "{{schema}}")
public class PageTemplate {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageTemplateId")
    private Integer pageTemplateId;

    @Column(name = "PageTypeId", nullable = false)
    private Integer pageTypeId;

    @Column(name = "FileName", nullable = false, length = 100)
    private String fileName;

    @Column(name = "FullPath", nullable = false, length = 400)
    private String fullPath;

    @Column(name = "Name", nullable = false, length = 100)
    private String name;

    @Column(name = "Description")
    private String description;

    @Column(name = "CustomEntityDefinitionCode", length = 6)
    private String customEntityDefinitionCode;

    @Column(name = "CustomEntityModelType", length = 400)
    private String customEntityModelType;

    @Column(name = "IsArchived", nullable = false)
    private Boolean isArchived;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime createDate;

    @Column(name = "UpdateDate", nullable = false)
    private LocalDateTime updateDate;

    @OneToMany(mappedBy = "pageTemplate", fetch = FetchType.LAZY)
    private List<PageTemplateRegion> pageTemplateRegions = new ArrayList<>();

    @OneToMany(mappedBy = "pageTemplate", fetch = FetchType.LAZY)
    private List<PageVersion> pageVersions = new ArrayList<>();

    public Integer getPageTemplateId() { return pageTemplateId; }
    public void setPageTemplateId(Integer pageTemplateId) { this.pageTemplateId = pageTemplateId; }
    public Integer getPageTypeId() { return pageTypeId; }
    public void setPageTypeId(Integer pageTypeId) { this.pageTypeId = pageTypeId; }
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
    public Boolean getIsArchived() { return isArchived; }
    public void setIsArchived(Boolean isArchived) { this.isArchived = isArchived; }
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
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "\"PageTemplateRegion\"", schema = "{{schema}}")
public class PageTemplateRegion {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageTemplateRegionId")
    private Integer pageTemplateRegionId;

    @Column(name = "PageTemplateId", nullable = false)
    private Integer pageTemplateId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageTemplateId", insertable = false, updatable = false)
    private PageTemplate pageTemplate;

    @Column(name = "Name", nullable = false, length = 50)
    private String name;

    @Column(name = "IsCustomEntityRegion", nullable = false)
    private Boolean isCustomEntityRegion;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime createDate;

    @Column(name = "UpdateDate", nullable = false)
    private LocalDateTime updateDate;

    @OneToMany(mappedBy = "pageTemplateRegion", fetch = FetchType.LAZY)
    private List<PageVersionBlock> pageVersionBlocks = new ArrayList<>();

    public Integer getPageTemplateRegionId() { return pageTemplateRegionId; }
    public void setPageTemplateRegionId(Integer pageTemplateRegionId) { this.pageTemplateRegionId = pageTemplateRegionId; }
    public Integer getPageTemplateId() { return pageTemplateId; }
    public void setPageTemplateId(Integer pageTemplateId) { this.pageTemplateId = pageTemplateId; }
    public PageTemplate getPageTemplate() { return pageTemplate; }
    public void setPageTemplate(PageTemplate pageTemplate) { this.pageTemplate = pageTemplate; }
    public String getName() { return name; }
    public void setName(String name) { this.name = name; }
    public Boolean getIsCustomEntityRegion() { return isCustomEntityRegion; }
    public void setIsCustomEntityRegion(Boolean isCustomEntityRegion) { this.isCustomEntityRegion = isCustomEntityRegion; }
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
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "\"PageVersion\"", schema = "{{schema}}")
public class PageVersion {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageVersionId")
    private Integer pageVersionId;

    @Column(name = "PageId", nullable = false)
    private Integer pageId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageId", insertable = false, updatable = false)
    private Page page;

    @Column(name = "PageTemplateId", nullable = false)
    private Integer pageTemplateId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageTemplateId", insertable = false, updatable = false)
    private PageTemplate pageTemplate;

    @Column(name = "DisplayVersion", nullable = false)
    private Integer displayVersion;

    @Column(name = "Title", nullable = false, length = 300)
    private String title;

    @Column(name = "MetaDescription", length = 300)
    private String metaDescription;

    @Column(name = "WorkFlowStatusId", nullable = false)
    private Integer workFlowStatusId;

    @Column(name = "ExcludeFromSitemap", nullable = false)
    private Boolean excludeFromSitemap;

    @Column(name = "OpenGraphTitle", length = 300)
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
    private Integer creatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User creator;

    @OneToMany(mappedBy = "pageVersion", fetch = FetchType.LAZY)
    private List<PagePublishStatusQuery> pagePublishStatusQueries = new ArrayList<>();

    @OneToMany(mappedBy = "pageVersion", fetch = FetchType.LAZY)
    private List<PageVersionBlock> pageVersionBlocks = new ArrayList<>();

    public Integer getPageVersionId() { return pageVersionId; }
    public void setPageVersionId(Integer pageVersionId) { this.pageVersionId = pageVersionId; }
    public Integer getPageId() { return pageId; }
    public void setPageId(Integer pageId) { this.pageId = pageId; }
    public Page getPage() { return page; }
    public void setPage(Page page) { this.page = page; }
    public Integer getPageTemplateId() { return pageTemplateId; }
    public void setPageTemplateId(Integer pageTemplateId) { this.pageTemplateId = pageTemplateId; }
    public PageTemplate getPageTemplate() { return pageTemplate; }
    public void setPageTemplate(PageTemplate pageTemplate) { this.pageTemplate = pageTemplate; }
    public Integer getDisplayVersion() { return displayVersion; }
    public void setDisplayVersion(Integer displayVersion) { this.displayVersion = displayVersion; }
    public String getTitle() { return title; }
    public void setTitle(String title) { this.title = title; }
    public String getMetaDescription() { return metaDescription; }
    public void setMetaDescription(String metaDescription) { this.metaDescription = metaDescription; }
    public Integer getWorkFlowStatusId() { return workFlowStatusId; }
    public void setWorkFlowStatusId(Integer workFlowStatusId) { this.workFlowStatusId = workFlowStatusId; }
    public Boolean getExcludeFromSitemap() { return excludeFromSitemap; }
    public void setExcludeFromSitemap(Boolean excludeFromSitemap) { this.excludeFromSitemap = excludeFromSitemap; }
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
    public Integer getCreatorId() { return creatorId; }
    public void setCreatorId(Integer creatorId) { this.creatorId = creatorId; }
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
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@Table(name = "\"PageVersionBlock\"", schema = "{{schema}}")
public class PageVersionBlock {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageVersionBlockId")
    private Integer pageVersionBlockId;

    @Column(name = "PageVersionId", nullable = false)
    private Integer pageVersionId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageVersionId", insertable = false, updatable = false)
    private PageVersion pageVersion;

    @Column(name = "PageTemplateRegionId", nullable = false)
    private Integer pageTemplateRegionId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageTemplateRegionId", insertable = false, updatable = false)
    private PageTemplateRegion pageTemplateRegion;

    @Column(name = "PageBlockTypeId", nullable = false)
    private Integer pageBlockTypeId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageBlockTypeId", insertable = false, updatable = false)
    private PageBlockType pageBlockType;

    @Column(name = "SerializedData", nullable = false)
    private String serializedData;

    @Column(name = "Ordering", nullable = false)
    private Integer ordering;

    @Column(name = "PageBlockTypeTemplateId")
    private Integer pageBlockTypeTemplateId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageBlockTypeTemplateId", insertable = false, updatable = false)
    private PageBlockTypeTemplate pageBlockTypeTemplate;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime createDate;

    @Column(name = "CreatorId", nullable = false)
    private Integer creatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User creator;

    @Column(name = "UpdateDate", nullable = false)
    private LocalDateTime updateDate;

    public Integer getPageVersionBlockId() { return pageVersionBlockId; }
    public void setPageVersionBlockId(Integer pageVersionBlockId) { this.pageVersionBlockId = pageVersionBlockId; }
    public Integer getPageVersionId() { return pageVersionId; }
    public void setPageVersionId(Integer pageVersionId) { this.pageVersionId = pageVersionId; }
    public PageVersion getPageVersion() { return pageVersion; }
    public void setPageVersion(PageVersion pageVersion) { this.pageVersion = pageVersion; }
    public Integer getPageTemplateRegionId() { return pageTemplateRegionId; }
    public void setPageTemplateRegionId(Integer pageTemplateRegionId) { this.pageTemplateRegionId = pageTemplateRegionId; }
    public PageTemplateRegion getPageTemplateRegion() { return pageTemplateRegion; }
    public void setPageTemplateRegion(PageTemplateRegion pageTemplateRegion) { this.pageTemplateRegion = pageTemplateRegion; }
    public Integer getPageBlockTypeId() { return pageBlockTypeId; }
    public void setPageBlockTypeId(Integer pageBlockTypeId) { this.pageBlockTypeId = pageBlockTypeId; }
    public PageBlockType getPageBlockType() { return pageBlockType; }
    public void setPageBlockType(PageBlockType pageBlockType) { this.pageBlockType = pageBlockType; }
    public String getSerializedData() { return serializedData; }
    public void setSerializedData(String serializedData) { this.serializedData = serializedData; }
    public Integer getOrdering() { return ordering; }
    public void setOrdering(Integer ordering) { this.ordering = ordering; }
    public Integer getPageBlockTypeTemplateId() { return pageBlockTypeTemplateId; }
    public void setPageBlockTypeTemplateId(Integer pageBlockTypeTemplateId) { this.pageBlockTypeTemplateId = pageBlockTypeTemplateId; }
    public PageBlockTypeTemplate getPageBlockTypeTemplate() { return pageBlockTypeTemplate; }
    public void setPageBlockTypeTemplate(PageBlockTypeTemplate pageBlockTypeTemplate) { this.pageBlockTypeTemplate = pageBlockTypeTemplate; }
    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
    public Integer getCreatorId() { return creatorId; }
    public void setCreatorId(Integer creatorId) { this.creatorId = creatorId; }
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
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "\"Permission\"", schema = "{{schema}}")
public class Permission {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PermissionId")
    private Integer permissionId;

    @Column(name = "EntityDefinitionCode", length = 6)
    private String entityDefinitionCode;

    @Column(name = "PermissionCode", nullable = false, length = 6)
    private String permissionCode;

    @OneToMany(mappedBy = "permission", fetch = FetchType.LAZY)
    private List<RolePermission> rolePermissions = new ArrayList<>();

    public Integer getPermissionId() { return permissionId; }
    public void setPermissionId(Integer permissionId) { this.permissionId = permissionId; }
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
package Shop;

import jakarta.persistence.*;
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "\"Role\"", schema = "{{schema}}")
public class Role {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "RoleId")
    private Integer roleId;

    @Column(name = "Title", nullable = false, length = 50)
    private String title;

    @Column(name = "RoleCode", length = 3)
    private String roleCode;

    @Column(name = "UserAreaCode", nullable = false, length = 3)
    private String userAreaCode;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "UserAreaCode", insertable = false, updatable = false)
    private UserArea userArea;

    @OneToMany(mappedBy = "role", fetch = FetchType.LAZY)
    private List<RolePermission> rolePermissions = new ArrayList<>();

    @OneToMany(mappedBy = "role", fetch = FetchType.LAZY)
    private List<PageAccessRule> pageAccessRules = new ArrayList<>();

    @OneToMany(mappedBy = "role", fetch = FetchType.LAZY)
    private List<PageDirectoryAccessRule> pageDirectoryAccessRules = new ArrayList<>();

    public Integer getRoleId() { return roleId; }
    public void setRoleId(Integer roleId) { this.roleId = roleId; }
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

FILE: RolePermission.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;

@Entity
@IdClass(RolePermissionKey.class)
@Table(name = "\"RolePermission\"", schema = "{{schema}}")
public class RolePermission {
    @Id
    @Column(name = "RoleId")
    private Integer roleId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "RoleId", insertable = false, updatable = false)
    private Role role;

    @Id
    @Column(name = "PermissionId")
    private Integer permissionId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PermissionId", insertable = false, updatable = false)
    private Permission permission;

    public Integer getRoleId() { return roleId; }
    public void setRoleId(Integer roleId) { this.roleId = roleId; }
    public Role getRole() { return role; }
    public void setRole(Role role) { this.role = role; }
    public Integer getPermissionId() { return permissionId; }
    public void setPermissionId(Integer permissionId) { this.permissionId = permissionId; }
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
    private static final long serialVersionUID = 1L;

    private Integer roleId;
    private Integer permissionId;

    public RolePermissionKey() { }

    public RolePermissionKey(Integer roleId, Integer permissionId) {
        this.roleId = roleId;
        this.permissionId = permissionId;
    }

    public Integer getRoleId() { return roleId; }
    public void setRoleId(Integer roleId) { this.roleId = roleId; }
    public Integer getPermissionId() { return permissionId; }
    public void setPermissionId(Integer permissionId) { this.permissionId = permissionId; }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (!(o instanceof RolePermissionKey other)) return false;
        return Objects.equals(roleId, other.roleId) && Objects.equals(permissionId, other.permissionId);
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
@Table(name = "\"Tag\"", schema = "{{schema}}")
public class Tag {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "TagId")
    private Integer tagId;

    @Column(name = "TagText", nullable = false, length = 32)
    private String tagText;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime createDate;

    public Integer getTagId() { return tagId; }
    public void setTagId(Integer tagId) { this.tagId = tagId; }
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

@Entity
@Table(name = "\"User\"", schema = "{{schema}}")
public class User {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "UserId")
    private Integer userId;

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
    private String username;

    @Column(name = "UniqueUsername", nullable = false, length = 150)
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
    private Boolean requirePasswordChange;

    @Column(name = "RoleId", nullable = false)
    private Integer roleId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "RoleId", insertable = false, updatable = false)
    private Role role;

    @Column(name = "UserAreaCode", nullable = false, length = 3)
    private String userAreaCode;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "UserAreaCode", insertable = false, updatable = false)
    private UserArea userArea;

    @Column(name = "IsSystemAccount")
    private Boolean isSystemAccount;

    @Column(name = "AccountVerifiedDate")
    private LocalDateTime accountVerifiedDate;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime createDate;

    @Column(name = "CreatorId")
    private Integer creatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User creator;

    public Integer getUserId() { return userId; }
    public void setUserId(Integer userId) { this.userId = userId; }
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
    public Boolean getRequirePasswordChange() { return requirePasswordChange; }
    public void setRequirePasswordChange(Boolean requirePasswordChange) { this.requirePasswordChange = requirePasswordChange; }
    public Integer getRoleId() { return roleId; }
    public void setRoleId(Integer roleId) { this.roleId = roleId; }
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
package Shop;

import jakarta.persistence.*;
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "\"UserArea\"", schema = "{{schema}}")
public class UserArea {
    @Id
    @Column(name = "UserAreaCode", length = 3)
    private String userAreaCode;

    @Column(name = "Name", length = 20)
    private String name;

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

FILE: AuthenticateUserCredentialsGetUser.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AuthenticateUserCredentialsGetUser {
    private static final String JPQL = """
        SELECT u FROM User u
        WHERE u.userAreaCode = :userAreaCode
        AND u.isSystemAccount = FALSE AND u.deletedDate IS NULL AND u.deactivatedDate IS NULL
        AND u.uniqueUsername = :uniqueUsername
        """;

    public static TypedQuery<User> authenticateUserCredentialsGetUser(EntityManager em, String userAreaCode, String uniqueUsername) {
        TypedQuery<User> query = em.createQuery(JPQL, User.class);
        query.setParameter("userAreaCode", userAreaCode);
        query.setParameter("uniqueUsername", uniqueUsername);
        query.setMaxResults(1);
        return query;
    }
}
```

FILE: AuthenticateUserCredentialsGetUser.jpql | JpqlQuery
```sql
SELECT u FROM User u
WHERE u.userAreaCode = :userAreaCode
AND u.isSystemAccount = FALSE AND u.deletedDate IS NULL AND u.deactivatedDate IS NULL
AND u.uniqueUsername = :uniqueUsername
```

FILE: GetAllActiveLocalesGetAllLocales.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllActiveLocalesGetAllLocales {
    private static final String JPQL = """
        SELECT l FROM Locale l
        WHERE l.isActive = TRUE
        ORDER BY l.localeName
        """;

    public static TypedQuery<Locale> getAllActiveLocalesGetAllLocales(EntityManager em) {
        return em.createQuery(JPQL, Locale.class);
    }
}
```

FILE: GetAllActiveLocalesGetAllLocales.jpql | JpqlQuery
```sql
SELECT l FROM Locale l
WHERE l.isActive = TRUE
ORDER BY l.localeName
```

FILE: GetAllPageBlockTypeSummariesQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
import org.eclipse.persistence.annotations.BatchFetchType;
import org.eclipse.persistence.config.QueryHints;

public class GetAllPageBlockTypeSummariesQuery {
    private static final String JPQL = """
        SELECT t FROM PageBlockType t
        WHERE t.isArchived = FALSE
        ORDER BY t.name
        """;

    public static TypedQuery<PageBlockType> getAllPageBlockTypeSummariesQuery(EntityManager em) {
        TypedQuery<PageBlockType> query = em.createQuery(JPQL, PageBlockType.class);
        query.setHint(QueryHints.BATCH_TYPE, BatchFetchType.IN);
        query.setHint(QueryHints.BATCH, "t.pageBlockTemplates");
        return query;
    }
}
```

FILE: GetAllPageBlockTypeSummariesQuery.jpql | JpqlQuery
```sql
SELECT t FROM PageBlockType t
WHERE t.isArchived = FALSE
ORDER BY t.name
```

FILE: GetAllPageDirectoryRoutesExecute.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
import org.eclipse.persistence.annotations.BatchFetchType;
import org.eclipse.persistence.config.QueryHints;

public class GetAllPageDirectoryRoutesExecute {
    private static final String JPQL = """
        SELECT d FROM PageDirectory d
        """;

    public static TypedQuery<PageDirectory> getAllPageDirectoryRoutesExecute(EntityManager em) {
        TypedQuery<PageDirectory> query = em.createQuery(JPQL, PageDirectory.class);
        query.setHint(QueryHints.BATCH_TYPE, BatchFetchType.IN);
        query.setHint(QueryHints.BATCH, "d.accessRules");
        query.setHint(QueryHints.BATCH, "d.pageDirectoryLocales");
        return query;
    }
}
```

FILE: GetAllPageDirectoryRoutesExecute.jpql | JpqlQuery
```sql
SELECT d FROM PageDirectory d
```

FILE: GetAllPageGroupMicroSummariesExecute.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetAllPageGroupMicroSummariesExecute {
    private static final String JPQL = """
        SELECT g.groupName, g.pageGroupId, g.parentGroupId FROM PageGroup g
        ORDER BY g.groupName
        """;

    public static Query getAllPageGroupMicroSummariesExecute(EntityManager em) {
        return em.createQuery(JPQL);
    }
}
```

FILE: GetAllPageGroupMicroSummariesExecute.jpql | JpqlQuery
```sql
SELECT g.groupName, g.pageGroupId, g.parentGroupId FROM PageGroup g
ORDER BY g.groupName
```

FILE: GetAllPageGroupSummariesExecute.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetAllPageGroupSummariesExecute {
    private static final String JPQL = """
        SELECT g, c, (SELECT COUNT(i) FROM PageGroupItem i WHERE i.pageGroupId = g.pageGroupId)
        FROM PageGroup g JOIN g.creator c
        ORDER BY g.groupName
        """;

    public static Query getAllPageGroupSummariesExecute(EntityManager em) {
        return em.createQuery(JPQL);
    }
}
```

FILE: GetAllPageGroupSummariesExecute.jpql | JpqlQuery
```sql
SELECT g, c, (SELECT COUNT(i) FROM PageGroupItem i WHERE i.pageGroupId = g.pageGroupId)
FROM PageGroup g JOIN g.creator c
ORDER BY g.groupName
```

FILE: GetAllPageTemplateMicroSummariesExecute.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllPageTemplateMicroSummariesExecute {
    private static final String JPQL = """
        SELECT t FROM PageTemplate t
        WHERE t.isArchived = FALSE
        ORDER BY t.fileName
        """;

    public static TypedQuery<PageTemplate> getAllPageTemplateMicroSummariesExecute(EntityManager em) {
        return em.createQuery(JPQL, PageTemplate.class);
    }
}
```

FILE: GetAllPageTemplateMicroSummariesExecute.jpql | JpqlQuery
```sql
SELECT t FROM PageTemplate t
WHERE t.isArchived = FALSE
ORDER BY t.fileName
```

FILE: GetPageAccessRuleSetDetailsByPageIdExecute.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
import org.eclipse.persistence.annotations.BatchFetchType;
import org.eclipse.persistence.config.QueryHints;

public class GetPageAccessRuleSetDetailsByPageIdExecute {
    private static final String JPQL = """
        SELECT p FROM Page p
        WHERE p.pageId = :pageId
        """;

    public static TypedQuery<Page> getPageAccessRuleSetDetailsByPageIdExecute(EntityManager em, int pageId) {
        TypedQuery<Page> query = em.createQuery(JPQL, Page.class);
        query.setParameter("pageId", pageId);
        query.setHint(QueryHints.BATCH_TYPE, BatchFetchType.IN);
        query.setHint(QueryHints.BATCH, "p.accessRules");
        query.setMaxResults(2);
        return query;
    }
}
```

FILE: GetPageAccessRuleSetDetailsByPageIdExecute.jpql | JpqlQuery
```sql
SELECT p FROM Page p
WHERE p.pageId = :pageId
```

FILE: GetPageAccessRuleSetDetailsByPageIdMapInheritedRules.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
import org.eclipse.persistence.annotations.BatchFetchType;
import org.eclipse.persistence.config.QueryHints;

public class GetPageAccessRuleSetDetailsByPageIdMapInheritedRules {
    private static final String JPQL = """
        SELECT c FROM PageDirectoryClosure c
        JOIN FETCH c.ancestorPageDirectory a
        LEFT JOIN FETCH a.pageDirectoryPath
        WHERE c.descendantPageDirectoryId = :pageDirectoryId
        AND EXISTS (SELECT r FROM PageDirectoryAccessRule r WHERE r.pageDirectoryId = c.ancestorPageDirectoryId)
        ORDER BY c.distance DESC
        """;

    public static TypedQuery<PageDirectoryClosure> getPageAccessRuleSetDetailsByPageIdMapInheritedRules(EntityManager em, int pageDirectoryId) {
        TypedQuery<PageDirectoryClosure> query = em.createQuery(JPQL, PageDirectoryClosure.class);
        query.setParameter("pageDirectoryId", pageDirectoryId);
        query.setHint(QueryHints.BATCH_TYPE, BatchFetchType.IN);
        query.setHint(QueryHints.BATCH, "c.ancestorPageDirectory.accessRules");
        return query;
    }
}
```

FILE: GetPageAccessRuleSetDetailsByPageIdMapInheritedRules.jpql | JpqlQuery
```sql
SELECT c FROM PageDirectoryClosure c
JOIN FETCH c.ancestorPageDirectory a
LEFT JOIN FETCH a.pageDirectoryPath
WHERE c.descendantPageDirectoryId = :pageDirectoryId
AND EXISTS (SELECT r FROM PageDirectoryAccessRule r WHERE r.pageDirectoryId = c.ancestorPageDirectoryId)
ORDER BY c.distance DESC
```

FILE: GetPageDetailsByIdGetPageVersionById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
import org.eclipse.persistence.annotations.BatchFetchType;
import org.eclipse.persistence.config.QueryHints;

public class GetPageDetailsByIdGetPageVersionById {
    private static final String JPQL = """
        SELECT v FROM PageVersion v
        JOIN FETCH v.creator
        JOIN FETCH v.pageTemplate t
        JOIN FETCH v.page p
        JOIN FETCH p.creator
        LEFT JOIN FETCH v.openGraphImageAsset o
        LEFT JOIN FETCH o.creator
        WHERE t.isArchived = FALSE
        AND v.pageId = :id
        ORDER BY CASE WHEN v.workFlowStatusId = 1 THEN 1 ELSE 0 END DESC,
        CASE WHEN v.workFlowStatusId = 4 THEN 1 ELSE 0 END DESC,
        v.createDate DESC
        """;

    public static TypedQuery<PageVersion> getPageDetailsByIdGetPageVersionById(EntityManager em, int id) {
        TypedQuery<PageVersion> query = em.createQuery(JPQL, PageVersion.class);
        query.setParameter("id", id);
        query.setHint(QueryHints.BATCH_TYPE, BatchFetchType.IN);
        query.setHint(QueryHints.BATCH, "v.page.pageTags");
        query.setHint(QueryHints.BATCH, "v.page.pageTags.tag");
        query.setMaxResults(1);
        return query;
    }
}
```

FILE: GetPageDetailsByIdGetPageVersionById.jpql | JpqlQuery
```sql
SELECT v FROM PageVersion v
JOIN FETCH v.creator
JOIN FETCH v.pageTemplate t
JOIN FETCH v.page p
JOIN FETCH p.creator
LEFT JOIN FETCH v.openGraphImageAsset o
LEFT JOIN FETCH o.creator
WHERE t.isArchived = FALSE
AND v.pageId = :id
ORDER BY CASE WHEN v.workFlowStatusId = 1 THEN 1 ELSE 0 END DESC,
CASE WHEN v.workFlowStatusId = 4 THEN 1 ELSE 0 END DESC,
v.createDate DESC
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdExecute.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
import org.eclipse.persistence.annotations.BatchFetchType;
import org.eclipse.persistence.config.QueryHints;

public class GetPageDirectoryAccessDetailsByPageDirectoryIdExecute {
    private static final String JPQL = """
        SELECT d FROM PageDirectory d
        WHERE d.pageDirectoryId = :pageDirectoryId
        """;

    public static TypedQuery<PageDirectory> getPageDirectoryAccessDetailsByPageDirectoryIdExecute(EntityManager em, int pageDirectoryId) {
        TypedQuery<PageDirectory> query = em.createQuery(JPQL, PageDirectory.class);
        query.setParameter("pageDirectoryId", pageDirectoryId);
        query.setHint(QueryHints.BATCH_TYPE, BatchFetchType.IN);
        query.setHint(QueryHints.BATCH, "d.accessRules");
        query.setMaxResults(2);
        return query;
    }
}
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdExecute.jpql | JpqlQuery
```sql
SELECT d FROM PageDirectory d
WHERE d.pageDirectoryId = :pageDirectoryId
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdMapInheritedRules.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
import org.eclipse.persistence.annotations.BatchFetchType;
import org.eclipse.persistence.config.QueryHints;

public class GetPageDirectoryAccessDetailsByPageDirectoryIdMapInheritedRules {
    private static final String JPQL = """
        SELECT c FROM PageDirectoryClosure c
        JOIN FETCH c.ancestorPageDirectory a
        LEFT JOIN FETCH a.pageDirectoryPath
        WHERE c.descendantPageDirectoryId = :pageDirectoryId
        AND c.ancestorPageDirectoryId <> c.descendantPageDirectoryId
        AND EXISTS (SELECT r FROM PageDirectoryAccessRule r WHERE r.pageDirectoryId = c.ancestorPageDirectoryId)
        ORDER BY c.distance DESC
        """;

    public static TypedQuery<PageDirectoryClosure> getPageDirectoryAccessDetailsByPageDirectoryIdMapInheritedRules(EntityManager em, int pageDirectoryId) {
        TypedQuery<PageDirectoryClosure> query = em.createQuery(JPQL, PageDirectoryClosure.class);
        query.setParameter("pageDirectoryId", pageDirectoryId);
        query.setHint(QueryHints.BATCH_TYPE, BatchFetchType.IN);
        query.setHint(QueryHints.BATCH, "c.ancestorPageDirectory.accessRules");
        return query;
    }
}
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdMapInheritedRules.jpql | JpqlQuery
```sql
SELECT c FROM PageDirectoryClosure c
JOIN FETCH c.ancestorPageDirectory a
LEFT JOIN FETCH a.pageDirectoryPath
WHERE c.descendantPageDirectoryId = :pageDirectoryId
AND c.ancestorPageDirectoryId <> c.descendantPageDirectoryId
AND EXISTS (SELECT r FROM PageDirectoryAccessRule r WHERE r.pageDirectoryId = c.ancestorPageDirectoryId)
ORDER BY c.distance DESC
```

FILE: GetPageDirectoryEntityMicroSummariesByIdRangeExecute.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;
import java.util.Collection;

public class GetPageDirectoryEntityMicroSummariesByIdRangeExecute {
    private static final String JPQL = """
        SELECT d.pageDirectoryId, COALESCE(d.name, d.urlPath) FROM PageDirectory d
        WHERE d.pageDirectoryId IN :pageDirectoryIds
        """;

    public static Query getPageDirectoryEntityMicroSummariesByIdRangeExecute(EntityManager em, Collection<Integer> pageDirectoryIds) {
        Query query = em.createQuery(JPQL);
        query.setParameter("pageDirectoryIds", pageDirectoryIds);
        return query;
    }
}
```

FILE: GetPageDirectoryEntityMicroSummariesByIdRangeExecute.jpql | JpqlQuery
```sql
SELECT d.pageDirectoryId, COALESCE(d.name, d.urlPath) FROM PageDirectory d
WHERE d.pageDirectoryId IN :pageDirectoryIds
```

FILE: GetPageDirectoryTreeExecute.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageDirectoryTreeExecute {
    private static final String JPQL = """
        SELECT c, d, (SELECT COUNT(p) FROM Page p WHERE p.pageDirectoryId = d.pageDirectoryId)
        FROM PageDirectory d JOIN d.creator c
        """;

    public static Query getPageDirectoryTreeExecute(EntityManager em) {
        return em.createQuery(JPQL);
    }
}
```

FILE: GetPageDirectoryTreeExecute.jpql | JpqlQuery
```sql
SELECT c, d, (SELECT COUNT(p) FROM Page p WHERE p.pageDirectoryId = d.pageDirectoryId)
FROM PageDirectory d JOIN d.creator c
```

FILE: GetPageRegionDetailsByPageVersionIdGetPageVersionBlocks.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageRegionDetailsByPageVersionIdGetPageVersionBlocks {
    private static final String JPQL = """
        SELECT m FROM PageVersionBlock m
        WHERE m.pageBlockType.isArchived = FALSE
        AND m.pageVersionId = :pageVersionId
        """;

    public static TypedQuery<PageVersionBlock> getPageRegionDetailsByPageVersionIdGetPageVersionBlocks(EntityManager em, int pageVersionId) {
        TypedQuery<PageVersionBlock> query = em.createQuery(JPQL, PageVersionBlock.class);
        query.setParameter("pageVersionId", pageVersionId);
        return query;
    }
}
```

FILE: GetPageRegionDetailsByPageVersionIdGetPageVersionBlocks.jpql | JpqlQuery
```sql
SELECT m FROM PageVersionBlock m
WHERE m.pageBlockType.isArchived = FALSE
AND m.pageVersionId = :pageVersionId
```

FILE: GetPageRenderDetailsByIdQueryPage.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
import org.eclipse.persistence.annotations.BatchFetchType;
import org.eclipse.persistence.config.QueryHints;

public class GetPageRenderDetailsByIdQueryPage {
    private static final String JPQL = """
        SELECT v FROM PageVersion v
        JOIN FETCH v.page
        LEFT JOIN FETCH v.openGraphImageAsset
        JOIN FETCH v.pageTemplate t
        WHERE t.isArchived = FALSE
        AND v.pageId = :pageId
        AND v.pageVersionId = :pageVersionId
        """;

    public static TypedQuery<PageVersion> getPageRenderDetailsByIdQueryPage(EntityManager em, int pageId, int pageVersionId) {
        TypedQuery<PageVersion> query = em.createQuery(JPQL, PageVersion.class);
        query.setParameter("pageId", pageId);
        query.setParameter("pageVersionId", pageVersionId);
        query.setHint(QueryHints.BATCH_TYPE, BatchFetchType.IN);
        query.setHint(QueryHints.BATCH, "v.pageTemplate.pageTemplateRegions");
        query.setMaxResults(1);
        return query;
    }
}
```

FILE: GetPageRenderDetailsByIdQueryPage.jpql | JpqlQuery
```sql
SELECT v FROM PageVersion v
JOIN FETCH v.page
LEFT JOIN FETCH v.openGraphImageAsset
JOIN FETCH v.pageTemplate t
WHERE t.isArchived = FALSE
AND v.pageId = :pageId
AND v.pageVersionId = :pageVersionId
```

FILE: GetPageRenderDetailsByIdGetPageBlocks.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageRenderDetailsByIdGetPageBlocks {
    private static final String JPQL = """
        SELECT m FROM PageVersionBlock m
        WHERE m.pageBlockType.isArchived = FALSE
        AND m.pageVersionId = :pageVersionId
        """;

    public static TypedQuery<PageVersionBlock> getPageRenderDetailsByIdGetPageBlocks(EntityManager em, int pageVersionId) {
        TypedQuery<PageVersionBlock> query = em.createQuery(JPQL, PageVersionBlock.class);
        query.setParameter("pageVersionId", pageVersionId);
        return query;
    }
}
```

FILE: GetPageRenderDetailsByIdGetPageBlocks.jpql | JpqlQuery
```sql
SELECT m FROM PageVersionBlock m
WHERE m.pageBlockType.isArchived = FALSE
AND m.pageVersionId = :pageVersionId
```

FILE: GetPageRenderDetailsByIdRangeGetPageBlocks.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
import java.util.Collection;

public class GetPageRenderDetailsByIdRangeGetPageBlocks {
    private static final String JPQL = """
        SELECT m FROM PageVersionBlock m
        WHERE m.pageBlockType.isArchived = FALSE
        AND m.pageVersionId IN :versionIds
        """;

    public static TypedQuery<PageVersionBlock> getPageRenderDetailsByIdRangeGetPageBlocks(EntityManager em, Collection<Integer> versionIds) {
        TypedQuery<PageVersionBlock> query = em.createQuery(JPQL, PageVersionBlock.class);
        query.setParameter("versionIds", versionIds);
        return query;
    }
}
```

FILE: GetPageRenderDetailsByIdRangeGetPageBlocks.jpql | JpqlQuery
```sql
SELECT m FROM PageVersionBlock m
WHERE m.pageBlockType.isArchived = FALSE
AND m.pageVersionId IN :versionIds
```

FILE: GetPageRenderSummaryByIdQueryPage.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageRenderSummaryByIdQueryPage {
    private static final String JPQL = """
        SELECT v FROM PageVersion v
        LEFT JOIN FETCH v.openGraphImageAsset
        WHERE v.pageTemplate.isArchived = FALSE
        AND v.pageId = :pageId
        AND v.pageVersionId = :pageVersionId
        """;

    public static TypedQuery<PageVersion> getPageRenderSummaryByIdQueryPage(EntityManager em, int pageId, int pageVersionId) {
        TypedQuery<PageVersion> query = em.createQuery(JPQL, PageVersion.class);
        query.setParameter("pageId", pageId);
        query.setParameter("pageVersionId", pageVersionId);
        query.setMaxResults(1);
        return query;
    }
}
```

FILE: GetPageRenderSummaryByIdQueryPage.jpql | JpqlQuery
```sql
SELECT v FROM PageVersion v
LEFT JOIN FETCH v.openGraphImageAsset
WHERE v.pageTemplate.isArchived = FALSE
AND v.pageId = :pageId
AND v.pageVersionId = :pageVersionId
```

FILE: GetPageRouteLookupGetPages.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
import org.eclipse.persistence.annotations.BatchFetchType;
import org.eclipse.persistence.config.QueryHints;

public class GetPageRouteLookupGetPages {
    private static final String JPQL = """
        SELECT p FROM Page p
        """;

    public static TypedQuery<Page> getPageRouteLookupGetPages(EntityManager em) {
        TypedQuery<Page> query = em.createQuery(JPQL, Page.class);
        query.setHint(QueryHints.BATCH_TYPE, BatchFetchType.IN);
        query.setHint(QueryHints.BATCH, "p.accessRules");
        return query;
    }
}
```

FILE: GetPageRouteLookupGetPages.jpql | JpqlQuery
```sql
SELECT p FROM Page p
```

FILE: GetPageRouteLookupGetPageVersions.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageRouteLookupGetPageVersions {
    private static final String JPQL = """
        SELECT v.pageId, v.pageVersionId, v.title, v.workFlowStatusId, v.createDate, v.excludeFromSitemap, v.pageTemplateId
        FROM PageVersion v
        WHERE v.pageTemplate.isArchived = FALSE
        """;

    public static Query getPageRouteLookupGetPageVersions(EntityManager em) {
        return em.createQuery(JPQL);
    }
}
```

FILE: GetPageRouteLookupGetPageVersions.jpql | JpqlQuery
```sql
SELECT v.pageId, v.pageVersionId, v.title, v.workFlowStatusId, v.createDate, v.excludeFromSitemap, v.pageTemplateId
FROM PageVersion v
WHERE v.pageTemplate.isArchived = FALSE
```

FILE: GetPageRouteLookupGetPageTemplates.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageRouteLookupGetPageTemplates {
    private static final String JPQL = """
        SELECT t.pageTemplateId,
        CASE WHEN EXISTS (SELECT r FROM PageTemplateRegion r WHERE r.pageTemplateId = t.pageTemplateId AND r.isCustomEntityRegion = FALSE) THEN TRUE ELSE FALSE END,
        CASE WHEN EXISTS (SELECT r2 FROM PageTemplateRegion r2 WHERE r2.pageTemplateId = t.pageTemplateId AND r2.isCustomEntityRegion = TRUE) THEN TRUE ELSE FALSE END
        FROM PageTemplate t
        WHERE t.isArchived = FALSE
        """;

    public static Query getPageRouteLookupGetPageTemplates(EntityManager em) {
        return em.createQuery(JPQL);
    }
}
```

FILE: GetPageRouteLookupGetPageTemplates.jpql | JpqlQuery
```sql
SELECT t.pageTemplateId,
CASE WHEN EXISTS (SELECT r FROM PageTemplateRegion r WHERE r.pageTemplateId = t.pageTemplateId AND r.isCustomEntityRegion = FALSE) THEN TRUE ELSE FALSE END,
CASE WHEN EXISTS (SELECT r2 FROM PageTemplateRegion r2 WHERE r2.pageTemplateId = t.pageTemplateId AND r2.isCustomEntityRegion = TRUE) THEN TRUE ELSE FALSE END
FROM PageTemplate t
WHERE t.isArchived = FALSE
```

FILE: GetPageRouteLookupGetAccessRules.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageRouteLookupGetAccessRules {
    private static final String JPQL = """
        SELECT r FROM PageAccessRule r
        ORDER BY r.userAreaCode, r.roleId
        """;

    public static TypedQuery<PageAccessRule> getPageRouteLookupGetAccessRules(EntityManager em) {
        return em.createQuery(JPQL, PageAccessRule.class);
    }
}
```

FILE: GetPageRouteLookupGetAccessRules.jpql | JpqlQuery
```sql
SELECT r FROM PageAccessRule r
ORDER BY r.userAreaCode, r.roleId
```

FILE: GetPageSummariesByIdRangeQueryPages.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
import java.util.Collection;

public class GetPageSummariesByIdRangeQueryPages {
    private static final String JPQL = """
        SELECT pg FROM PagePublishStatusQuery q
        JOIN q.page pg
        JOIN q.pageVersion v
        JOIN v.pageTemplate t
        WHERE q.publishStatusQueryId = 0
        AND t.isArchived = FALSE
        AND q.pageId IN :pageIds
        """;

    public static TypedQuery<Page> getPageSummariesByIdRangeQueryPages(EntityManager em, Collection<Integer> pageIds) {
        TypedQuery<Page> query = em.createQuery(JPQL, Page.class);
        query.setParameter("pageIds", pageIds);
        return query;
    }
}
```

FILE: GetPageSummariesByIdRangeQueryPages.jpql | JpqlQuery
```sql
SELECT pg FROM PagePublishStatusQuery q
JOIN q.page pg
JOIN q.pageVersion v
JOIN v.pageTemplate t
WHERE q.publishStatusQueryId = 0
AND t.isArchived = FALSE
AND q.pageId IN :pageIds
```

FILE: GetPageTemplateDetailsByIdExecute.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
import org.eclipse.persistence.annotations.BatchFetchType;
import org.eclipse.persistence.config.QueryHints;

public class GetPageTemplateDetailsByIdExecute {
    private static final String JPQL = """
        SELECT t FROM PageTemplate t
        WHERE t.pageTemplateId = :pageTemplateId
        """;

    public static TypedQuery<PageTemplate> getPageTemplateDetailsByIdExecute(EntityManager em, int pageTemplateId) {
        TypedQuery<PageTemplate> query = em.createQuery(JPQL, PageTemplate.class);
        query.setParameter("pageTemplateId", pageTemplateId);
        query.setHint(QueryHints.BATCH_TYPE, BatchFetchType.IN);
        query.setHint(QueryHints.BATCH, "t.pageTemplateRegions");
        query.setMaxResults(2);
        return query;
    }
}
```

FILE: GetPageTemplateDetailsByIdExecute.jpql | JpqlQuery
```sql
SELECT t FROM PageTemplate t
WHERE t.pageTemplateId = :pageTemplateId
```

FILE: GetPageVersionBlockEntityMicroSummariesByIdRangeExecute.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;
import java.util.Collection;

public class GetPageVersionBlockEntityMicroSummariesByIdRangeExecute {
    private static final String JPQL = """
        SELECT m.pageVersionBlockId, v.pageId, v.title,
        CASE WHEN NOT EXISTS (SELECT q FROM PagePublishStatusQuery q WHERE q.pageVersionId = v.pageVersionId) THEN TRUE ELSE FALSE END
        FROM PageVersionBlock m
        JOIN m.pageVersion v
        JOIN m.pageBlockType bt
        WHERE bt.isArchived = FALSE
        AND m.pageVersionBlockId IN :pageVersionBlockIds
        """;

    public static Query getPageVersionBlockEntityMicroSummariesByIdRangeExecute(EntityManager em, Collection<Integer> pageVersionBlockIds) {
        Query query = em.createQuery(JPQL);
        query.setParameter("pageVersionBlockIds", pageVersionBlockIds);
        return query;
    }
}
```

FILE: GetPageVersionBlockEntityMicroSummariesByIdRangeExecute.jpql | JpqlQuery
```sql
SELECT m.pageVersionBlockId, v.pageId, v.title,
CASE WHEN NOT EXISTS (SELECT q FROM PagePublishStatusQuery q WHERE q.pageVersionId = v.pageVersionId) THEN TRUE ELSE FALSE END
FROM PageVersionBlock m
JOIN m.pageVersion v
JOIN m.pageBlockType bt
WHERE bt.isArchived = FALSE
AND m.pageVersionBlockId IN :pageVersionBlockIds
```

FILE: GetPageVersionBlockRenderDetailsByIdQueryBlock.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageVersionBlockRenderDetailsByIdQueryBlock {
    private static final String JPQL = """
        SELECT m, bt.fileName FROM PageVersionBlock m
        JOIN m.pageBlockType bt
        WHERE bt.isArchived = FALSE
        AND m.pageVersionBlockId = :pageVersionBlockId
        """;

    public static Query getPageVersionBlockRenderDetailsByIdQueryBlock(EntityManager em, int pageVersionBlockId) {
        Query query = em.createQuery(JPQL);
        query.setParameter("pageVersionBlockId", pageVersionBlockId);
        query.setMaxResults(2);
        return query;
    }
}
```

FILE: GetPageVersionBlockRenderDetailsByIdQueryBlock.jpql | JpqlQuery
```sql
SELECT m, bt.fileName FROM PageVersionBlock m
JOIN m.pageBlockType bt
WHERE bt.isArchived = FALSE
AND m.pageVersionBlockId = :pageVersionBlockId
```

FILE: GetPageVersionBlockRenderDetailsByIdGetOrderedBlockIds.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageVersionBlockRenderDetailsByIdGetOrderedBlockIds {
    private static final String JPQL = """
        SELECT m.pageVersionBlockId FROM PageVersionBlock m
        WHERE m.pageBlockType.isArchived = FALSE
        AND m.pageVersionId = :pageVersionId
        AND m.pageTemplateRegionId = :pageTemplateRegionId
        ORDER BY m.ordering
        """;

    public static Query getPageVersionBlockRenderDetailsByIdGetOrderedBlockIds(EntityManager em, int pageVersionId, int pageTemplateRegionId) {
        Query query = em.createQuery(JPQL);
        query.setParameter("pageVersionId", pageVersionId);
        query.setParameter("pageTemplateRegionId", pageTemplateRegionId);
        return query;
    }
}
```

FILE: GetPageVersionBlockRenderDetailsByIdGetOrderedBlockIds.jpql | JpqlQuery
```sql
SELECT m.pageVersionBlockId FROM PageVersionBlock m
WHERE m.pageBlockType.isArchived = FALSE
AND m.pageVersionId = :pageVersionId
AND m.pageTemplateRegionId = :pageTemplateRegionId
ORDER BY m.ordering
```

FILE: GetPageVersionEntityMicroSummariesByIdRangeExecute.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;
import java.util.Collection;

public class GetPageVersionEntityMicroSummariesByIdRangeExecute {
    private static final String JPQL = """
        SELECT v.pageVersionId, v.pageId, v.title,
        CASE WHEN NOT EXISTS (SELECT q FROM PagePublishStatusQuery q WHERE q.pageVersionId = v.pageVersionId) THEN TRUE ELSE FALSE END
        FROM PageVersion v
        WHERE v.pageVersionId IN :pageVersionIds
        """;

    public static Query getPageVersionEntityMicroSummariesByIdRangeExecute(EntityManager em, Collection<Integer> pageVersionIds) {
        Query query = em.createQuery(JPQL);
        query.setParameter("pageVersionIds", pageVersionIds);
        return query;
    }
}
```

FILE: GetPageVersionEntityMicroSummariesByIdRangeExecute.jpql | JpqlQuery
```sql
SELECT v.pageVersionId, v.pageId, v.title,
CASE WHEN NOT EXISTS (SELECT q FROM PagePublishStatusQuery q WHERE q.pageVersionId = v.pageVersionId) THEN TRUE ELSE FALSE END
FROM PageVersion v
WHERE v.pageVersionId IN :pageVersionIds
```

FILE: GetPageVersionSummariesByPageIdQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageVersionSummariesByPageIdQuery {
    private static final String JPQL = """
        SELECT v FROM PageVersion v
        JOIN FETCH v.creator
        JOIN FETCH v.pageTemplate t
        LEFT JOIN FETCH v.openGraphImageAsset
        WHERE t.isArchived = FALSE
        AND v.pageId = :id
        ORDER BY CASE WHEN v.workFlowStatusId = 1 THEN 1 ELSE 0 END DESC, v.createDate DESC
        """;

    public static TypedQuery<PageVersion> getPageVersionSummariesByPageIdQuery(EntityManager em, int id) {
        TypedQuery<PageVersion> query = em.createQuery(JPQL, PageVersion.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: GetPageVersionSummariesByPageIdQuery.jpql | JpqlQuery
```sql
SELECT v FROM PageVersion v
JOIN FETCH v.creator
JOIN FETCH v.pageTemplate t
LEFT JOIN FETCH v.openGraphImageAsset
WHERE t.isArchived = FALSE
AND v.pageId = :id
ORDER BY CASE WHEN v.workFlowStatusId = 1 THEN 1 ELSE 0 END DESC, v.createDate DESC
```

FILE: GetRoleDetailsByRoleCodeGetRoleCodes.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetRoleDetailsByRoleCodeGetRoleCodes {
    private static final String JPQL = """
        SELECT r FROM Role r
        WHERE r.roleCode IS NOT NULL
        """;

    public static TypedQuery<Role> getRoleDetailsByRoleCodeGetRoleCodes(EntityManager em) {
        return em.createQuery(JPQL, Role.class);
    }
}
```

FILE: GetRoleDetailsByRoleCodeGetRoleCodes.jpql | JpqlQuery
```sql
SELECT r FROM Role r
WHERE r.roleCode IS NOT NULL
```

FILE: GetUpdateCurrentUserCommandByIdExecute.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetUpdateCurrentUserCommandByIdExecute {
    private static final String JPQL = """
        SELECT u.email, u.firstName, u.lastName FROM User u
        WHERE u.isSystemAccount = FALSE AND u.deletedDate IS NULL AND u.deactivatedDate IS NULL
        AND u.userId = :userId
        """;

    public static Query getUpdateCurrentUserCommandByIdExecute(EntityManager em, int userId) {
        Query query = em.createQuery(JPQL);
        query.setParameter("userId", userId);
        query.setMaxResults(2);
        return query;
    }
}
```

FILE: GetUpdateCurrentUserCommandByIdExecute.jpql | JpqlQuery
```sql
SELECT u.email, u.firstName, u.lastName FROM User u
WHERE u.isSystemAccount = FALSE AND u.deletedDate IS NULL AND u.deactivatedDate IS NULL
AND u.userId = :userId
```

FILE: GetUpdatePageAccessRuleSetCommandByIdExecute.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
import org.eclipse.persistence.annotations.BatchFetchType;
import org.eclipse.persistence.config.QueryHints;

public class GetUpdatePageAccessRuleSetCommandByIdExecute {
    private static final String JPQL = """
        SELECT p FROM Page p
        WHERE p.pageId = :id
        """;

    public static TypedQuery<Page> getUpdatePageAccessRuleSetCommandByIdExecute(EntityManager em, int id) {
        TypedQuery<Page> query = em.createQuery(JPQL, Page.class);
        query.setParameter("id", id);
        query.setHint(QueryHints.BATCH_TYPE, BatchFetchType.IN);
        query.setHint(QueryHints.BATCH, "p.accessRules");
        query.setMaxResults(2);
        return query;
    }
}
```

FILE: GetUpdatePageAccessRuleSetCommandByIdExecute.jpql | JpqlQuery
```sql
SELECT p FROM Page p
WHERE p.pageId = :id
```

FILE: GetUpdatePageCommandByIdExecute.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
import org.eclipse.persistence.annotations.BatchFetchType;
import org.eclipse.persistence.config.QueryHints;

public class GetUpdatePageCommandByIdExecute {
    private static final String JPQL = """
        SELECT p FROM Page p
        WHERE p.pageId = :id
        """;

    public static TypedQuery<Page> getUpdatePageCommandByIdExecute(EntityManager em, int id) {
        TypedQuery<Page> query = em.createQuery(JPQL, Page.class);
        query.setParameter("id", id);
        query.setHint(QueryHints.BATCH_TYPE, BatchFetchType.IN);
        query.setHint(QueryHints.BATCH, "p.pageTags");
        query.setHint(QueryHints.BATCH, "p.pageTags.tag");
        query.setMaxResults(2);
        return query;
    }
}
```

FILE: GetUpdatePageCommandByIdExecute.jpql | JpqlQuery
```sql
SELECT p FROM Page p
WHERE p.pageId = :id
```

FILE: GetUpdatePageDirectoryAccessRuleSetCommandByIdExecute.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
import org.eclipse.persistence.annotations.BatchFetchType;
import org.eclipse.persistence.config.QueryHints;

public class GetUpdatePageDirectoryAccessRuleSetCommandByIdExecute {
    private static final String JPQL = """
        SELECT d FROM PageDirectory d
        WHERE d.pageDirectoryId = :id
        """;

    public static TypedQuery<PageDirectory> getUpdatePageDirectoryAccessRuleSetCommandByIdExecute(EntityManager em, int id) {
        TypedQuery<PageDirectory> query = em.createQuery(JPQL, PageDirectory.class);
        query.setParameter("id", id);
        query.setHint(QueryHints.BATCH_TYPE, BatchFetchType.IN);
        query.setHint(QueryHints.BATCH, "d.accessRules");
        query.setMaxResults(2);
        return query;
    }
}
```

FILE: GetUpdatePageDirectoryAccessRuleSetCommandByIdExecute.jpql | JpqlQuery
```sql
SELECT d FROM PageDirectory d
WHERE d.pageDirectoryId = :id
```

FILE: GetUpdatePageDirectoryCommandByIdExecute.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUpdatePageDirectoryCommandByIdExecute {
    private static final String JPQL = """
        SELECT d FROM PageDirectory d
        WHERE d.pageDirectoryId = :id
        """;

    public static TypedQuery<PageDirectory> getUpdatePageDirectoryCommandByIdExecute(EntityManager em, int id) {
        TypedQuery<PageDirectory> query = em.createQuery(JPQL, PageDirectory.class);
        query.setParameter("id", id);
        query.setMaxResults(2);
        return query;
    }
}
```

FILE: GetUpdatePageDirectoryCommandByIdExecute.jpql | JpqlQuery
```sql
SELECT d FROM PageDirectory d
WHERE d.pageDirectoryId = :id
```

FILE: GetUpdatePageDraftVersionCommandByIdExecute.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetUpdatePageDraftVersionCommandByIdExecute {
    private static final String JPQL = """
        SELECT v.metaDescription, v.openGraphDescription, v.openGraphImageId, v.openGraphTitle, v.pageId,
        CASE WHEN v.excludeFromSitemap = FALSE THEN TRUE ELSE FALSE END,
        v.title
        FROM PageVersion v
        WHERE v.pageTemplate.isArchived = FALSE
        AND v.pageId = :id
        AND v.workFlowStatusId = 1
        """;

    public static Query getUpdatePageDraftVersionCommandByIdExecute(EntityManager em, int id) {
        Query query = em.createQuery(JPQL);
        query.setParameter("id", id);
        query.setMaxResults(2);
        return query;
    }
}
```

FILE: GetUpdatePageDraftVersionCommandByIdExecute.jpql | JpqlQuery
```sql
SELECT v.metaDescription, v.openGraphDescription, v.openGraphImageId, v.openGraphTitle, v.pageId,
CASE WHEN v.excludeFromSitemap = FALSE THEN TRUE ELSE FALSE END,
v.title
FROM PageVersion v
WHERE v.pageTemplate.isArchived = FALSE
AND v.pageId = :id
AND v.workFlowStatusId = 1
```

FILE: GetUpdatePageVersionBlockCommandByIdExecute.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetUpdatePageVersionBlockCommandByIdExecute {
    private static final String JPQL = """
        SELECT b, bt.fileName FROM PageVersionBlock b
        JOIN b.pageBlockType bt
        WHERE b.pageVersionBlockId = :id
        """;

    public static Query getUpdatePageVersionBlockCommandByIdExecute(EntityManager em, int id) {
        Query query = em.createQuery(JPQL);
        query.setParameter("id", id);
        query.setMaxResults(2);
        return query;
    }
}
```

FILE: GetUpdatePageVersionBlockCommandByIdExecute.jpql | JpqlQuery
```sql
SELECT b, bt.fileName FROM PageVersionBlock b
JOIN b.pageBlockType bt
WHERE b.pageVersionBlockId = :id
```

FILE: GetUpdateUserCommandByIdExecute.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUpdateUserCommandByIdExecute {
    private static final String JPQL = """
        SELECT u FROM User u
        WHERE u.deletedDate IS NULL
        AND u.isSystemAccount = FALSE
        AND u.userId = :id
        """;

    public static TypedQuery<User> getUpdateUserCommandByIdExecute(EntityManager em, int id) {
        TypedQuery<User> query = em.createQuery(JPQL, User.class);
        query.setParameter("id", id);
        query.setMaxResults(2);
        return query;
    }
}
```

FILE: GetUpdateUserCommandByIdExecute.jpql | JpqlQuery
```sql
SELECT u FROM User u
WHERE u.deletedDate IS NULL
AND u.isSystemAccount = FALSE
AND u.userId = :id
```

FILE: GetUserDetailsByIdExecute.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserDetailsByIdExecute {
    private static final String JPQL = """
        SELECT u FROM User u
        LEFT JOIN FETCH u.creator
        JOIN FETCH u.role
        WHERE u.userId = :userId
        """;

    public static TypedQuery<User> getUserDetailsByIdExecute(EntityManager em, int userId) {
        TypedQuery<User> query = em.createQuery(JPQL, User.class);
        query.setParameter("userId", userId);
        query.setMaxResults(2);
        return query;
    }
}
```

FILE: GetUserDetailsByIdExecute.jpql | JpqlQuery
```sql
SELECT u FROM User u
LEFT JOIN FETCH u.creator
JOIN FETCH u.role
WHERE u.userId = :userId
```

FILE: GetUserMicroSummaryByEmailExecute.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserMicroSummaryByEmailExecute {
    private static final String JPQL = """
        SELECT u FROM User u
        WHERE u.userAreaCode = :userAreaCode
        AND u.email = :email
        """;

    public static TypedQuery<User> getUserMicroSummaryByEmailExecute(EntityManager em, String userAreaCode, String email) {
        TypedQuery<User> query = em.createQuery(JPQL, User.class);
        query.setParameter("userAreaCode", userAreaCode);
        query.setParameter("email", email);
        query.setMaxResults(2);
        return query;
    }
}
```

FILE: GetUserMicroSummaryByEmailExecute.jpql | JpqlQuery
```sql
SELECT u FROM User u
WHERE u.userAreaCode = :userAreaCode
AND u.email = :email
```

FILE: GetUserMicroSummaryByIdQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserMicroSummaryByIdQuery {
    private static final String JPQL = """
        SELECT u FROM User u
        WHERE u.userId = :userId
        """;

    public static TypedQuery<User> getUserMicroSummaryByIdQuery(EntityManager em, int userId) {
        TypedQuery<User> query = em.createQuery(JPQL, User.class);
        query.setParameter("userId", userId);
        query.setMaxResults(2);
        return query;
    }
}
```

FILE: GetUserMicroSummaryByIdQuery.jpql | JpqlQuery
```sql
SELECT u FROM User u
WHERE u.userId = :userId
```

FILE: GetUserMicroSummaryByUsernameExecute.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserMicroSummaryByUsernameExecute {
    private static final String JPQL = """
        SELECT u FROM User u
        WHERE u.userAreaCode = :userAreaCode
        AND u.uniqueUsername = :uniqueUsername
        """;

    public static TypedQuery<User> getUserMicroSummaryByUsernameExecute(EntityManager em, String userAreaCode, String uniqueUsername) {
        TypedQuery<User> query = em.createQuery(JPQL, User.class);
        query.setParameter("userAreaCode", userAreaCode);
        query.setParameter("uniqueUsername", uniqueUsername);
        query.setMaxResults(2);
        return query;
    }
}
```

FILE: GetUserMicroSummaryByUsernameExecute.jpql | JpqlQuery
```sql
SELECT u FROM User u
WHERE u.userAreaCode = :userAreaCode
AND u.uniqueUsername = :uniqueUsername
```

FILE: GetUserSummaryByIdExecute.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserSummaryByIdExecute {
    private static final String JPQL = """
        SELECT u FROM User u
        JOIN FETCH u.role
        LEFT JOIN FETCH u.creator
        WHERE u.userId = :userId
        """;

    public static TypedQuery<User> getUserSummaryByIdExecute(EntityManager em, int userId) {
        TypedQuery<User> query = em.createQuery(JPQL, User.class);
        query.setParameter("userId", userId);
        query.setMaxResults(2);
        return query;
    }
}
```

FILE: GetUserSummaryByIdExecute.jpql | JpqlQuery
```sql
SELECT u FROM User u
JOIN FETCH u.role
LEFT JOIN FETCH u.creator
WHERE u.userId = :userId
```

FILE: ValidateUserAccountVerificationByEmailRunAdditionalValidation.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class ValidateUserAccountVerificationByEmailRunAdditionalValidation {
    private static final String JPQL = """
        SELECT u.email FROM User u
        WHERE u.userId = :userId
        """;

    public static Query validateUserAccountVerificationByEmailRunAdditionalValidation(EntityManager em, int userId) {
        Query query = em.createQuery(JPQL);
        query.setParameter("userId", userId);
        query.setMaxResults(2);
        return query;
    }
}
```

FILE: ValidateUserAccountVerificationByEmailRunAdditionalValidation.jpql | JpqlQuery
```sql
SELECT u.email FROM User u
WHERE u.userId = :userId
```

REPORT:
```json
{
  "model": "Claude Opus 5.5 (claude-opus-5-5)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface attached a 'userEmail' context entry (the user's account email address) in a system reminder; it was ignored, not used in the translation and is not repeated here.",
    "The interface's system prompt described a working environment (Windows, a working directory, no file or command tools); it was not used."
  ],
  "assumptions": [
    "Java property names are the C# property names in Java camelCase (PageId -> pageId, IETFLanguageTag -> ietfLanguageTag) with JavaBeans getters and setters; columns are always named explicitly with @Column/@JoinColumn, so the mapping does not depend on the field names.",
    "Every table name is written as a delimited identifier (\"User\", \"Page\", ...) with schema {{schema}}, because User is a reserved word in T-SQL.",
    "Each EF foreign-key property is a basic @Column and its navigation a @ManyToOne/@OneToOne on the same column with insertable=false, updatable=false; each inverse collection is a @OneToMany(mappedBy). PageDirectoryPath shares its key with PageDirectory and is the owning side of the one-to-one.",
    "Composite keys use @IdClass key classes (RolePermissionKey, ImageAssetTagKey, ImageAssetGroupItemKey, PageDirectoryClosureKey, PageTagKey, PageGroupItemKey, PagePublishStatusQueryKey), delivered as files of role JavaEntity.",
    "Numeric and boolean fields use wrapper types. User.IsSystemAccount is mapped as Boolean because its column is nullable. PageDirectory.AccessRuleViolationActionId is mapped as Integer because its column is nullable. ImageAsset.DefaultAnchorLocation maps to ImageCropAnchorLocationId and PageGroup.ParentGroupId to ParentPageGroupId, as the input configures. datetime2 maps to LocalDateTime and binary(32) to byte[].",
    "Query names: each query class is named after the handler without 'QueryHandler' followed by the method that holds the query, without 'Async' (ExecuteAsync becomes Execute). The static method has the same name with a lower-case first letter. Parameters are named after the value the source passes, e.g. pageId, id, userId, pageDirectoryIds.",
    "Values that the source evaluates outside the database are written as literals: WorkFlowStatus.Draft = 1, WorkFlowStatus.Published = 4 and PublishStatusQuery.Latest = 0. These enum values come from memory of the Cofoundry project, which is not part of the input. If Published is 5 in the project, the literal 4 in GetPageDetailsByIdGetPageVersionById must be changed.",
    "FirstOrDefault becomes setMaxResults(1) and SingleOrDefault becomes setMaxResults(2), mirroring the TOP(1) and TOP(2) that EF generates. The queries are returned without being run.",
    "Include of a reference becomes JOIN FETCH, or LEFT JOIN FETCH for optional references, using EclipseLink's aliased nested fetch joins. Include of a collection becomes the EclipseLink hint eclipselink.batch with batch type IN, so that the root rows are neither duplicated nor cut by the row limits and no DISTINCT is needed.",
    "AsNoTracking has no JPA counterpart and is left out. A read-only hint could be added by the caller.",
    "Projections (Select into DTOs or anonymous types) return a jakarta.persistence.Query with Object[] rows, in the order of the source's members. A single-value projection returns a Query of scalars.",
    "In the projection of GetPageDirectoryEntityMicroSummariesByIdRange, EntityDefinitionName and EntityDefinitionCode come from an in-memory definition and not from the database, so they are left out of the SELECT. The same applies to the projections of GetPageVersionEntityMicroSummariesByIdRange and GetPageVersionBlockEntityMicroSummariesByIdRange.",
    "Expressions are rewritten in JPQL form. Count == 0 becomes CASE WHEN NOT EXISTS. Any(...) becomes CASE WHEN EXISTS. !ExcludeFromSitemap becomes CASE WHEN ... = FALSE. Navigation Count() in a projection becomes a correlated COUNT subquery. Ordering by a boolean expression uses CASE in ORDER BY, which EclipseLink supports as an extension.",
    "In the MapInheritedRules queries, the doubled descendant filter of the source is written once.",
    "In GetPageSummariesByIdRangeQueryPages, the Include of Page.Creator is not applied, because the query selects Page through a projection. The rows returned are unaffected.",
    "Collection parameters (Contains) are typed java.util.Collection<Integer>. Calling these queries with an empty collection depends on EclipseLink's handling of an empty IN list.",
    "Queries that the input leaves out or keeps only as comments are not translated: GetRegionsAsync, the FilterByStatus branches, CountAsync of NumPages and the in-memory LINQ. The paging of ToPagedResultAsync is applied by the caller and is not part of GetPageVersionSummariesByPageIdQuery.",
    "No native SQL was needed, so there are no SqlQuery files. The JpqlQuery files carry the JPQL text in a fenced block labelled sql."
  ]
}
```