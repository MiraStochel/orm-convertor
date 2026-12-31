FILE: EmailDomain.java | JavaEntity

```java
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

/**
 * A domain used as part of an email address i.e. the part after the '@'.
 */
@Entity
@Table(name = "EmailDomain", schema = "{{schema}}")
public class EmailDomain {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "EmailDomainId")
    private Integer emailDomainId;

    @Column(name = "Name", nullable = false, length = 255)
    private String name = "";

    @Column(name = "NameHash")
    private byte[] nameHash = new byte[0];

    @Column(name = "CreateDate")
    private LocalDateTime createDate;

    @OneToMany(mappedBy = "emailDomain")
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

/**
 * Represents an image file that has been uploaded to the CMS.
 */
@Entity
@Table(name = "ImageAsset", schema = "{{schema}}")
public class ImageAsset {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "ImageAssetId")
    private Integer imageAssetId;

    @Column(name = "FileName", nullable = false, length = 130)
    private String fileName = "";

    @Column(name = "FileNameOnDisk", nullable = false, length = 50)
    private String fileNameOnDisk = "";

    @Column(name = "FileExtension", nullable = false, length = 30)
    private String fileExtension = "";

    @Column(name = "VerificationToken", nullable = false, length = 6)
    private String verificationToken = "";

    @Column(name = "WidthInPixels", nullable = false)
    private Integer widthInPixels;

    @Column(name = "HeightInPixels", nullable = false)
    private Integer heightInPixels;

    @Column(name = "ImageCropAnchorLocationId")
    private Integer defaultAnchorLocation;

    @Column(name = "Title", nullable = false, length = 130)
    private String title = "";

    @Column(name = "FileSizeInBytes", nullable = false)
    private Long fileSizeInBytes;

    @Column(name = "FileUpdateDate", nullable = false)
    private LocalDateTime fileUpdateDate;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime createDate;

    @Column(name = "CreatorId", nullable = false)
    private Integer creatorId;

    @ManyToOne
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User creator;

    @Column(name = "UpdateDate", nullable = false)
    private LocalDateTime updateDate;

    @Column(name = "UpdaterId", nullable = false)
    private Integer updaterId;

    @ManyToOne
    @JoinColumn(name = "UpdaterId", insertable = false, updatable = false)
    private User updater;

    @OneToMany(mappedBy = "imageAsset")
    private List<ImageAssetGroupItem> imageAssetGroupItems = new ArrayList<>();

    @OneToMany(mappedBy = "imageAsset")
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

@Deprecated
@Entity
@Table(name = "ImageAssetGroup", schema = "{{schema}}")
public class ImageAssetGroup {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "ImageAssetGroupId")
    private Integer imageAssetGroupId;

    @Column(name = "GroupName", nullable = false, length = 64)
    private String groupName = "";

    @Column(name = "ParentImageAssetGroupId")
    private Integer parentImageAssetGroupId;

    @ManyToOne
    @JoinColumn(name = "ParentImageAssetGroupId", insertable = false, updatable = false)
    private ImageAssetGroup parentImageAssetGroup;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime createDate;

    @Column(name = "CreatorId", nullable = false)
    private Integer creatorId;

    @ManyToOne
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User creator;

    @OneToMany(mappedBy = "imageAssetGroup")
    private List<ImageAssetGroupItem> imageAssetGroupItems = new ArrayList<>();

    @OneToMany(mappedBy = "parentImageAssetGroup")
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

@Deprecated
@Entity
@Table(name = "ImageAssetGroupItem", schema = "{{schema}}")
@IdClass(ImageAssetGroupItem.ImageAssetGroupItemId.class)
public class ImageAssetGroupItem {

    @Id
    @Column(name = "ImageAssetId", nullable = false)
    private Integer imageAssetId;

    @ManyToOne
    @JoinColumn(name = "ImageAssetId", insertable = false, updatable = false)
    private ImageAsset imageAsset;

    @Id
    @Column(name = "ImageAssetGroupId", nullable = false)
    private Integer imageAssetGroupId;

    @ManyToOne
    @JoinColumn(name = "ImageAssetGroupId", insertable = false, updatable = false)
    private ImageAssetGroup imageAssetGroup;

    @Column(name = "Ordering", nullable = false)
    private Integer ordering;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime createDate;

    @Column(name = "CreatorId", nullable = false)
    private Integer creatorId;

    @ManyToOne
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

    public static class ImageAssetGroupItemId implements java.io.Serializable {
        private Integer imageAssetId;
        private Integer imageAssetGroupId;
        public ImageAssetGroupItemId() { }
        public ImageAssetGroupItemId(Integer imageAssetId, Integer imageAssetGroupId) {
            this.imageAssetId = imageAssetId;
            this.imageAssetGroupId = imageAssetGroupId;
        }
        public Integer getImageAssetId() { return imageAssetId; }
        public void setImageAssetId(Integer imageAssetId) { this.imageAssetId = imageAssetId; }
        public Integer getImageAssetGroupId() { return imageAssetGroupId; }
        public void setImageAssetGroupId(Integer imageAssetGroupId) { this.imageAssetGroupId = imageAssetGroupId; }
        @Override public boolean equals(Object o) {
            if (this == o) return true;
            if (!(o instanceof ImageAssetGroupItemId)) return false;
            ImageAssetGroupItemId other = (ImageAssetGroupItemId) o;
            return java.util.Objects.equals(imageAssetId, other.imageAssetId)
                && java.util.Objects.equals(imageAssetGroupId, other.imageAssetGroupId);
        }
        @Override public int hashCode() { return java.util.Objects.hash(imageAssetId, imageAssetGroupId); }
    }
}
```

FILE: ImageAssetTag.java | JavaEntity

```java
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@Table(name = "ImageAssetTag", schema = "{{schema}}")
@IdClass(ImageAssetTag.ImageAssetTagId.class)
public class ImageAssetTag {

    @Id
    @Column(name = "ImageAssetId", nullable = false)
    private Integer imageAssetId;

    @ManyToOne
    @JoinColumn(name = "ImageAssetId", insertable = false, updatable = false)
    private ImageAsset imageAsset;

    @Id
    @Column(name = "TagId", nullable = false)
    private Integer tagId;

    @ManyToOne
    @JoinColumn(name = "TagId", insertable = false, updatable = false)
    private Tag tag;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime createDate;

    @Column(name = "CreatorId", nullable = false)
    private Integer creatorId;

    @ManyToOne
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

    public static class ImageAssetTagId implements java.io.Serializable {
        private Integer imageAssetId;
        private Integer tagId;
        public ImageAssetTagId() { }
        public ImageAssetTagId(Integer imageAssetId, Integer tagId) {
            this.imageAssetId = imageAssetId;
            this.tagId = tagId;
        }
        public Integer getImageAssetId() { return imageAssetId; }
        public void setImageAssetId(Integer imageAssetId) { this.imageAssetId = imageAssetId; }
        public Integer getTagId() { return tagId; }
        public void setTagId(Integer tagId) { this.tagId = tagId; }
        @Override public boolean equals(Object o) {
            if (this == o) return true;
            if (!(o instanceof ImageAssetTagId)) return false;
            ImageAssetTagId other = (ImageAssetTagId) o;
            return java.util.Objects.equals(imageAssetId, other.imageAssetId)
                && java.util.Objects.equals(tagId, other.tagId);
        }
        @Override public int hashCode() { return java.util.Objects.hash(imageAssetId, tagId); }
    }
}
```

FILE: Locale.java | JavaEntity

```java
package Shop;

import jakarta.persistence.*;
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "Locale", schema = "{{schema}}")
public class Locale {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "LocaleId")
    private Integer localeId;

    @Column(name = "ParentLocaleId")
    private Integer parentLocaleId;

    @ManyToOne
    @JoinColumn(name = "ParentLocaleId", insertable = false, updatable = false)
    private Locale parentLocale;

    @Column(name = "IETFLanguageTag", nullable = false, length = 16)
    private String ietfLanguageTag = "";

    @Column(name = "LocaleName", nullable = false, length = 64)
    private String localeName = "";

    @Column(name = "IsActive", nullable = false)
    private Boolean isActive;

    @OneToMany(mappedBy = "parentLocale")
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

/**
 * Pages represent the dynamically navigable pages of your website.
 */
@Entity
@Table(name = "Page", schema = "{{schema}}")
public class Page {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageId")
    private Integer pageId;

    @Column(name = "PageDirectoryId", nullable = false)
    private Integer pageDirectoryId;

    @ManyToOne(optional = false)
    @JoinColumn(name = "PageDirectoryId", insertable = false, updatable = false)
    private PageDirectory pageDirectory;

    @Column(name = "LocaleId")
    private Integer localeId;

    @ManyToOne
    @JoinColumn(name = "LocaleId", insertable = false, updatable = false)
    private Locale locale;

    @Column(name = "UrlPath", nullable = false, length = 200)
    private String urlPath = "";

    @Column(name = "PageTypeId", nullable = false)
    private Integer pageTypeId;

    @Column(name = "CustomEntityDefinitionCode", length = 6)
    private String customEntityDefinitionCode;

    @Column(name = "PublishStatusCode", nullable = false, length = 1)
    private String publishStatusCode = "";

    @Column(name = "PublishDate")
    private LocalDateTime publishDate;

    @Column(name = "LastPublishDate")
    private LocalDateTime lastPublishDate;

    @Column(name = "AccessRuleViolationActionId", nullable = false)
    private Integer accessRuleViolationActionId;

    @Column(name = "UserAreaCodeForSignInRedirect", length = 3)
    private String userAreaCodeForSignInRedirect;

    @ManyToOne
    @JoinColumn(name = "UserAreaCodeForSignInRedirect", insertable = false, updatable = false)
    private UserArea userAreaForSignInRedirect;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime createDate;

    @Column(name = "CreatorId", nullable = false)
    private Integer creatorId;

    @ManyToOne
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User creator;

    @OneToMany(mappedBy = "page")
    private List<PageGroupItem> pageGroupItems = new ArrayList<>();

    @OneToMany(mappedBy = "page")
    private List<PageTag> pageTags = new ArrayList<>();

    @OneToMany(mappedBy = "page")
    private List<PageVersion> pageVersions = new ArrayList<>();

    @OneToMany(mappedBy = "page")
    private List<PagePublishStatusQuery> pagePublishStatusQueries = new ArrayList<>();

    @OneToMany(mappedBy = "page")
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
@Table(name = "PageAccessRule", schema = "{{schema}}")
public class PageAccessRule {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageAccessRuleId")
    private Integer pageAccessRuleId;

    @Column(name = "PageId", nullable = false)
    private Integer pageId;

    @ManyToOne(optional = false)
    @JoinColumn(name = "PageId", insertable = false, updatable = false)
    private Page page;

    @Column(name = "UserAreaCode", nullable = false, length = 3)
    private String userAreaCode = "";

    @ManyToOne(optional = false)
    @JoinColumn(name = "UserAreaCode", insertable = false, updatable = false)
    private UserArea userArea;

    @Column(name = "RoleId")
    private Integer roleId;

    @ManyToOne
    @JoinColumn(name = "RoleId", insertable = false, updatable = false)
    private Role role;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime createDate;

    @Column(name = "CreatorId", nullable = false)
    private Integer creatorId;

    @ManyToOne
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
@Table(name = "PageBlockType", schema = "{{schema}}")
public class PageBlockType {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageBlockTypeId")
    private Integer pageBlockTypeId;

    @Column(name = "Name", nullable = false, length = 50)
    private String name = "";

    @Column(name = "Description")
    private String description;

    @Column(name = "FileName", nullable = false, length = 50)
    private String fileName = "";

    @Column(name = "IsArchived", nullable = false)
    private Boolean isArchived;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime createDate;

    @Column(name = "UpdateDate", nullable = false)
    private LocalDateTime updateDate;

    @OneToMany(mappedBy = "pageBlockType")
    private List<PageBlockTypeTemplate> pageBlockTemplates = new ArrayList<>();

    @OneToMany(mappedBy = "pageBlockType")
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
@Table(name = "PageBlockTypeTemplate", schema = "{{schema}}")
public class PageBlockTypeTemplate {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageBlockTypeTemplateId")
    private Integer pageBlockTypeTemplateId;

    @Column(name = "PageBlockTypeId", nullable = false)
    private Integer pageBlockTypeId;

    @ManyToOne(optional = false)
    @JoinColumn(name = "PageBlockTypeId", insertable = false, updatable = false)
    private PageBlockType pageBlockType;

    @Column(name = "Name", nullable = false, length = 50)
    private String name = "";

    @Column(name = "Description")
    private String description;

    @Column(name = "FileName", nullable = false, length = 50)
    private String fileName = "";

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
@Table(name = "PageDirectory", schema = "{{schema}}")
public class PageDirectory {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageDirectoryId")
    private Integer pageDirectoryId;

    @Column(name = "ParentPageDirectoryId")
    private Integer parentPageDirectoryId;

    @ManyToOne
    @JoinColumn(name = "ParentPageDirectoryId", insertable = false, updatable = false)
    private PageDirectory parentPageDirectory;

    @Column(name = "Name", length = 200)
    private String name;

    @Column(name = "UrlPath", nullable = false, length = 200)
    private String urlPath = "";

    @Column(name = "AccessRuleViolationActionId", nullable = false)
    private Integer accessRuleViolationActionId;

    @Column(name = "UserAreaCodeForSignInRedirect", length = 3)
    private String userAreaCodeForSignInRedirect;

    @ManyToOne
    @JoinColumn(name = "UserAreaCodeForSignInRedirect", insertable = false, updatable = false)
    private UserArea userAreaForSignInRedirect;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime createDate;

    @Column(name = "CreatorId", nullable = false)
    private Integer creatorId;

    @ManyToOne
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User creator;

    @OneToMany(mappedBy = "pageDirectory")
    private List<Page> pages = new ArrayList<>();

    @OneToMany(mappedBy = "parentPageDirectory")
    private List<PageDirectory> childPageDirectories = new ArrayList<>();

    @OneToMany(mappedBy = "pageDirectory")
    private List<PageDirectoryLocale> pageDirectoryLocales = new ArrayList<>();

    @OneToMany(mappedBy = "pageDirectory")
    private List<PageDirectoryAccessRule> accessRules = new ArrayList<>();

    @OneToMany(mappedBy = "descendantPageDirectory")
    private List<PageDirectoryClosure> ancestorPageDirectories = new ArrayList<>();

    @OneToMany(mappedBy = "ancestorPageDirectory")
    private List<PageDirectoryClosure> descendantPageDirectories = new ArrayList<>();

    @OneToOne(mappedBy = "pageDirectory")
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
@Table(name = "PageDirectoryAccessRule", schema = "{{schema}}")
public class PageDirectoryAccessRule {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageDirectoryAccessRuleId")
    private Integer pageDirectoryAccessRuleId;

    @Column(name = "PageDirectoryId", nullable = false)
    private Integer pageDirectoryId;

    @ManyToOne(optional = false)
    @JoinColumn(name = "PageDirectoryId", insertable = false, updatable = false)
    private PageDirectory pageDirectory;

    @Column(name = "UserAreaCode", nullable = false, length = 3)
    private String userAreaCode = "";

    @ManyToOne(optional = false)
    @JoinColumn(name = "UserAreaCode", insertable = false, updatable = false)
    private UserArea userArea;

    @Column(name = "RoleId")
    private Integer roleId;

    @ManyToOne
    @JoinColumn(name = "RoleId", insertable = false, updatable = false)
    private Role role;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime createDate;

    @Column(name = "CreatorId", nullable = false)
    private Integer creatorId;

    @ManyToOne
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
@Table(name = "PageDirectoryClosure", schema = "{{schema}}")
@IdClass(PageDirectoryClosure.PageDirectoryClosureId.class)
public class PageDirectoryClosure {

    @Id
    @Column(name = "AncestorPageDirectoryId", nullable = false)
    private Integer ancestorPageDirectoryId;

    @ManyToOne(optional = false)
    @JoinColumn(name = "AncestorPageDirectoryId", insertable = false, updatable = false)
    private PageDirectory ancestorPageDirectory;

    @Id
    @Column(name = "DescendantPageDirectoryId", nullable = false)
    private Integer descendantPageDirectoryId;

    @ManyToOne(optional = false)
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

    public static class PageDirectoryClosureId implements java.io.Serializable {
        private Integer ancestorPageDirectoryId;
        private Integer descendantPageDirectoryId;
        public PageDirectoryClosureId() { }
        public PageDirectoryClosureId(Integer ancestorPageDirectoryId, Integer descendantPageDirectoryId) {
            this.ancestorPageDirectoryId = ancestorPageDirectoryId;
            this.descendantPageDirectoryId = descendantPageDirectoryId;
        }
        public Integer getAncestorPageDirectoryId() { return ancestorPageDirectoryId; }
        public void setAncestorPageDirectoryId(Integer ancestorPageDirectoryId) { this.ancestorPageDirectoryId = ancestorPageDirectoryId; }
        public Integer getDescendantPageDirectoryId() { return descendantPageDirectoryId; }
        public void setDescendantPageDirectoryId(Integer descendantPageDirectoryId) { this.descendantPageDirectoryId = descendantPageDirectoryId; }
        @Override public boolean equals(Object o) {
            if (this == o) return true;
            if (!(o instanceof PageDirectoryClosureId)) return false;
            PageDirectoryClosureId other = (PageDirectoryClosureId) o;
            return java.util.Objects.equals(ancestorPageDirectoryId, other.ancestorPageDirectoryId)
                && java.util.Objects.equals(descendantPageDirectoryId, other.descendantPageDirectoryId);
        }
        @Override public int hashCode() { return java.util.Objects.hash(ancestorPageDirectoryId, descendantPageDirectoryId); }
    }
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
    private Integer pageDirectoryLocaleId;

    @Column(name = "PageDirectoryId", nullable = false)
    private Integer pageDirectoryId;

    @ManyToOne(optional = false)
    @JoinColumn(name = "PageDirectoryId", insertable = false, updatable = false)
    private PageDirectory pageDirectory;

    @Column(name = "LocaleId", nullable = false)
    private Integer localeId;

    @ManyToOne(optional = false)
    @JoinColumn(name = "LocaleId", insertable = false, updatable = false)
    private Locale locale;

    @Column(name = "UrlPath", nullable = false, length = 64)
    private String urlPath = "";

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime createDate;

    @Column(name = "CreatorId", nullable = false)
    private Integer creatorId;

    @ManyToOne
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
@Table(name = "PageDirectoryPath", schema = "{{schema}}")
public class PageDirectoryPath {

    @Id
    @Column(name = "PageDirectoryId", nullable = false)
    private Integer pageDirectoryId;

    @OneToOne(optional = false)
    @JoinColumn(name = "PageDirectoryId", insertable = false, updatable = false)
    private PageDirectory pageDirectory;

    @Column(name = "Depth", nullable = false)
    private Integer depth;

    @Column(name = "FullUrlPath", nullable = false)
    private String fullUrlPath = "";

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

@Deprecated
@Entity
@Table(name = "PageGroup", schema = "{{schema}}")
public class PageGroup {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageGroupId")
    private Integer pageGroupId;

    @Column(name = "GroupName", nullable = false, length = 64)
    private String groupName = "";

    @Column(name = "ParentPageGroupId")
    private Integer parentGroupId;

    @ManyToOne
    @JoinColumn(name = "ParentPageGroupId", insertable = false, updatable = false)
    private PageGroup parentPageGroup;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime createDate;

    @Column(name = "CreatorId", nullable = false)
    private Integer creatorId;

    @ManyToOne
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User creator;

    @OneToMany(mappedBy = "pageGroup")
    private List<PageGroupItem> pageGroupItems = new ArrayList<>();

    @OneToMany(mappedBy = "parentPageGroup")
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

@Deprecated
@Entity
@Table(name = "PageGroupItem", schema = "{{schema}}")
@IdClass(PageGroupItem.PageGroupItemId.class)
public class PageGroupItem {

    @Id
    @Column(name = "PageId", nullable = false)
    private Integer pageId;

    @ManyToOne
    @JoinColumn(name = "PageId", insertable = false, updatable = false)
    private Page page;

    @Id
    @Column(name = "PageGroupId", nullable = false)
    private Integer pageGroupId;

    @ManyToOne
    @JoinColumn(name = "PageGroupId", insertable = false, updatable = false)
    private PageGroup pageGroup;

    @Column(name = "Ordering", nullable = false)
    private Integer ordering;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime createDate;

    @Column(name = "CreatorId", nullable = false)
    private Integer creatorId;

    @ManyToOne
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

    public static class PageGroupItemId implements java.io.Serializable {
        private Integer pageId;
        private Integer pageGroupId;
        public PageGroupItemId() { }
        public PageGroupItemId(Integer pageId, Integer pageGroupId) {
            this.pageId = pageId;
            this.pageGroupId = pageGroupId;
        }
        public Integer getPageId() { return pageId; }
        public void setPageId(Integer pageId) { this.pageId = pageId; }
        public Integer getPageGroupId() { return pageGroupId; }
        public void setPageGroupId(Integer pageGroupId) { this.pageGroupId = pageGroupId; }
        @Override public boolean equals(Object o) {
            if (this == o) return true;
            if (!(o instanceof PageGroupItemId)) return false;
            PageGroupItemId other = (PageGroupItemId) o;
            return java.util.Objects.equals(pageId, other.pageId)
                && java.util.Objects.equals(pageGroupId, other.pageGroupId);
        }
        @Override public int hashCode() { return java.util.Objects.hash(pageId, pageGroupId); }
    }
}
```

FILE: PagePublishStatusQuery.java | JavaEntity

```java
package Shop;

import jakarta.persistence.*;

@Entity
@Table(name = "PagePublishStatusQuery", schema = "{{schema}}")
@IdClass(PagePublishStatusQuery.PagePublishStatusQueryId.class)
public class PagePublishStatusQuery {

    @Id
    @Column(name = "PageId", nullable = false)
    private Integer pageId;

    @Id
    @Column(name = "PublishStatusQueryId", nullable = false)
    private Short publishStatusQueryId;

    @Column(name = "PageVersionId", nullable = false)
    private Integer pageVersionId;

    @ManyToOne(optional = false)
    @JoinColumn(name = "PageId", insertable = false, updatable = false)
    private Page page;

    @ManyToOne(optional = false)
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

    public static class PagePublishStatusQueryId implements java.io.Serializable {
        private Integer pageId;
        private Short publishStatusQueryId;
        public PagePublishStatusQueryId() { }
        public PagePublishStatusQueryId(Integer pageId, Short publishStatusQueryId) {
            this.pageId = pageId;
            this.publishStatusQueryId = publishStatusQueryId;
        }
        public Integer getPageId() { return pageId; }
        public void setPageId(Integer pageId) { this.pageId = pageId; }
        public Short getPublishStatusQueryId() { return publishStatusQueryId; }
        public void setPublishStatusQueryId(Short publishStatusQueryId) { this.publishStatusQueryId = publishStatusQueryId; }
        @Override public boolean equals(Object o) {
            if (this == o) return true;
            if (!(o instanceof PagePublishStatusQueryId)) return false;
            PagePublishStatusQueryId other = (PagePublishStatusQueryId) o;
            return java.util.Objects.equals(pageId, other.pageId)
                && java.util.Objects.equals(publishStatusQueryId, other.publishStatusQueryId);
        }
        @Override public int hashCode() { return java.util.Objects.hash(pageId, publishStatusQueryId); }
    }
}
```

FILE: PageTag.java | JavaEntity

```java
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@Table(name = "PageTag", schema = "{{schema}}")
@IdClass(PageTag.PageTagId.class)
public class PageTag {

    @Id
    @Column(name = "PageId", nullable = false)
    private Integer pageId;

    @ManyToOne(optional = false)
    @JoinColumn(name = "PageId", insertable = false, updatable = false)
    private Page page;

    @Id
    @Column(name = "TagId", nullable = false)
    private Integer tagId;

    @ManyToOne(optional = false)
    @JoinColumn(name = "TagId", insertable = false, updatable = false)
    private Tag tag;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime createDate;

    @Column(name = "CreatorId", nullable = false)
    private Integer creatorId;

    @ManyToOne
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

    public static class PageTagId implements java.io.Serializable {
        private Integer pageId;
        private Integer tagId;
        public PageTagId() { }
        public PageTagId(Integer pageId, Integer tagId) {
            this.pageId = pageId;
            this.tagId = tagId;
        }
        public Integer getPageId() { return pageId; }
        public void setPageId(Integer pageId) { this.pageId = pageId; }
        public Integer getTagId() { return tagId; }
        public void setTagId(Integer tagId) { this.tagId = tagId; }
        @Override public boolean equals(Object o) {
            if (this == o) return true;
            if (!(o instanceof PageTagId)) return false;
            PageTagId other = (PageTagId) o;
            return java.util.Objects.equals(pageId, other.pageId)
                && java.util.Objects.equals(tagId, other.tagId);
        }
        @Override public int hashCode() { return java.util.Objects.hash(pageId, tagId); }
    }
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
@Table(name = "PageTemplate", schema = "{{schema}}")
public class PageTemplate {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageTemplateId")
    private Integer pageTemplateId;

    @Column(name = "PageTypeId", nullable = false)
    private Integer pageTypeId;

    @Column(name = "FileName", nullable = false, length = 100)
    private String fileName = "";

    @Column(name = "FullPath", nullable = false, length = 400)
    private String fullPath = "";

    @Column(name = "Name", nullable = false, length = 100)
    private String name = "";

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

    @OneToMany(mappedBy = "pageTemplate")
    private List<PageTemplateRegion> pageTemplateRegions = new ArrayList<>();

    @OneToMany(mappedBy = "pageTemplate")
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
@Table(name = "PageTemplateRegion", schema = "{{schema}}")
public class PageTemplateRegion {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageTemplateRegionId")
    private Integer pageTemplateRegionId;

    @Column(name = "PageTemplateId", nullable = false)
    private Integer pageTemplateId;

    @ManyToOne(optional = false)
    @JoinColumn(name = "PageTemplateId", insertable = false, updatable = false)
    private PageTemplate pageTemplate;

    @Column(name = "Name", nullable = false, length = 50)
    private String name = "";

    @Column(name = "IsCustomEntityRegion", nullable = false)
    private Boolean isCustomEntityRegion;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime createDate;

    @Column(name = "UpdateDate", nullable = false)
    private LocalDateTime updateDate;

    @OneToMany(mappedBy = "pageTemplateRegion")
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
@Table(name = "PageVersion", schema = "{{schema}}")
public class PageVersion {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageVersionId")
    private Integer pageVersionId;

    @Column(name = "PageId", nullable = false)
    private Integer pageId;

    @ManyToOne(optional = false)
    @JoinColumn(name = "PageId", insertable = false, updatable = false)
    private Page page;

    @Column(name = "PageTemplateId", nullable = false)
    private Integer pageTemplateId;

    @ManyToOne(optional = false)
    @JoinColumn(name = "PageTemplateId", insertable = false, updatable = false)
    private PageTemplate pageTemplate;

    @Column(name = "DisplayVersion", nullable = false)
    private Integer displayVersion;

    @Column(name = "Title", nullable = false, length = 300)
    private String title = "";

    @Column(name = "MetaDescription", nullable = false, length = 300)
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

    @ManyToOne
    @JoinColumn(name = "OpenGraphImageId", insertable = false, updatable = false)
    private ImageAsset openGraphImageAsset;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime createDate;

    @Column(name = "CreatorId", nullable = false)
    private Integer creatorId;

    @ManyToOne
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User creator;

    @OneToMany(mappedBy = "pageVersion")
    private List<PagePublishStatusQuery> pagePublishStatusQueries = new ArrayList<>();

    @OneToMany(mappedBy = "pageVersion")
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
@Table(name = "PageVersionBlock", schema = "{{schema}}")
public class PageVersionBlock {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageVersionBlockId")
    private Integer pageVersionBlockId;

    @Column(name = "PageVersionId", nullable = false)
    private Integer pageVersionId;

    @ManyToOne(optional = false)
    @JoinColumn(name = "PageVersionId", insertable = false, updatable = false)
    private PageVersion pageVersion;

    @Column(name = "PageTemplateRegionId", nullable = false)
    private Integer pageTemplateRegionId;

    @ManyToOne(optional = false)
    @JoinColumn(name = "PageTemplateRegionId", insertable = false, updatable = false)
    private PageTemplateRegion pageTemplateRegion;

    @Column(name = "PageBlockTypeId", nullable = false)
    private Integer pageBlockTypeId;

    @ManyToOne(optional = false)
    @JoinColumn(name = "PageBlockTypeId", insertable = false, updatable = false)
    private PageBlockType pageBlockType;

    @Column(name = "SerializedData", nullable = false)
    private String serializedData = "";

    @Column(name = "Ordering", nullable = false)
    private Integer ordering;

    @Column(name = "PageBlockTypeTemplateId")
    private Integer pageBlockTypeTemplateId;

    @ManyToOne
    @JoinColumn(name = "PageBlockTypeTemplateId", insertable = false, updatable = false)
    private PageBlockTypeTemplate pageBlockTypeTemplate;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime createDate;

    @Column(name = "CreatorId", nullable = false)
    private Integer creatorId;

    @ManyToOne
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
@Table(name = "Permission", schema = "{{schema}}")
public class Permission {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PermissionId")
    private Integer permissionId;

    @Column(name = "EntityDefinitionCode", length = 6)
    private String entityDefinitionCode;

    @Column(name = "PermissionCode", nullable = false, length = 6)
    private String permissionCode = "";

    @OneToMany(mappedBy = "permission")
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
@Table(name = "Role", schema = "{{schema}}")
public class Role {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "RoleId")
    private Integer roleId;

    @Column(name = "Title", nullable = false, length = 50)
    private String title = "";

    @Column(name = "RoleCode", length = 3)
    private String roleCode;

    @Column(name = "UserAreaCode", nullable = false, length = 3)
    private String userAreaCode = "";

    @ManyToOne(optional = false)
    @JoinColumn(name = "UserAreaCode", insertable = false, updatable = false)
    private UserArea userArea;

    @OneToMany(mappedBy = "role")
    private List<RolePermission> rolePermissions = new ArrayList<>();

    @OneToMany(mappedBy = "role")
    private List<PageAccessRule> pageAccessRules = new ArrayList<>();

    @OneToMany(mappedBy = "role")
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
@Table(name = "RolePermission", schema = "{{schema}}")
@IdClass(RolePermission.RolePermissionId.class)
public class RolePermission {

    @Id
    @Column(name = "RoleId", nullable = false)
    private Integer roleId;

    @ManyToOne(optional = false)
    @JoinColumn(name = "RoleId", insertable = false, updatable = false)
    private Role role;

    @Id
    @Column(name = "PermissionId", nullable = false)
    private Integer permissionId;

    @ManyToOne(optional = false)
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

    public static class RolePermissionId implements java.io.Serializable {
        private Integer roleId;
        private Integer permissionId;
        public RolePermissionId() { }
        public RolePermissionId(Integer roleId, Integer permissionId) {
            this.roleId = roleId;
            this.permissionId = permissionId;
        }
        public Integer getRoleId() { return roleId; }
        public void setRoleId(Integer roleId) { this.roleId = roleId; }
        public Integer getPermissionId() { return permissionId; }
        public void setPermissionId(Integer permissionId) { this.permissionId = permissionId; }
        @Override public boolean equals(Object o) {
            if (this == o) return true;
            if (!(o instanceof RolePermissionId)) return false;
            RolePermissionId other = (RolePermissionId) o;
            return java.util.Objects.equals(roleId, other.roleId)
                && java.util.Objects.equals(permissionId, other.permissionId);
        }
        @Override public int hashCode() { return java.util.Objects.hash(roleId, permissionId); }
    }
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
    private Integer tagId;

    @Column(name = "TagText", nullable = false, length = 32)
    private String tagText = "";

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
    private String username = "";

    @Column(name = "UniqueUsername", nullable = false, length = 150)
    private String uniqueUsername = "";

    @Column(name = "EmailDomainId")
    private Integer emailDomainId;

    @ManyToOne
    @JoinColumn(name = "EmailDomainId", insertable = false, updatable = false)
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
    private Boolean requirePasswordChange;

    @Column(name = "RoleId", nullable = false)
    private Integer roleId;

    @ManyToOne(optional = false)
    @JoinColumn(name = "RoleId", insertable = false, updatable = false)
    private Role role;

    @Column(name = "UserAreaCode", nullable = false, length = 3)
    private String userAreaCode = "";

    @ManyToOne(optional = false)
    @JoinColumn(name = "UserAreaCode", insertable = false, updatable = false)
    private UserArea userArea;

    @Column(name = "IsSystemAccount", nullable = false)
    private Boolean isSystemAccount;

    @Column(name = "AccountVerifiedDate")
    private LocalDateTime accountVerifiedDate;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime createDate;

    @Column(name = "CreatorId")
    private Integer creatorId;

    @ManyToOne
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
@Table(name = "UserArea", schema = "{{schema}}")
public class UserArea {

    @Id
    @Column(name = "UserAreaCode", nullable = false, length = 3)
    private String userAreaCode = "";

    @Column(name = "Name", nullable = false, length = 20)
    private String name = "";

    @OneToMany(mappedBy = "userArea")
    private List<User> users = new ArrayList<>();

    @OneToMany(mappedBy = "userArea")
    private List<PageAccessRule> pageAccessRules = new ArrayList<>();

    @OneToMany(mappedBy = "userArea")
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

FILE: AuthenticateUserCredentialsQueryHandler.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AuthenticateUserCredentialsQueryHandler {

    public static TypedQuery<User> getUser(EntityManager em, String userAreaCode, String uniqueUsername) {
        TypedQuery<User> query = em.createQuery(
            "SELECT u FROM User u"
            + " WHERE u.userAreaCode = :userAreaCode"
            + " AND u.isSystemAccount = FALSE"
            + " AND u.deletedDate IS NULL"
            + " AND u.deactivatedDate IS NULL"
            + " AND u.uniqueUsername = :uniqueUsername", User.class);
        query.setParameter("userAreaCode", userAreaCode);
        query.setParameter("uniqueUsername", uniqueUsername);
        return query;
    }
}
```

FILE: getUser.jpql | JpqlQuery

```
SELECT u FROM User u WHERE u.userAreaCode = :userAreaCode AND u.isSystemAccount = FALSE AND u.deletedDate IS NULL AND u.deactivatedDate IS NULL AND u.uniqueUsername = :uniqueUsername
```

FILE: GetAllActiveLocalesQueryHandler.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllActiveLocalesQueryHandler {

    public static TypedQuery<Locale> getAllLocales(EntityManager em) {
        return em.createQuery(
            "SELECT l FROM Locale l WHERE l.isActive = TRUE ORDER BY l.localeName", Locale.class);
    }
}
```

FILE: getAllLocales.jpql | JpqlQuery

```
SELECT l FROM Locale l WHERE l.isActive = TRUE ORDER BY l.localeName
```

FILE: GetAllPageBlockTypeSummariesQueryHandler.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllPageBlockTypeSummariesQueryHandler {

    public static TypedQuery<PageBlockType> query(EntityManager em) {
        return em.createQuery(
            "SELECT DISTINCT p FROM PageBlockType p LEFT JOIN FETCH p.pageBlockTemplates ORDER BY p.name",
            PageBlockType.class);
    }
}
```

FILE: query.jpql | JpqlQuery

```
SELECT DISTINCT p FROM PageBlockType p LEFT JOIN FETCH p.pageBlockTemplates ORDER BY p.name
```

FILE: GetAllPageDirectoryRoutesQueryHandler.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllPageDirectoryRoutesQueryHandler {

    public static TypedQuery<PageDirectory> getAllPageDirectories(EntityManager em) {
        return em.createQuery(
            "SELECT DISTINCT d FROM PageDirectory d"
            + " LEFT JOIN FETCH d.accessRules"
            + " LEFT JOIN FETCH d.pageDirectoryLocales", PageDirectory.class);
    }
}
```

FILE: getAllPageDirectories.jpql | JpqlQuery

```
SELECT DISTINCT d FROM PageDirectory d LEFT JOIN FETCH d.accessRules LEFT JOIN FETCH d.pageDirectoryLocales
```

FILE: GetAllPageGroupMicroSummariesQueryHandler.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetAllPageGroupMicroSummariesQueryHandler {

    public static Query getAllPageGroupMicroSummaries(EntityManager em) {
        return em.createQuery(
            "SELECT g.groupName, g.pageGroupId, g.parentGroupId FROM PageGroup g ORDER BY g.groupName");
    }
}
```

FILE: getAllPageGroupMicroSummaries.jpql | JpqlQuery

```
SELECT g.groupName, g.pageGroupId, g.parentGroupId FROM PageGroup g ORDER BY g.groupName
```

FILE: GetAllPageGroupSummariesQueryHandler.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetAllPageGroupSummariesQueryHandler {

    public static Query getAllPageGroupSummaries(EntityManager em) {
        return em.createQuery(
            "SELECT g, g.creator, (SELECT COUNT(i) FROM PageGroupItem i WHERE i.pageGroup = g)"
            + " FROM PageGroup g ORDER BY g.groupName");
    }
}
```

FILE: getAllPageGroupSummaries.jpql | JpqlQuery

```
SELECT g, g.creator, (SELECT COUNT(i) FROM PageGroupItem i WHERE i.pageGroup = g) FROM PageGroup g ORDER BY g.groupName
```

FILE: GetAllPageTemplateMicroSummariesQueryHandler.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllPageTemplateMicroSummariesQueryHandler {

    public static TypedQuery<PageTemplate> getAllPageTemplates(EntityManager em) {
        return em.createQuery(
            "SELECT p FROM PageTemplate p WHERE p.isArchived = FALSE ORDER BY p.fileName", PageTemplate.class);
    }
}
```

FILE: getAllPageTemplates.jpql | JpqlQuery

```
SELECT p FROM PageTemplate p WHERE p.isArchived = FALSE ORDER BY p.fileName
```

FILE: GetPageAccessRuleSetDetailsByPageIdQueryHandler.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageAccessRuleSetDetailsByPageIdQueryHandler {

    public static TypedQuery<Page> getPage(EntityManager em, Integer pageId) {
        TypedQuery<Page> query = em.createQuery(
            "SELECT DISTINCT p FROM Page p LEFT JOIN FETCH p.accessRules WHERE p.pageId = :pageId", Page.class);
        query.setParameter("pageId", pageId);
        return query;
    }

    public static TypedQuery<PageDirectoryClosure> getInheritedPageDirectoryClosures(EntityManager em, Integer pageDirectoryId) {
        TypedQuery<PageDirectoryClosure> query = em.createQuery(
            "SELECT c FROM PageDirectoryClosure c"
            + " WHERE c.descendantPageDirectoryId = :pageDirectoryId"
            + " AND EXISTS (SELECT r FROM PageDirectoryAccessRule r WHERE r.pageDirectoryId = c.ancestorPageDirectoryId)"
            + " ORDER BY c.distance DESC", PageDirectoryClosure.class);
        query.setParameter("pageDirectoryId", pageDirectoryId);
        return query;
    }
}
```

FILE: getPage.jpql | JpqlQuery

```
SELECT DISTINCT p FROM Page p LEFT JOIN FETCH p.accessRules WHERE p.pageId = :pageId
```

FILE: getInheritedPageDirectoryClosures.jpql | JpqlQuery

```
SELECT c FROM PageDirectoryClosure c WHERE c.descendantPageDirectoryId = :pageDirectoryId AND EXISTS (SELECT r FROM PageDirectoryAccessRule r WHERE r.pageDirectoryId = c.ancestorPageDirectoryId) ORDER BY c.distance DESC
```

FILE: GetPageDetailsByIdQueryHandler.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageDetailsByIdQueryHandler {

    public static TypedQuery<PageVersion> getPageVersionById(EntityManager em, Integer id) {
        return em.createQuery(
            "SELECT DISTINCT v FROM PageVersion v"
            + " LEFT JOIN FETCH v.creator"
            + " LEFT JOIN FETCH v.pageTemplate"
            + " LEFT JOIN FETCH v.page p"
            + " LEFT JOIN FETCH p.creator"
            + " LEFT JOIN FETCH p.pageTags t"
            + " LEFT JOIN FETCH t.tag"
            + " LEFT JOIN FETCH v.openGraphImageAsset og"
            + " LEFT JOIN FETCH og.creator"
            + " WHERE v.pageTemplate.isArchived = FALSE"
            + " AND v.pageId = :id"
            + " ORDER BY (CASE WHEN v.workFlowStatusId = 1 THEN 1 ELSE 0 END) DESC,"
            + " (CASE WHEN v.workFlowStatusId = 3 THEN 1 ELSE 0 END) DESC,"
            + " v.createDate DESC", PageVersion.class).setParameter("id", id);
    }
}
```

FILE: getPageVersionById.jpql | JpqlQuery

```
SELECT DISTINCT v FROM PageVersion v LEFT JOIN FETCH v.creator LEFT JOIN FETCH v.pageTemplate LEFT JOIN FETCH v.page p LEFT JOIN FETCH p.creator LEFT JOIN FETCH p.pageTags t LEFT JOIN FETCH t.tag LEFT JOIN FETCH v.openGraphImageAsset og LEFT JOIN FETCH og.creator WHERE v.pageTemplate.isArchived = FALSE AND v.pageId = :id ORDER BY (CASE WHEN v.workFlowStatusId = 1 THEN 1 ELSE 0 END) DESC, (CASE WHEN v.workFlowStatusId = 3 THEN 1 ELSE 0 END) DESC, v.createDate DESC
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler {

    public static TypedQuery<PageDirectory> getPageDirectory(EntityManager em, Integer pageDirectoryId) {
        TypedQuery<PageDirectory> query = em.createQuery(
            "SELECT DISTINCT d FROM PageDirectory d LEFT JOIN FETCH d.accessRules"
            + " WHERE d.pageDirectoryId = :pageDirectoryId", PageDirectory.class);
        query.setParameter("pageDirectoryId", pageDirectoryId);
        return query;
    }
}
```

FILE: getPageDirectory.jpql | JpqlQuery

```
SELECT DISTINCT d FROM PageDirectory d LEFT JOIN FETCH d.accessRules WHERE d.pageDirectoryId = :pageDirectoryId
```

FILE: GetPageDirectoryEntityMicroSummariesByIdRangeQueryHandler.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;
import java.util.List;

public class GetPageDirectoryEntityMicroSummariesByIdRangeQueryHandler {

    public static Query getPageDirectories(EntityManager em, List<Integer> pageDirectoryIds) {
        return em.createQuery(
            "SELECT d.pageDirectoryId,"
            + " CASE WHEN d.name IS NULL THEN d.urlPath ELSE d.name END"
            + " FROM PageDirectory d WHERE d.pageDirectoryId IN :pageDirectoryIds")
            .setParameter("pageDirectoryIds", pageDirectoryIds);
    }
}
```

FILE: getPageDirectories.jpql | JpqlQuery

```
SELECT d.pageDirectoryId, CASE WHEN d.name IS NULL THEN d.urlPath ELSE d.name END FROM PageDirectory d WHERE d.pageDirectoryId IN :pageDirectoryIds
```

FILE: GetPageDirectoryTreeQueryHandler.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageDirectoryTreeQueryHandler {

    public static Query getPageDirectoryTreeNodes(EntityManager em) {
        return em.createQuery(
            "SELECT d, d.creator, (SELECT COUNT(pg) FROM Page pg WHERE pg.pageDirectory = d)"
            + " FROM PageDirectory d LEFT JOIN FETCH d.creator");
    }
}
```

FILE: getPageDirectoryTreeNodes.jpql | JpqlQuery

```
SELECT d, d.creator, (SELECT COUNT(pg) FROM Page pg WHERE pg.pageDirectory = d) FROM PageDirectory d LEFT JOIN FETCH d.creator
```

FILE: GetPageRegionDetailsByPageVersionIdQueryHandler.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageRegionDetailsByPageVersionIdQueryHandler {

    public static TypedQuery<PageVersionBlock> getPageVersionBlocks(EntityManager em, Integer pageVersionId) {
        TypedQuery<PageVersionBlock> query = em.createQuery(
            "SELECT b FROM PageVersionBlock b"
            + " WHERE b.pageBlockType.isArchived = FALSE"
            + " AND b.pageVersionId = :pageVersionId", PageVersionBlock.class);
        query.setParameter("pageVersionId", pageVersionId);
        return query;
    }
}
```

FILE: getPageVersionBlocks.jpql | JpqlQuery

```
SELECT b FROM PageVersionBlock b WHERE b.pageBlockType.isArchived = FALSE AND b.pageVersionId = :pageVersionId
```

FILE: GetPageRenderDetailsByIdQueryHandler.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageRenderDetailsByIdQueryHandler {

    public static TypedQuery<PageVersion> getPageVersion(EntityManager em, Integer pageId, Integer pageVersionId) {
        TypedQuery<PageVersion> query = em.createQuery(
            "SELECT DISTINCT v FROM PageVersion v"
            + " LEFT JOIN FETCH v.page"
            + " LEFT JOIN FETCH v.openGraphImageAsset"
            + " LEFT JOIN FETCH v.pageTemplate t"
            + " LEFT JOIN FETCH t.pageTemplateRegions"
            + " WHERE v.pageTemplate.isArchived = FALSE"
            + " AND v.pageId = :pageId"
            + " AND v.pageVersionId = :pageVersionId", PageVersion.class);
        query.setParameter("pageId", pageId);
        query.setParameter("pageVersionId", pageVersionId);
        return query;
    }

    public static TypedQuery<PageVersionBlock> getPageVersionBlocks(EntityManager em, Integer pageVersionId) {
        TypedQuery<PageVersionBlock> query = em.createQuery(
            "SELECT b FROM PageVersionBlock b"
            + " WHERE b.pageBlockType.isArchived = FALSE"
            + " AND b.pageVersionId = :pageVersionId", PageVersionBlock.class);
        query.setParameter("pageVersionId", pageVersionId);
        return query;
    }
}
```

FILE: getPageVersion.jpql | JpqlQuery

```
SELECT DISTINCT v FROM PageVersion v LEFT JOIN FETCH v.page LEFT JOIN FETCH v.openGraphImageAsset LEFT JOIN FETCH v.pageTemplate t LEFT JOIN FETCH t.pageTemplateRegions WHERE v.pageTemplate.isArchived = FALSE AND v.pageId = :pageId AND v.pageVersionId = :pageVersionId
```

FILE: getPageVersionBlocks.jpql | JpqlQuery

```
SELECT b FROM PageVersionBlock b WHERE b.pageBlockType.isArchived = FALSE AND b.pageVersionId = :pageVersionId
```

FILE: GetPageRenderDetailsByIdRangeQueryHandler.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
import java.util.Collection;

public class GetPageRenderDetailsByIdRangeQueryHandler {

    public static TypedQuery<PageVersionBlock> getPageVersionBlocks(EntityManager em, Collection<Integer> pageVersionIds) {
        return em.createQuery(
            "SELECT b FROM PageVersionBlock b"
            + " WHERE b.pageBlockType.isArchived = FALSE"
            + " AND b.pageVersionId IN :pageVersionIds", PageVersionBlock.class)
            .setParameter("pageVersionIds", pageVersionIds);
    }
}
```

FILE: getPageVersionBlocks.jpql | JpqlQuery

```
SELECT b FROM PageVersionBlock b WHERE b.pageBlockType.isArchived = FALSE AND b.pageVersionId IN :pageVersionIds
```

FILE: GetPageRenderSummaryByIdQueryHandler.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageRenderSummaryByIdQueryHandler {

    public static TypedQuery<PageVersion> getPageVersion(EntityManager em, Integer pageId, Integer pageVersionId) {
        TypedQuery<PageVersion> query = em.createQuery(
            "SELECT v FROM PageVersion v"
            + " LEFT JOIN FETCH v.openGraphImageAsset"
            + " WHERE v.pageTemplate.isArchived = FALSE"
            + " AND v.pageId = :pageId"
            + " AND v.pageVersionId = :pageVersionId", PageVersion.class);
        query.setParameter("pageId", pageId);
        query.setParameter("pageVersionId", pageVersionId);
        return query;
    }
}
```

FILE: getPageVersion1.jpql | JpqlQuery

```
SELECT v FROM PageVersion v LEFT JOIN FETCH v.openGraphImageAsset WHERE v.pageTemplate.isArchived = FALSE AND v.pageId = :pageId AND v.pageVersionId = :pageVersionId
```

FILE: GetPageRouteLookupQueryHandler.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;
import jakarta.persistence.TypedQuery;

public class GetPageRouteLookupQueryHandler {

    public static TypedQuery<Page> getPages(EntityManager em) {
        return em.createQuery(
            "SELECT DISTINCT p FROM Page p LEFT JOIN FETCH p.accessRules", Page.class);
    }

    public static Query getPageVersions(EntityManager em) {
        return em.createQuery(
            "SELECT v.pageId, v.pageVersionId, v.title, v.workFlowStatusId, v.createDate,"
            + " v.excludeFromSitemap, v.pageTemplateId"
            + " FROM PageVersion v WHERE v.pageTemplate.isArchived = FALSE");
    }

    public static Query getPageTemplates(EntityManager em) {
        return em.createQuery(
            "SELECT t.pageTemplateId,"
            + " CASE WHEN EXISTS (SELECT r FROM PageTemplateRegion r WHERE r.pageTemplate = t AND r.isCustomEntityRegion = FALSE) THEN TRUE ELSE FALSE END,"
            + " CASE WHEN EXISTS (SELECT r FROM PageTemplateRegion r WHERE r.pageTemplate = t AND r.isCustomEntityRegion = TRUE) THEN TRUE ELSE FALSE END"
            + " FROM PageTemplate t WHERE t.isArchived = FALSE");
    }

    public static TypedQuery<PageAccessRule> getAccessRules(EntityManager em) {
        return em.createQuery(
            "SELECT r FROM PageAccessRule r ORDER BY r.userAreaCode, r.roleId", PageAccessRule.class);
    }
}
```

FILE: getPages.jpql | JpqlQuery

```
SELECT DISTINCT p FROM Page p LEFT JOIN FETCH p.accessRules
```

FILE: getPageVersions.jpql | JpqlQuery

```
SELECT v.pageId, v.pageVersionId, v.title, v.workFlowStatusId, v.createDate, v.excludeFromSitemap, v.pageTemplateId FROM PageVersion v WHERE v.pageTemplate.isArchived = FALSE
```

FILE: getPageTemplates.jpql | JpqlQuery

```
SELECT t.pageTemplateId, CASE WHEN EXISTS (SELECT r FROM PageTemplateRegion r WHERE r.pageTemplate = t AND r.isCustomEntityRegion = FALSE) THEN TRUE ELSE FALSE END, CASE WHEN EXISTS (SELECT r FROM PageTemplateRegion r WHERE r.pageTemplate = t AND r.isCustomEntityRegion = TRUE) THEN TRUE ELSE FALSE END FROM PageTemplate t WHERE t.isArchived = FALSE
```

FILE: getAccessRules.jpql | JpqlQuery

```
SELECT r FROM PageAccessRule r ORDER BY r.userAreaCode, r.roleId
```

FILE: GetPageSummariesByIdRangeQueryHandler.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
import java.util.Collection;

public class GetPageSummariesByIdRangeQueryHandler {

    public static TypedQuery<Page> getPageSummaries(EntityManager em, Short publishStatusQueryId, Collection<Integer> pageIds) {
        return em.createQuery(
            "SELECT DISTINCT q.page FROM PagePublishStatusQuery q"
            + " LEFT JOIN FETCH q.page p"
            + " LEFT JOIN FETCH p.creator"
            + " WHERE q.publishStatusQueryId = :publishStatusQueryId"
            + " AND q.pageVersion.pageTemplate.isArchived = FALSE"
            + " AND q.pageId IN :pageIds", Page.class)
            .setParameter("publishStatusQueryId", publishStatusQueryId)
            .setParameter("pageIds", pageIds);
    }
}
```

FILE: getPageSummaries.jpql | JpqlQuery

```
SELECT DISTINCT q.page FROM PagePublishStatusQuery q LEFT JOIN FETCH q.page p LEFT JOIN FETCH p.creator WHERE q.publishStatusQueryId = :publishStatusQueryId AND q.pageVersion.pageTemplate.isArchived = FALSE AND q.pageId IN :pageIds
```

FILE: GetPageTemplateDetailsByIdQueryHandler.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageTemplateDetailsByIdQueryHandler {

    public static TypedQuery<PageTemplate> getPageTemplate(EntityManager em, Integer pageTemplateId) {
        TypedQuery<PageTemplate> query = em.createQuery(
            "SELECT DISTINCT t FROM PageTemplate t LEFT JOIN FETCH t.pageTemplateRegions"
            + " WHERE t.pageTemplateId = :pageTemplateId", PageTemplate.class);
        query.setParameter("pageTemplateId", pageTemplateId);
        return query;
    }
}
```

FILE: getPageTemplate.jpql | JpqlQuery

```
SELECT DISTINCT t FROM PageTemplate t LEFT JOIN FETCH t.pageTemplateRegions WHERE t.pageTemplateId = :pageTemplateId
```

FILE: GetPageVersionBlockEntityMicroSummariesByIdRangeQueryHandler.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;
import java.util.List;

public class GetPageVersionBlockEntityMicroSummariesByIdRangeQueryHandler {

    public static Query getPageVersionBlocks(EntityManager em, List<Integer> pageVersionBlockIds) {
        return em.createQuery(
            "SELECT m.pageVersionBlockId, m.pageVersion.pageId, m.pageVersion.title,"
            + " CASE WHEN (SELECT COUNT(p) FROM PagePublishStatusQuery p WHERE p.pageVersion = m.pageVersion) = 0"
            + " THEN TRUE ELSE FALSE END"
            + " FROM PageVersionBlock m"
            + " WHERE m.pageBlockType.isArchived = FALSE"
            + " AND m.pageVersionBlockId IN :pageVersionBlockIds")
            .setParameter("pageVersionBlockIds", pageVersionBlockIds);
    }
}
```

FILE: getPageVersionBlocks1.jpql | JpqlQuery

```
SELECT m.pageVersionBlockId, m.pageVersion.pageId, m.pageVersion.title, CASE WHEN (SELECT COUNT(p) FROM PagePublishStatusQuery p WHERE p.pageVersion = m.pageVersion) = 0 THEN TRUE ELSE FALSE END FROM PageVersionBlock m WHERE m.pageBlockType.isArchived = FALSE AND m.pageVersionBlockId IN :pageVersionBlockIds
```

FILE: GetPageVersionBlockRenderDetailsByIdQueryHandler.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;
import jakarta.persistence.TypedQuery;

public class GetPageVersionBlockRenderDetailsByIdQueryHandler {

    public static Query queryBlock(EntityManager em, Integer pageVersionBlockId) {
        return em.createQuery(
            "SELECT b, b.pageBlockType.fileName FROM PageVersionBlock b"
            + " WHERE b.pageBlockType.isArchived = FALSE"
            + " AND b.pageVersionBlockId = :pageVersionBlockId")
            .setParameter("pageVersionBlockId", pageVersionBlockId);
    }

    public static TypedQuery<Integer> getOrderedBlockIds(EntityManager em, Integer pageVersionId, Integer pageTemplateRegionId) {
        return em.createQuery(
            "SELECT b.pageVersionBlockId FROM PageVersionBlock b"
            + " WHERE b.pageBlockType.isArchived = FALSE"
            + " AND b.pageVersionId = :pageVersionId"
            + " AND b.pageTemplateRegionId = :pageTemplateRegionId"
            + " ORDER BY b.ordering", Integer.class)
            .setParameter("pageVersionId", pageVersionId)
            .setParameter("pageTemplateRegionId", pageTemplateRegionId);
    }
}
```

FILE: queryBlock.jpql | JpqlQuery

```
SELECT b, b.pageBlockType.fileName FROM PageVersionBlock b WHERE b.pageBlockType.isArchived = FALSE AND b.pageVersionBlockId = :pageVersionBlockId
```

FILE: getOrderedBlockIds.jpql | JpqlQuery

```
SELECT b.pageVersionBlockId FROM PageVersionBlock b WHERE b.pageBlockType.isArchived = FALSE AND b.pageVersionId = :pageVersionId AND b.pageTemplateRegionId = :pageTemplateRegionId ORDER BY b.ordering
```

FILE: GetPageVersionEntityMicroSummariesByIdRangeQueryHandler.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;
import java.util.List;

public class GetPageVersionEntityMicroSummariesByIdRangeQueryHandler {

    public static Query getPageVersions(EntityManager em, List<Integer> pageVersionIds) {
        return em.createQuery(
            "SELECT v.pageVersionId, v.pageId, v.title,"
            + " CASE WHEN (SELECT COUNT(p) FROM PagePublishStatusQuery p WHERE p.pageVersion = v) = 0"
            + " THEN TRUE ELSE FALSE END"
            + " FROM PageVersion v WHERE v.pageVersionId IN :pageVersionIds")
            .setParameter("pageVersionIds", pageVersionIds);
    }
}
```

FILE: getPageVersions.jpql | JpqlQuery

```
SELECT v.pageVersionId, v.pageId, v.title, CASE WHEN (SELECT COUNT(p) FROM PagePublishStatusQuery p WHERE p.pageVersion = v) = 0 THEN TRUE ELSE FALSE END FROM PageVersion v WHERE v.pageVersionId IN :pageVersionIds
```

FILE: GetPageVersionSummariesByPageIdQueryHandler.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageVersionSummariesByPageIdQueryHandler {

    public static TypedQuery<PageVersion> query(EntityManager em, Integer id) {
        return em.createQuery(
            "SELECT DISTINCT v FROM PageVersion v"
            + " LEFT JOIN FETCH v.creator"
            + " LEFT JOIN FETCH v.pageTemplate"
            + " LEFT JOIN FETCH v.openGraphImageAsset"
            + " WHERE v.pageTemplate.isArchived = FALSE"
            + " AND v.pageId = :id"
            + " ORDER BY (CASE WHEN v.workFlowStatusId = 1 THEN 1 ELSE 0 END) DESC, v.createDate DESC",
            PageVersion.class).setParameter("id", id);
    }
}
```

FILE: query1.jpql | JpqlQuery

```
SELECT DISTINCT v FROM PageVersion v LEFT JOIN FETCH v.creator LEFT JOIN FETCH v.pageTemplate LEFT JOIN FETCH v.openGraphImageAsset WHERE v.pageTemplate.isArchived = FALSE AND v.pageId = :id ORDER BY (CASE WHEN v.workFlowStatusId = 1 THEN 1 ELSE 0 END) DESC, v.createDate DESC
```

FILE: GetRoleDetailsByRoleCodeQueryHandler.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetRoleDetailsByRoleCodeQueryHandler {

    public static Query getRoleCodes(EntityManager em) {
        return em.createQuery(
            "SELECT r.roleCode, r.roleId FROM Role r WHERE r.roleCode IS NOT NULL");
    }
}
```

FILE: getRoleCodes.jpql | JpqlQuery

```
SELECT r.roleCode, r.roleId FROM Role r WHERE r.roleCode IS NOT NULL
```

FILE: GetUpdateCurrentUserCommandByIdQueryHandler.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetUpdateCurrentUserCommandByIdQueryHandler {

    public static Query getUser(EntityManager em, Integer userId) {
        return em.createQuery(
            "SELECT u.email, u.firstName, u.lastName FROM User u"
            + " WHERE u.isSystemAccount = FALSE"
            + " AND u.deletedDate IS NULL"
            + " AND u.deactivatedDate IS NULL"
            + " AND u.userId = :userId")
            .setParameter("userId", userId);
    }
}
```

FILE: getUser1.jpql | JpqlQuery

```
SELECT u.email, u.firstName, u.lastName FROM User u WHERE u.isSystemAccount = FALSE AND u.deletedDate IS NULL AND u.deactivatedDate IS NULL AND u.userId = :userId
```

FILE: GetUpdatePageAccessRuleSetCommandByIdQueryHandler.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUpdatePageAccessRuleSetCommandByIdQueryHandler {

    public static TypedQuery<Page> getPage(EntityManager em, Integer id) {
        TypedQuery<Page> query = em.createQuery(
            "SELECT DISTINCT p FROM Page p LEFT JOIN FETCH p.accessRules WHERE p.pageId = :id", Page.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: getPage1.jpql | JpqlQuery

```
SELECT DISTINCT p FROM Page p LEFT JOIN FETCH p.accessRules WHERE p.pageId = :id
```

FILE: GetUpdatePageCommandByIdQueryHandler.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUpdatePageCommandByIdQueryHandler {

    public static TypedQuery<Page> getPage(EntityManager em, Integer id) {
        TypedQuery<Page> query = em.createQuery(
            "SELECT DISTINCT p FROM Page p"
            + " LEFT JOIN FETCH p.pageTags t"
            + " LEFT JOIN FETCH t.tag"
            + " WHERE p.pageId = :id", Page.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: getPage2.jpql | JpqlQuery

```
SELECT DISTINCT p FROM Page p LEFT JOIN FETCH p.pageTags t LEFT JOIN FETCH t.tag WHERE p.pageId = :id
```

FILE: GetUpdatePageDirectoryAccessRuleSetCommandByIdQueryHandler.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUpdatePageDirectoryAccessRuleSetCommandByIdQueryHandler {

    public static TypedQuery<PageDirectory> getPageDirectory(EntityManager em, Integer id) {
        TypedQuery<PageDirectory> query = em.createQuery(
            "SELECT DISTINCT d FROM PageDirectory d LEFT JOIN FETCH d.accessRules"
            + " WHERE d.pageDirectoryId = :id", PageDirectory.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: getPageDirectory1.jpql | JpqlQuery

```
SELECT DISTINCT d FROM PageDirectory d LEFT JOIN FETCH d.accessRules WHERE d.pageDirectoryId = :id
```

FILE: GetUpdatePageDirectoryCommandByIdQueryHandler.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUpdatePageDirectoryCommandByIdQueryHandler {

    public static TypedQuery<PageDirectory> getPageDirectory(EntityManager em, Integer id) {
        TypedQuery<PageDirectory> query = em.createQuery(
            "SELECT d FROM PageDirectory d WHERE d.pageDirectoryId = :id", PageDirectory.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: getPageDirectory2.jpql | JpqlQuery

```
SELECT d FROM PageDirectory d WHERE d.pageDirectoryId = :id
```

FILE: GetUpdatePageDraftVersionCommandByIdQueryHandler.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetUpdatePageDraftVersionCommandByIdQueryHandler {

    public static Query getPageVersionDraft(EntityManager em, Integer id) {
        return em.createQuery(
            "SELECT v.metaDescription, v.openGraphDescription, v.openGraphImageId, v.openGraphTitle,"
            + " v.pageId, CASE WHEN v.excludeFromSitemap = TRUE THEN FALSE ELSE TRUE END, v.title"
            + " FROM PageVersion v"
            + " WHERE v.pageTemplate.isArchived = FALSE"
            + " AND v.pageId = :id"
            + " AND v.workFlowStatusId = 1")
            .setParameter("id", id);
    }
}
```

FILE: getPageVersionDraft.jpql | JpqlQuery

```
SELECT v.metaDescription, v.openGraphDescription, v.openGraphImageId, v.openGraphTitle, v.pageId, CASE WHEN v.excludeFromSitemap = TRUE THEN FALSE ELSE TRUE END, v.title FROM PageVersion v WHERE v.pageTemplate.isArchived = FALSE AND v.pageId = :id AND v.workFlowStatusId = 1
```

FILE: GetUpdatePageVersionBlockCommandByIdQueryHandler.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetUpdatePageVersionBlockCommandByIdQueryHandler {

    public static Query getPageVersionBlock(EntityManager em, Integer id) {
        return em.createQuery(
            "SELECT b, b.pageBlockType.fileName FROM PageVersionBlock b WHERE b.pageVersionBlockId = :id")
            .setParameter("id", id);
    }
}
```

FILE: getPageVersionBlock.jpql | JpqlQuery

```
SELECT b, b.pageBlockType.fileName FROM PageVersionBlock b WHERE b.pageVersionBlockId = :id
```

FILE: GetUpdateUserCommandByIdQueryHandler.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUpdateUserCommandByIdQueryHandler {

    public static TypedQuery<User> getUser(EntityManager em, Integer id) {
        TypedQuery<User> query = em.createQuery(
            "SELECT u FROM User u"
            + " WHERE u.deletedDate IS NULL"
            + " AND u.isSystemAccount = FALSE"
            + " AND u.userId = :id", User.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: getUser2.jpql | JpqlQuery

```
SELECT u FROM User u WHERE u.deletedDate IS NULL AND u.isSystemAccount = FALSE AND u.userId = :id
```

FILE: GetUserDetailsByIdQueryHandler.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserDetailsByIdQueryHandler {

    public static TypedQuery<User> getUser(EntityManager em, Integer userId) {
        TypedQuery<User> query = em.createQuery(
            "SELECT u FROM User u LEFT JOIN FETCH u.creator LEFT JOIN FETCH u.role"
            + " WHERE u.userId = :userId", User.class);
        query.setParameter("userId", userId);
        return query;
    }
}
```

FILE: getUser3.jpql | JpqlQuery

```
SELECT u FROM User u LEFT JOIN FETCH u.creator LEFT JOIN FETCH u.role WHERE u.userId = :userId
```

FILE: GetUserMicroSummaryByEmailQueryHandler.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserMicroSummaryByEmailQueryHandler {

    public static TypedQuery<User> getUserMicroSummaryByEmail(EntityManager em, String userAreaCode, String email) {
        TypedQuery<User> query = em.createQuery(
            "SELECT u FROM User u WHERE u.userAreaCode = :userAreaCode AND u.email = :email", User.class);
        query.setParameter("userAreaCode", userAreaCode);
        query.setParameter("email", email);
        return query;
    }
}
```

FILE: getUserMicroSummaryByEmail.jpql | JpqlQuery

```
SELECT u FROM User u WHERE u.userAreaCode = :userAreaCode AND u.email = :email
```

FILE: GetUserMicroSummaryByIdQueryHandler.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserMicroSummaryByIdQueryHandler {

    public static TypedQuery<User> query(EntityManager em, Integer userId) {
        return em.createQuery("SELECT u FROM User u WHERE u.userId = :userId", User.class)
            .setParameter("userId", userId);
    }
}
```

FILE: query2.jpql | JpqlQuery

```
SELECT u FROM User u WHERE u.userId = :userId
```

FILE: GetUserMicroSummaryByUsernameQueryHandler.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserMicroSummaryByUsernameQueryHandler {

    public static TypedQuery<User> getUserMicroSummaryByUsername(EntityManager em, String userAreaCode, String uniqueUsername) {
        TypedQuery<User> query = em.createQuery(
            "SELECT u FROM User u WHERE u.userAreaCode = :userAreaCode AND u.uniqueUsername = :uniqueUsername",
            User.class);
        query.setParameter("userAreaCode", userAreaCode);
        query.setParameter("uniqueUsername", uniqueUsername);
        return query;
    }
}
```

FILE: getUserMicroSummaryByUsername.jpql | JpqlQuery

```
SELECT u FROM User u WHERE u.userAreaCode = :userAreaCode AND u.uniqueUsername = :uniqueUsername
```

FILE: GetUserSummaryByIdQueryHandler.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserSummaryByIdQueryHandler {

    public static TypedQuery<User> getUser(EntityManager em, Integer userId) {
        TypedQuery<User> query = em.createQuery(
            "SELECT u FROM User u LEFT JOIN FETCH u.role LEFT JOIN FETCH u.creator"
            + " WHERE u.userId = :userId", User.class);
        query.setParameter("userId", userId);
        return query;
    }
}
```

FILE: getUser4.jpql | JpqlQuery

```
SELECT u FROM User u LEFT JOIN FETCH u.role LEFT JOIN FETCH u.creator WHERE u.userId = :userId
```

FILE: ValidateUserAccountVerificationByEmailQueryHandler.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class ValidateUserAccountVerificationByEmailQueryHandler {

    public static Query getUserEmail(EntityManager em, Integer userId) {
        return em.createQuery(
            "SELECT u.email FROM User u WHERE u.userId = :userId")
            .setParameter("userId", userId);
    }
}
```

FILE: getUserEmail.jpql | JpqlQuery

```
SELECT u.email FROM User u WHERE u.userId = :userId
```

REPORT:

```json
{
  "model": "Claude (claude-opus-4)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "DbConstants.CofoundrySchema was unknown, so every @Table carries schema = \"{{schema}}\" as the rules require; the CofoundryDbContext default schema is expressed the same way per table.",
    "The table of the User entity is written as @Table(name = \"\\\"User\\\"\") because USER is a T-SQL reserved keyword; with QUOTED_IDENTIFIER on, the quoted identifier is the only form that reliably resolves. No other table or column name is quoted.",
    "EF Core extension methods were read as follows: IsCharType(n) = fixed-length non-unicode char(n); IsNVarCharMaxType() = nvarchar(max); IsUnicode(false) = varchar; IsUtc() = a value converter that stores UTC, with no change to the column type. Only length/nullable are expressed in the annotations because no DDL is generated or validated; the existing columns are untouched.",
    "DateTime columns are mapped to java.time.LocalDateTime (no time-zone conversion is applied, so the stored values are read back as they are); byte[] NameHash maps to a VARBINARY field; short PublishStatusQueryId maps to Short.",
    "Integer primary keys follow the EF Core convention of IDENTITY columns and use GenerationType.IDENTITY; keys marked ValueGeneratedNever carry no generation. Composite keys use nested @IdClass types.",
    "Every foreign key is the scalar property named in the HasForeignKey call, so each @ManyToOne uses @JoinColumn on that column with insertable/updatable = false next to the basic column mapping of the same property (e.g. UserAreaCode, UserAreaCodeForSignInRedirect).",
    "PageDirectoryPath shares its primary key with PageDirectory (PageDirectoryId is both @Id and the FK); PageDirectory reaches it through @OneToOne(mappedBy = \"pageDirectory\").",
    "HasTrigger metadata (Cofoundry.*_CascadeDelete) has no JPA equivalent and is ignored; it is database-side behaviour and changes nothing about the rows returned.",
    "EF Core .Include(...) is rendered as LEFT JOIN FETCH, and SELECT DISTINCT is added wherever a to-many relationship is fetch joined so that the result list holds one entry per root entity as EF Core does.",
    "Numeric enum values assumed from the Cofoundry domain: WorkFlowStatus.Draft = 1, WorkFlowStatus.Published = 3, PublishStatusQuery.Latest = 0. These appear only in ORDER BY CASE expressions and in the PagePublishStatusQuery / draft-version filters.",
    "Query methods are named after the private/internal query method of the source handler (Query -> query, GetUserAsync -> getUser, GetPageVersionByIdAsync -> getPageVersionById, the inline queries named after what they return); parameters keep the source names. A handler whose source issues more than one LINQ query carries one public static method per query in its single file, each with its own .jpql.",
    "Projections that in C# build DTO objects (PageGroupMicroSummary, PageVersionQueryResult, UpdateCurrentUserCommand and the anonymous { PageBlock, BlockTypeFileName } results) are returned as untyped Query results with a scalar/entity selection of the same columns, because no DTO classes exist in the translation.",
    "Code that was commented out in the input (the FilterByStatus / FilterActive / FilterByPageId extension-query blocks, the GetRegionsAsync body and the count of pages using a template) and code that does not compile as given (references to queryResult, dbRegions) was not translated.",
    "Paging (ToPagedResultAsync), caching wrappers, permission checks, mappers, password verification and logging are outside the data-access translation and are not reproduced; the query methods return the prepared query without running it.",
    "Helper methods that are not mapped state (Page.GetId, PageAccessRule.GetId, PageDirectory.GetId, PageVersionBlock.GetVersionBlockId, PageTemplate.IsCustomEntityTemplate, Permission.GetUniqueCode/GetRequiredUniqueCode, User.IsEnabled/CanSignIn, Role.IsAnonymousRole/IsSuperAdminRole, the throwing navigation getters) were dropped; the predicates they express are written inline in the JPQL.",
    "Locale.IETFLanguageTag is mapped to the field ietfLanguageTag (column IETFLanguageTag) following the JavaBeans decapitalisation of a leading two-uppercase acronym."
  ]
}
```