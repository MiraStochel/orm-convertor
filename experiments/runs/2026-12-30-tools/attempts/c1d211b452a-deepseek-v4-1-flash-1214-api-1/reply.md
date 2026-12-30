FILE: EmailDomain.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.*;

@Entity
@Table(name = "\"EmailDomain\"", schema = "{{schema}}")
public class EmailDomain {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "EmailDomainId")
    private int emailDomainId;

    @Column(name = "Name")
    private String name;

    @Column(name = "NameHash")
    private byte[] nameHash;

    @Column(name = "CreateDate")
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
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.*;

@Entity
@Table(name = "\"ImageAsset\"", schema = "{{schema}}")
public class ImageAsset {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "ImageAssetId")
    private int imageAssetId;

    @Column(name = "FileName")
    private String fileName;

    @Column(name = "FileNameOnDisk")
    private String fileNameOnDisk;

    @Column(name = "FileExtension")
    private String fileExtension;

    @Column(name = "VerificationToken")
    private String verificationToken;

    @Column(name = "WidthInPixels")
    private int widthInPixels;

    @Column(name = "HeightInPixels")
    private int heightInPixels;

    @Column(name = "ImageCropAnchorLocationId")
    private Integer defaultAnchorLocation;

    @Column(name = "Title")
    private String title;

    @Column(name = "FileSizeInBytes")
    private long fileSizeInBytes;

    @Column(name = "FileUpdateDate")
    private LocalDateTime fileUpdateDate;

    @Column(name = "CreateDate")
    private LocalDateTime createDate;

    @Column(name = "CreatorId")
    private int creatorId;

    @ManyToOne
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User creator;

    @Column(name = "UpdateDate")
    private LocalDateTime updateDate;

    @Column(name = "UpdaterId")
    private int updaterId;

    @ManyToOne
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
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.*;

@Entity
@Table(name = "\"ImageAssetGroup\"", schema = "{{schema}}")
public class ImageAssetGroup {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "ImageAssetGroupId")
    private int imageAssetGroupId;

    @Column(name = "GroupName")
    private String groupName;

    @Column(name = "ParentImageAssetGroupId")
    private Integer parentImageAssetGroupId;

    @ManyToOne
    @JoinColumn(name = "ParentImageAssetGroupId", insertable = false, updatable = false)
    private ImageAssetGroup parentImageAssetGroup;

    @Column(name = "CreateDate")
    private LocalDateTime createDate;

    @Column(name = "CreatorId")
    private int creatorId;

    @ManyToOne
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

FILE: ImageAssetGroupItemId.java | JavaEntity
```java
package Shop;

import java.io.Serializable;
import java.util.Objects;

public class ImageAssetGroupItemId implements Serializable {
    public int imageAssetId;
    public int imageAssetGroupId;

    public ImageAssetGroupItemId() {}
    public ImageAssetGroupItemId(int imageAssetId, int imageAssetGroupId) {
        this.imageAssetId = imageAssetId;
        this.imageAssetGroupId = imageAssetGroupId;
    }
    public int getImageAssetId() { return imageAssetId; }
    public void setImageAssetId(int imageAssetId) { this.imageAssetId = imageAssetId; }
    public int getImageAssetGroupId() { return imageAssetGroupId; }
    public void setImageAssetGroupId(int imageAssetGroupId) { this.imageAssetGroupId = imageAssetGroupId; }
    @Override public boolean equals(Object o) {
        if (this == o) return true;
        if (!(o instanceof ImageAssetGroupItemId)) return false;
        ImageAssetGroupItemId that = (ImageAssetGroupItemId) o;
        return imageAssetId == that.imageAssetId && imageAssetGroupId == that.imageAssetGroupId;
    }
    @Override public int hashCode() { return Objects.hash(imageAssetId, imageAssetGroupId); }
}
```

FILE: ImageAssetGroupItem.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@Table(name = "\"ImageAssetGroupItem\"", schema = "{{schema}}")
@IdClass(ImageAssetGroupItemId.class)
public class ImageAssetGroupItem {
    @Id
    @Column(name = "ImageAssetId")
    private int imageAssetId;

    @ManyToOne
    @JoinColumn(name = "ImageAssetId", insertable = false, updatable = false)
    private ImageAsset imageAsset;

    @Id
    @Column(name = "ImageAssetGroupId")
    private int imageAssetGroupId;

    @ManyToOne
    @JoinColumn(name = "ImageAssetGroupId", insertable = false, updatable = false)
    private ImageAssetGroup imageAssetGroup;

    @Column(name = "Ordering")
    private int ordering;

    @Column(name = "CreateDate")
    private LocalDateTime createDate;

    @Column(name = "CreatorId")
    private int creatorId;

    @ManyToOne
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
}
```

FILE: ImageAssetTagId.java | JavaEntity
```java
package Shop;

import java.io.Serializable;
import java.util.Objects;

public class ImageAssetTagId implements Serializable {
    public int imageAssetId;
    public int tagId;

    public ImageAssetTagId() {}
    public ImageAssetTagId(int imageAssetId, int tagId) {
        this.imageAssetId = imageAssetId;
        this.tagId = tagId;
    }
    public int getImageAssetId() { return imageAssetId; }
    public void setImageAssetId(int imageAssetId) { this.imageAssetId = imageAssetId; }
    public int getTagId() { return tagId; }
    public void setTagId(int tagId) { this.tagId = tagId; }
    @Override public boolean equals(Object o) {
        if (this == o) return true;
        if (!(o instanceof ImageAssetTagId)) return false;
        ImageAssetTagId that = (ImageAssetTagId) o;
        return imageAssetId == that.imageAssetId && tagId == that.tagId;
    }
    @Override public int hashCode() { return Objects.hash(imageAssetId, tagId); }
}
```

FILE: ImageAssetTag.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@Table(name = "\"ImageAssetTag\"", schema = "{{schema}}")
@IdClass(ImageAssetTagId.class)
public class ImageAssetTag {
    @Id
    @Column(name = "ImageAssetId")
    private int imageAssetId;

    @ManyToOne
    @JoinColumn(name = "ImageAssetId", insertable = false, updatable = false)
    private ImageAsset imageAsset;

    @Id
    @Column(name = "TagId")
    private int tagId;

    @ManyToOne
    @JoinColumn(name = "TagId", insertable = false, updatable = false)
    private Tag tag;

    @Column(name = "CreateDate")
    private LocalDateTime createDate;

    @Column(name = "CreatorId")
    private int creatorId;

    @ManyToOne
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
}
```

FILE: Locale.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.util.*;

@Entity
@Table(name = "\"Locale\"", schema = "{{schema}}")
public class Locale {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "LocaleId")
    private int localeId;

    @Column(name = "ParentLocaleId")
    private Integer parentLocaleId;

    @ManyToOne
    @JoinColumn(name = "ParentLocaleId", insertable = false, updatable = false)
    private Locale parentLocale;

    @Column(name = "IETFLanguageTag")
    private String IETFLanguageTag;

    @Column(name = "LocaleName")
    private String localeName;

    @Column(name = "IsActive")
    private boolean isActive;

    @OneToMany(mappedBy = "parentLocale")
    private Set<Locale> childLocales = new HashSet<>();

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
    public Set<Locale> getChildLocales() { return childLocales; }
    public void setChildLocales(Set<Locale> childLocales) { this.childLocales = childLocales; }
}
```

FILE: Page.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.*;

@Entity
@Table(name = "\"Page\"", schema = "{{schema}}")
public class Page {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageId")
    private int pageId;

    @Column(name = "PageDirectoryId")
    private int pageDirectoryId;

    @ManyToOne
    @JoinColumn(name = "PageDirectoryId", insertable = false, updatable = false)
    private PageDirectory pageDirectory;

    @Column(name = "LocaleId")
    private Integer localeId;

    @ManyToOne
    @JoinColumn(name = "LocaleId", insertable = false, updatable = false)
    private Locale locale;

    @Column(name = "UrlPath")
    private String urlPath;

    @Column(name = "PageTypeId")
    private int pageTypeId;

    @Column(name = "CustomEntityDefinitionCode")
    private String customEntityDefinitionCode;

    @Column(name = "PublishStatusCode")
    private String publishStatusCode;

    @Column(name = "PublishDate")
    private LocalDateTime publishDate;

    @Column(name = "LastPublishDate")
    private LocalDateTime lastPublishDate;

    @Column(name = "AccessRuleViolationActionId")
    private int accessRuleViolationActionId;

    @Column(name = "UserAreaCodeForSignInRedirect")
    private String userAreaCodeForSignInRedirect;

    @ManyToOne
    @JoinColumn(name = "UserAreaCodeForSignInRedirect", insertable = false, updatable = false)
    private UserArea userAreaForSignInRedirect;

    @Column(name = "CreateDate")
    private LocalDateTime createDate;

    @Column(name = "CreatorId")
    private int creatorId;

    @ManyToOne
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
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@Table(name = "\"PageAccessRule\"", schema = "{{schema}}")
public class PageAccessRule {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageAccessRuleId")
    private int pageAccessRuleId;

    @Column(name = "PageId")
    private int pageId;

    @ManyToOne
    @JoinColumn(name = "PageId", insertable = false, updatable = false)
    private Page page;

    @Column(name = "UserAreaCode")
    private String userAreaCode;

    @ManyToOne
    @JoinColumn(name = "UserAreaCode", insertable = false, updatable = false)
    private UserArea userArea;

    @Column(name = "RoleId")
    private Integer roleId;

    @ManyToOne
    @JoinColumn(name = "RoleId", insertable = false, updatable = false)
    private Role role;

    @Column(name = "CreateDate")
    private LocalDateTime createDate;

    @Column(name = "CreatorId")
    private int creatorId;

    @ManyToOne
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
import java.util.*;

@Entity
@Table(name = "\"PageBlockType\"", schema = "{{schema}}")
public class PageBlockType {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageBlockTypeId")
    private int pageBlockTypeId;

    @Column(name = "Name")
    private String name;

    @Column(name = "Description")
    private String description;

    @Column(name = "FileName")
    private String fileName;

    @Column(name = "IsArchived")
    private boolean isArchived;

    @Column(name = "CreateDate")
    private LocalDateTime createDate;

    @Column(name = "UpdateDate")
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
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@Table(name = "\"PageBlockTypeTemplate\"", schema = "{{schema}}")
public class PageBlockTypeTemplate {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageBlockTypeTemplateId")
    private int pageBlockTypeTemplateId;

    @Column(name = "PageBlockTypeId")
    private int pageBlockTypeId;

    @ManyToOne
    @JoinColumn(name = "PageBlockTypeId", insertable = false, updatable = false)
    private PageBlockType pageBlockType;

    @Column(name = "Name")
    private String name;

    @Column(name = "FileName")
    private String fileName;

    @Column(name = "CreateDate")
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
import java.util.*;

@Entity
@Table(name = "\"PageDirectory\"", schema = "{{schema}}")
public class PageDirectory {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageDirectoryId")
    private int pageDirectoryId;

    @Column(name = "ParentPageDirectoryId")
    private Integer parentPageDirectoryId;

    @ManyToOne
    @JoinColumn(name = "ParentPageDirectoryId", insertable = false, updatable = false)
    private PageDirectory parentPageDirectory;

    @Column(name = "Name")
    private String name;

    @Column(name = "UrlPath")
    private String urlPath;

    @Column(name = "AccessRuleViolationActionId")
    private int accessRuleViolationActionId;

    @Column(name = "UserAreaCodeForSignInRedirect")
    private String userAreaCodeForSignInRedirect;

    @ManyToOne
    @JoinColumn(name = "UserAreaCodeForSignInRedirect", insertable = false, updatable = false)
    private UserArea userAreaForSignInRedirect;

    @Column(name = "CreateDate")
    private LocalDateTime createDate;

    @Column(name = "CreatorId")
    private int creatorId;

    @ManyToOne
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

    @OneToOne(mappedBy = "pageDirectory")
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

@Entity
@Table(name = "\"PageDirectoryAccessRule\"", schema = "{{schema}}")
public class PageDirectoryAccessRule {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageDirectoryAccessRuleId")
    private int pageDirectoryAccessRuleId;

    @Column(name = "PageDirectoryId")
    private int pageDirectoryId;

    @ManyToOne
    @JoinColumn(name = "PageDirectoryId", insertable = false, updatable = false)
    private PageDirectory pageDirectory;

    @Column(name = "UserAreaCode")
    private String userAreaCode;

    @ManyToOne
    @JoinColumn(name = "UserAreaCode", insertable = false, updatable = false)
    private UserArea userArea;

    @Column(name = "RoleId")
    private Integer roleId;

    @ManyToOne
    @JoinColumn(name = "RoleId", insertable = false, updatable = false)
    private Role role;

    @Column(name = "CreateDate")
    private LocalDateTime createDate;

    @Column(name = "CreatorId")
    private int creatorId;

    @ManyToOne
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

FILE: PageDirectoryClosureId.java | JavaEntity
```java
package Shop;

import java.io.Serializable;
import java.util.Objects;

public class PageDirectoryClosureId implements Serializable {
    public int ancestorPageDirectoryId;
    public int descendantPageDirectoryId;

    public PageDirectoryClosureId() {}
    public PageDirectoryClosureId(int ancestorPageDirectoryId, int descendantPageDirectoryId) {
        this.ancestorPageDirectoryId = ancestorPageDirectoryId;
        this.descendantPageDirectoryId = descendantPageDirectoryId;
    }
    public int getAncestorPageDirectoryId() { return ancestorPageDirectoryId; }
    public void setAncestorPageDirectoryId(int ancestorPageDirectoryId) { this.ancestorPageDirectoryId = ancestorPageDirectoryId; }
    public int getDescendantPageDirectoryId() { return descendantPageDirectoryId; }
    public void setDescendantPageDirectoryId(int descendantPageDirectoryId) { this.descendantPageDirectoryId = descendantPageDirectoryId; }
    @Override public boolean equals(Object o) {
        if (this == o) return true;
        if (!(o instanceof PageDirectoryClosureId)) return false;
        PageDirectoryClosureId that = (PageDirectoryClosureId) o;
        return ancestorPageDirectoryId == that.ancestorPageDirectoryId && descendantPageDirectoryId == that.descendantPageDirectoryId;
    }
    @Override public int hashCode() { return Objects.hash(ancestorPageDirectoryId, descendantPageDirectoryId); }
}
```

FILE: PageDirectoryClosure.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;

@Entity
@Table(name = "\"PageDirectoryClosure\"", schema = "{{schema}}")
@IdClass(PageDirectoryClosureId.class)
public class PageDirectoryClosure {
    @Id
    @Column(name = "AncestorPageDirectoryId")
    private int ancestorPageDirectoryId;

    @ManyToOne
    @JoinColumn(name = "AncestorPageDirectoryId", insertable = false, updatable = false)
    private PageDirectory ancestorPageDirectory;

    @Id
    @Column(name = "DescendantPageDirectoryId")
    private int descendantPageDirectoryId;

    @ManyToOne
    @JoinColumn(name = "DescendantPageDirectoryId", insertable = false, updatable = false)
    private PageDirectory descendantPageDirectory;

    @Column(name = "Distance")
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
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@Table(name = "\"PageDirectoryLocale\"", schema = "{{schema}}")
public class PageDirectoryLocale {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageDirectoryLocaleId")
    private int pageDirectoryLocaleId;

    @Column(name = "PageDirectoryId")
    private int pageDirectoryId;

    @ManyToOne
    @JoinColumn(name = "PageDirectoryId", insertable = false, updatable = false)
    private PageDirectory pageDirectory;

    @Column(name = "LocaleId")
    private int localeId;

    @ManyToOne
    @JoinColumn(name = "LocaleId", insertable = false, updatable = false)
    private Locale locale;

    @Column(name = "UrlPath")
    private String urlPath;

    @Column(name = "CreateDate")
    private LocalDateTime createDate;

    @Column(name = "CreatorId")
    private int creatorId;

    @ManyToOne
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

@Entity
@Table(name = "\"PageDirectoryPath\"", schema = "{{schema}}")
public class PageDirectoryPath {
    @Id
    @Column(name = "PageDirectoryId")
    private int pageDirectoryId;

    @OneToOne
    @JoinColumn(name = "PageDirectoryId", insertable = false, updatable = false)
    private PageDirectory pageDirectory;

    @Column(name = "Depth")
    private int depth;

    @Column(name = "FullUrlPath")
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
import java.util.*;

@Entity
@Table(name = "\"PageGroup\"", schema = "{{schema}}")
public class PageGroup {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageGroupId")
    private int pageGroupId;

    @Column(name = "GroupName")
    private String groupName;

    @Column(name = "ParentPageGroupId")
    private Integer parentGroupId;

    @ManyToOne
    @JoinColumn(name = "ParentPageGroupId", insertable = false, updatable = false)
    private PageGroup parentPageGroup;

    @Column(name = "CreateDate")
    private LocalDateTime createDate;

    @Column(name = "CreatorId")
    private int creatorId;

    @ManyToOne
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

FILE: PageGroupItemId.java | JavaEntity
```java
package Shop;

import java.io.Serializable;
import java.util.Objects;

public class PageGroupItemId implements Serializable {
    public int pageId;
    public int pageGroupId;

    public PageGroupItemId() {}
    public PageGroupItemId(int pageId, int pageGroupId) {
        this.pageId = pageId;
        this.pageGroupId = pageGroupId;
    }
    public int getPageId() { return pageId; }
    public void setPageId(int pageId) { this.pageId = pageId; }
    public int getPageGroupId() { return pageGroupId; }
    public void setPageGroupId(int pageGroupId) { this.pageGroupId = pageGroupId; }
    @Override public boolean equals(Object o) {
        if (this == o) return true;
        if (!(o instanceof PageGroupItemId)) return false;
        PageGroupItemId that = (PageGroupItemId) o;
        return pageId == that.pageId && pageGroupId == that.pageGroupId;
    }
    @Override public int hashCode() { return Objects.hash(pageId, pageGroupId); }
}
```

FILE: PageGroupItem.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@Table(name = "\"PageGroupItem\"", schema = "{{schema}}")
@IdClass(PageGroupItemId.class)
public class PageGroupItem {
    @Id
    @Column(name = "PageId")
    private int pageId;

    @ManyToOne
    @JoinColumn(name = "PageId", insertable = false, updatable = false)
    private Page page;

    @Id
    @Column(name = "PageGroupId")
    private int pageGroupId;

    @ManyToOne
    @JoinColumn(name = "PageGroupId", insertable = false, updatable = false)
    private PageGroup pageGroup;

    @Column(name = "Ordering")
    private int ordering;

    @Column(name = "CreateDate")
    private LocalDateTime createDate;

    @Column(name = "CreatorId")
    private int creatorId;

    @ManyToOne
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
}
```

FILE: PagePublishStatusQueryId.java | JavaEntity
```java
package Shop;

import java.io.Serializable;
import java.util.Objects;

public class PagePublishStatusQueryId implements Serializable {
    public int pageId;
    public short publishStatusQueryId;

    public PagePublishStatusQueryId() {}
    public PagePublishStatusQueryId(int pageId, short publishStatusQueryId) {
        this.pageId = pageId;
        this.publishStatusQueryId = publishStatusQueryId;
    }
    public int getPageId() { return pageId; }
    public void setPageId(int pageId) { this.pageId = pageId; }
    public short getPublishStatusQueryId() { return publishStatusQueryId; }
    public void setPublishStatusQueryId(short publishStatusQueryId) { this.publishStatusQueryId = publishStatusQueryId; }
    @Override public boolean equals(Object o) {
        if (this == o) return true;
        if (!(o instanceof PagePublishStatusQueryId)) return false;
        PagePublishStatusQueryId that = (PagePublishStatusQueryId) o;
        return pageId == that.pageId && publishStatusQueryId == that.publishStatusQueryId;
    }
    @Override public int hashCode() { return Objects.hash(pageId, publishStatusQueryId); }
}
```

FILE: PagePublishStatusQuery.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;

@Entity
@Table(name = "\"PagePublishStatusQuery\"", schema = "{{schema}}")
@IdClass(PagePublishStatusQueryId.class)
public class PagePublishStatusQuery {
    @Id
    @Column(name = "PageId")
    private int pageId;

    @ManyToOne
    @JoinColumn(name = "PageId", insertable = false, updatable = false)
    private Page page;

    @Id
    @Column(name = "PublishStatusQueryId")
    private short publishStatusQueryId;

    @Column(name = "PageVersionId")
    private int pageVersionId;

    @ManyToOne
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
}
```

FILE: PageTagId.java | JavaEntity
```java
package Shop;

import java.io.Serializable;
import java.util.Objects;

public class PageTagId implements Serializable {
    public int pageId;
    public int tagId;

    public PageTagId() {}
    public PageTagId(int pageId, int tagId) {
        this.pageId = pageId;
        this.tagId = tagId;
    }
    public int getPageId() { return pageId; }
    public void setPageId(int pageId) { this.pageId = pageId; }
    public int getTagId() { return tagId; }
    public void setTagId(int tagId) { this.tagId = tagId; }
    @Override public boolean equals(Object o) {
        if (this == o) return true;
        if (!(o instanceof PageTagId)) return false;
        PageTagId that = (PageTagId) o;
        return pageId == that.pageId && tagId == that.tagId;
    }
    @Override public int hashCode() { return Objects.hash(pageId, tagId); }
}
```

FILE: PageTag.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@Table(name = "\"PageTag\"", schema = "{{schema}}")
@IdClass(PageTagId.class)
public class PageTag {
    @Id
    @Column(name = "PageId")
    private int pageId;

    @ManyToOne
    @JoinColumn(name = "PageId", insertable = false, updatable = false)
    private Page page;

    @Id
    @Column(name = "TagId")
    private int tagId;

    @ManyToOne
    @JoinColumn(name = "TagId", insertable = false, updatable = false)
    private Tag tag;

    @Column(name = "CreateDate")
    private LocalDateTime createDate;

    @Column(name = "CreatorId")
    private int creatorId;

    @ManyToOne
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
}
```

FILE: PageTemplate.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.*;

@Entity
@Table(name = "\"PageTemplate\"", schema = "{{schema}}")
public class PageTemplate {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageTemplateId")
    private int pageTemplateId;

    @Column(name = "PageTypeId")
    private int pageTypeId;

    @Column(name = "FileName")
    private String fileName;

    @Column(name = "FullPath")
    private String fullPath;

    @Column(name = "Name")
    private String name;

    @Column(name = "Description")
    private String description;

    @Column(name = "CustomEntityDefinitionCode")
    private String customEntityDefinitionCode;

    @Column(name = "CustomEntityModelType")
    private String customEntityModelType;

    @Column(name = "IsArchived")
    private boolean isArchived;

    @Column(name = "CreateDate")
    private LocalDateTime createDate;

    @Column(name = "UpdateDate")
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
import java.util.*;

@Entity
@Table(name = "\"PageTemplateRegion\"", schema = "{{schema}}")
public class PageTemplateRegion {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageTemplateRegionId")
    private int pageTemplateRegionId;

    @Column(name = "PageTemplateId")
    private int pageTemplateId;

    @ManyToOne
    @JoinColumn(name = "PageTemplateId", insertable = false, updatable = false)
    private PageTemplate pageTemplate;

    @Column(name = "Name")
    private String name;

    @Column(name = "IsCustomEntityRegion")
    private boolean isCustomEntityRegion;

    @Column(name = "CreateDate")
    private LocalDateTime createDate;

    @Column(name = "UpdateDate")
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
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.*;

@Entity
@Table(name = "\"PageVersion\"", schema = "{{schema}}")
public class PageVersion {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageVersionId")
    private int pageVersionId;

    @Column(name = "PageId")
    private int pageId;

    @ManyToOne
    @JoinColumn(name = "PageId", insertable = false, updatable = false)
    private Page page;

    @Column(name = "PageTemplateId")
    private int pageTemplateId;

    @ManyToOne
    @JoinColumn(name = "PageTemplateId", insertable = false, updatable = false)
    private PageTemplate pageTemplate;

    @Column(name = "DisplayVersion")
    private int displayVersion;

    @Column(name = "Title")
    private String title;

    @Column(name = "MetaDescription")
    private String metaDescription;

    @Column(name = "WorkFlowStatusId")
    private int workFlowStatusId;

    @Column(name = "ExcludeFromSitemap")
    private boolean excludeFromSitemap;

    @Column(name = "OpenGraphTitle")
    private String openGraphTitle;

    @Column(name = "OpenGraphDescription")
    private String openGraphDescription;

    @Column(name = "OpenGraphImageId")
    private Integer openGraphImageId;

    @ManyToOne
    @JoinColumn(name = "OpenGraphImageId", insertable = false, updatable = false)
    private ImageAsset openGraphImageAsset;

    @Column(name = "CreateDate")
    private LocalDateTime createDate;

    @Column(name = "CreatorId")
    private int creatorId;

    @ManyToOne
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
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@Table(name = "\"PageVersionBlock\"", schema = "{{schema}}")
public class PageVersionBlock {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageVersionBlockId")
    private int pageVersionBlockId;

    @Column(name = "PageVersionId")
    private int pageVersionId;

    @ManyToOne
    @JoinColumn(name = "PageVersionId", insertable = false, updatable = false)
    private PageVersion pageVersion;

    @Column(name = "PageTemplateRegionId")
    private int pageTemplateRegionId;

    @ManyToOne
    @JoinColumn(name = "PageTemplateRegionId", insertable = false, updatable = false)
    private PageTemplateRegion pageTemplateRegion;

    @Column(name = "PageBlockTypeId")
    private int pageBlockTypeId;

    @ManyToOne
    @JoinColumn(name = "PageBlockTypeId", insertable = false, updatable = false)
    private PageBlockType pageBlockType;

    @Column(name = "SerializedData")
    private String serializedData;

    @Column(name = "Ordering")
    private int ordering;

    @Column(name = "PageBlockTypeTemplateId")
    private Integer pageBlockTypeTemplateId;

    @ManyToOne
    @JoinColumn(name = "PageBlockTypeTemplateId", insertable = false, updatable = false)
    private PageBlockTypeTemplate pageBlockTypeTemplate;

    @Column(name = "CreateDate")
    private LocalDateTime createDate;

    @Column(name = "CreatorId")
    private int creatorId;

    @ManyToOne
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User creator;

    @Column(name = "UpdateDate")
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
import java.util.*;

@Entity
@Table(name = "\"Permission\"", schema = "{{schema}}")
public class Permission {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PermissionId")
    private int permissionId;

    @Column(name = "EntityDefinitionCode")
    private String entityDefinitionCode;

    @Column(name = "PermissionCode")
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
package Shop;

import jakarta.persistence.*;
import java.util.*;

@Entity
@Table(name = "\"Role\"", schema = "{{schema}}")
public class Role {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "RoleId")
    private int roleId;

    @Column(name = "Title")
    private String title;

    @Column(name = "RoleCode")
    private String roleCode;

    @Column(name = "UserAreaCode")
    private String userAreaCode;

    @ManyToOne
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

FILE: RolePermissionId.java | JavaEntity
```java
package Shop;

import java.io.Serializable;
import java.util.Objects;

public class RolePermissionId implements Serializable {
    public int roleId;
    public int permissionId;

    public RolePermissionId() {}
    public RolePermissionId(int roleId, int permissionId) {
        this.roleId = roleId;
        this.permissionId = permissionId;
    }
    public int getRoleId() { return roleId; }
    public void setRoleId(int roleId) { this.roleId = roleId; }
    public int getPermissionId() { return permissionId; }
    public void setPermissionId(int permissionId) { this.permissionId = permissionId; }
    @Override public boolean equals(Object o) {
        if (this == o) return true;
        if (!(o instanceof RolePermissionId)) return false;
        RolePermissionId that = (RolePermissionId) o;
        return roleId == that.roleId && permissionId == that.permissionId;
    }
    @Override public int hashCode() { return Objects.hash(roleId, permissionId); }
}
```

FILE: RolePermission.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;

@Entity
@Table(name = "\"RolePermission\"", schema = "{{schema}}")
@IdClass(RolePermissionId.class)
public class RolePermission {
    @Id
    @Column(name = "RoleId")
    private int roleId;

    @ManyToOne
    @JoinColumn(name = "RoleId", insertable = false, updatable = false)
    private Role role;

    @Id
    @Column(name = "PermissionId")
    private int permissionId;

    @ManyToOne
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
    private int tagId;

    @Column(name = "TagText")
    private String tagText;

    @Column(name = "CreateDate")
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

@Entity
@Table(name = "\"User\"", schema = "{{schema}}")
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

    @Column(name = "Username")
    private String username;

    @Column(name = "UniqueUsername")
    private String uniqueUsername;

    @Column(name = "EmailDomainId")
    private Integer emailDomainId;

    @ManyToOne
    @JoinColumn(name = "EmailDomainId", insertable = false, updatable = false)
    private EmailDomain emailDomain;

    @Column(name = "Password")
    private String password;

    @Column(name = "PasswordHashVersion")
    private Integer passwordHashVersion;

    @Column(name = "SecurityStamp")
    private String securityStamp;

    @Column(name = "DeletedDate")
    private LocalDateTime deletedDate;

    @Column(name = "DeactivatedDate")
    private LocalDateTime deactivatedDate;

    @Column(name = "LastPasswordChangeDate")
    private LocalDateTime lastPasswordChangeDate;

    @Column(name = "LastSignInDate")
    private LocalDateTime lastSignInDate;

    @Column(name = "PreviousSignInDate")
    private LocalDateTime previousSignInDate;

    @Column(name = "RequirePasswordChange")
    private boolean requirePasswordChange;

    @Column(name = "RoleId")
    private int roleId;

    @ManyToOne
    @JoinColumn(name = "RoleId", insertable = false, updatable = false)
    private Role role;

    @Column(name = "UserAreaCode")
    private String userAreaCode;

    @ManyToOne
    @JoinColumn(name = "UserAreaCode", insertable = false, updatable = false)
    private UserArea userArea;

    @Column(name = "IsSystemAccount")
    private boolean isSystemAccount;

    @Column(name = "AccountVerifiedDate")
    private LocalDateTime accountVerifiedDate;

    @Column(name = "CreateDate")
    private LocalDateTime createDate;

    @Column(name = "CreatorId")
    private Integer creatorId;

    @ManyToOne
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
package Shop;

import jakarta.persistence.*;
import java.util.*;

@Entity
@Table(name = "\"UserArea\"", schema = "{{schema}}")
public class UserArea {
    @Id
    @Column(name = "UserAreaCode")
    private String userAreaCode;

    @Column(name = "Name")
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

FILE: AuthenticateUserCredentialsQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AuthenticateUserCredentialsQuery {
    public static TypedQuery<User> AuthenticateUserCredentialsQuery(EntityManager em, String userAreaCode, String uniqueUsername) {
        TypedQuery<User> q = em.createQuery("select u from User u where u.userAreaCode = :userAreaCode and u.isSystemAccount = false and u.deletedDate is null and u.deactivatedDate is null and u.uniqueUsername = :uniqueUsername", User.class);
        q.setParameter("userAreaCode", userAreaCode);
        q.setParameter("uniqueUsername", uniqueUsername);
        q.setMaxResults(1);
        return q;
    }
}
```

FILE: AuthenticateUserCredentialsQuery.jpql | JpqlQuery
```text
select u from User u where u.userAreaCode = :userAreaCode and u.isSystemAccount = false and u.deletedDate is null and u.deactivatedDate is null and u.uniqueUsername = :uniqueUsername
```

FILE: GetAllActiveLocalesQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllActiveLocalesQuery {
    public static TypedQuery<Locale> GetAllActiveLocalesQuery(EntityManager em) {
        return em.createQuery("select l from Locale l where l.isActive = true order by l.localeName", Locale.class);
    }
}
```

FILE: GetAllActiveLocalesQuery.jpql | JpqlQuery
```text
select l from Locale l where l.isActive = true order by l.localeName
```

FILE: GetAllPageBlockTypeSummariesQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllPageBlockTypeSummariesQuery {
    public static TypedQuery<PageBlockType> GetAllPageBlockTypeSummariesQuery(EntityManager em) {
        return em.createQuery("select distinct p from PageBlockType p left join fetch p.pageBlockTemplates where p.isArchived = false order by p.name", PageBlockType.class);
    }
}
```

FILE: GetAllPageBlockTypeSummariesQuery.jpql | JpqlQuery
```text
select distinct p from PageBlockType p left join fetch p.pageBlockTemplates where p.isArchived = false order by p.name
```

FILE: GetAllPageDirectoryRoutesQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllPageDirectoryRoutesQuery {
    public static TypedQuery<PageDirectory> GetAllPageDirectoryRoutesQuery(EntityManager em) {
        return em.createQuery("select distinct d from PageDirectory d left join fetch d.accessRules left join fetch d.pageDirectoryLocales", PageDirectory.class);
    }
}
```

FILE: GetAllPageDirectoryRoutesQuery.jpql | JpqlQuery
```text
select distinct d from PageDirectory d left join fetch d.accessRules left join fetch d.pageDirectoryLocales
```

FILE: GetAllPageGroupMicroSummariesQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetAllPageGroupMicroSummariesQuery {
    public static Query GetAllPageGroupMicroSummariesQuery(EntityManager em) {
        return em.createQuery("select g.groupName, g.pageGroupId, g.parentGroupId from PageGroup g order by g.groupName");
    }
}
```

FILE: GetAllPageGroupMicroSummariesQuery.jpql | JpqlQuery
```text
select g.groupName, g.pageGroupId, g.parentGroupId from PageGroup g order by g.groupName
```

FILE: GetAllPageGroupSummariesQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetAllPageGroupSummariesQuery {
    public static Query GetAllPageGroupSummariesQuery(EntityManager em) {
        return em.createQuery("select g, g.creator, (select count(i) from PageGroupItem i where i.pageGroup = g) from PageGroup g left join g.creator order by g.groupName");
    }
}
```

FILE: GetAllPageGroupSummariesQuery.jpql | JpqlQuery
```text
select g, g.creator, (select count(i) from PageGroupItem i where i.pageGroup = g) from PageGroup g left join g.creator order by g.groupName
```

FILE: GetAllPageTemplateMicroSummariesQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllPageTemplateMicroSummariesQuery {
    public static TypedQuery<PageTemplate> GetAllPageTemplateMicroSummariesQuery(EntityManager em) {
        return em.createQuery("select t from PageTemplate t where t.isArchived = false order by t.fileName", PageTemplate.class);
    }
}
```

FILE: GetAllPageTemplateMicroSummariesQuery.jpql | JpqlQuery
```text
select t from PageTemplate t where t.isArchived = false order by t.fileName
```

FILE: GetPageAccessRuleSetDetailsByPageIdQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageAccessRuleSetDetailsByPageIdQuery {
    public static TypedQuery<Page> GetPageAccessRuleSetDetailsByPageIdQuery(EntityManager em, int pageId) {
        TypedQuery<Page> q = em.createQuery("select distinct p from Page p left join fetch p.accessRules where p.pageId = :pageId", Page.class);
        q.setParameter("pageId", pageId);
        q.setMaxResults(1);
        return q;
    }
}
```

FILE: GetPageAccessRuleSetDetailsByPageIdQuery.jpql | JpqlQuery
```text
select distinct p from Page p left join fetch p.accessRules where p.pageId = :pageId
```

FILE: GetPageAccessRuleSetDetailsByPageIdQuery_MapInheritedRules.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageAccessRuleSetDetailsByPageIdQuery_MapInheritedRules {
    public static TypedQuery<PageDirectoryClosure> GetPageAccessRuleSetDetailsByPageIdQuery_MapInheritedRules(EntityManager em, int pageDirectoryId) {
        TypedQuery<PageDirectoryClosure> q = em.createQuery("select distinct c from PageDirectoryClosure c left join fetch c.ancestorPageDirectory a left join fetch a.accessRules left join fetch a.pageDirectoryPath where c.descendantPageDirectoryId = :pageDirectoryId and exists (select r from PageDirectoryAccessRule r where r.pageDirectoryId = c.ancestorPageDirectoryId) order by c.distance desc", PageDirectoryClosure.class);
        q.setParameter("pageDirectoryId", pageDirectoryId);
        return q;
    }
}
```

FILE: GetPageAccessRuleSetDetailsByPageIdQuery_MapInheritedRules.jpql | JpqlQuery
```text
select distinct c from PageDirectoryClosure c left join fetch c.ancestorPageDirectory a left join fetch a.accessRules left join fetch a.pageDirectoryPath where c.descendantPageDirectoryId = :pageDirectoryId and exists (select r from PageDirectoryAccessRule r where r.pageDirectoryId = c.ancestorPageDirectoryId) order by c.distance desc
```

FILE: GetPageDetailsByIdQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageDetailsByIdQuery {
    public static TypedQuery<PageVersion> GetPageDetailsByIdQuery(EntityManager em, int id) {
        TypedQuery<PageVersion> q = em.createQuery("select distinct v from PageVersion v left join fetch v.creator left join fetch v.pageTemplate left join fetch v.page p left join fetch p.creator left join fetch p.pageTags pt left join fetch pt.tag left join fetch v.openGraphImageAsset img left join fetch img.creator where v.pageTemplate.isArchived = false and v.pageId = :id order by case when v.workFlowStatusId = 1 then 1 else 0 end desc, case when v.workFlowStatusId = 2 then 1 else 0 end desc, v.createDate desc", PageVersion.class);
        q.setParameter("id", id);
        q.setMaxResults(1);
        return q;
    }
}
```

FILE: GetPageDetailsByIdQuery.jpql | JpqlQuery
```text
select distinct v from PageVersion v left join fetch v.creator left join fetch v.pageTemplate left join fetch v.page p left join fetch p.creator left join fetch p.pageTags pt left join fetch pt.tag left join fetch v.openGraphImageAsset img left join fetch img.creator where v.pageTemplate.isArchived = false and v.pageId = :id order by case when v.workFlowStatusId = 1 then 1 else 0 end desc, case when v.workFlowStatusId = 2 then 1 else 0 end desc, v.createDate desc
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageDirectoryAccessDetailsByPageDirectoryIdQuery {
    public static TypedQuery<PageDirectory> GetPageDirectoryAccessDetailsByPageDirectoryIdQuery(EntityManager em, int pageDirectoryId) {
        TypedQuery<PageDirectory> q = em.createQuery("select distinct d from PageDirectory d left join fetch d.accessRules where d.pageDirectoryId = :pageDirectoryId", PageDirectory.class);
        q.setParameter("pageDirectoryId", pageDirectoryId);
        q.setMaxResults(1);
        return q;
    }
}
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdQuery.jpql | JpqlQuery
```text
select distinct d from PageDirectory d left join fetch d.accessRules where d.pageDirectoryId = :pageDirectoryId
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdQuery_MapInheritedRules.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageDirectoryAccessDetailsByPageDirectoryIdQuery_MapInheritedRules {
    public static TypedQuery<PageDirectoryClosure> GetPageDirectoryAccessDetailsByPageDirectoryIdQuery_MapInheritedRules(EntityManager em, int pageDirectoryId) {
        TypedQuery<PageDirectoryClosure> q = em.createQuery("select distinct c from PageDirectoryClosure c left join fetch c.ancestorPageDirectory a left join fetch a.accessRules left join fetch a.pageDirectoryPath where c.descendantPageDirectoryId = :pageDirectoryId and c.ancestorPageDirectoryId <> c.descendantPageDirectoryId and exists (select r from PageDirectoryAccessRule r where r.pageDirectoryId = c.ancestorPageDirectoryId) order by c.distance desc", PageDirectoryClosure.class);
        q.setParameter("pageDirectoryId", pageDirectoryId);
        return q;
    }
}
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdQuery_MapInheritedRules.jpql | JpqlQuery
```text
select distinct c from PageDirectoryClosure c left join fetch c.ancestorPageDirectory a left join fetch a.accessRules left join fetch a.pageDirectoryPath where c.descendantPageDirectoryId = :pageDirectoryId and c.ancestorPageDirectoryId <> c.descendantPageDirectoryId and exists (select r from PageDirectoryAccessRule r where r.pageDirectoryId = c.ancestorPageDirectoryId) order by c.distance desc
```

FILE: GetPageDirectoryEntityMicroSummariesByIdRangeQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;
import java.util.Collection;

public class GetPageDirectoryEntityMicroSummariesByIdRangeQuery {
    public static Query GetPageDirectoryEntityMicroSummariesByIdRangeQuery(EntityManager em, Collection<Integer> pageDirectoryIds) {
        Query q = em.createQuery("select d.pageDirectoryId, coalesce(d.name, d.urlPath), 'Page Directory', 'PDR' from PageDirectory d where d.pageDirectoryId in :pageDirectoryIds");
        q.setParameter("pageDirectoryIds", pageDirectoryIds);
        return q;
    }
}
```

FILE: GetPageDirectoryEntityMicroSummariesByIdRangeQuery.jpql | JpqlQuery
```text
select d.pageDirectoryId, coalesce(d.name, d.urlPath), 'Page Directory', 'PDR' from PageDirectory d where d.pageDirectoryId in :pageDirectoryIds
```

FILE: GetPageDirectoryTreeQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageDirectoryTreeQuery {
    public static Query GetPageDirectoryTreeQuery(EntityManager em) {
        return em.createQuery("select d, d.creator, (select count(p) from Page p where p.pageDirectory = d) from PageDirectory d left join d.creator");
    }
}
```

FILE: GetPageDirectoryTreeQuery.jpql | JpqlQuery
```text
select d, d.creator, (select count(p) from Page p where p.pageDirectory = d) from PageDirectory d left join d.creator
```

FILE: GetPageRegionDetailsByPageVersionIdQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageRegionDetailsByPageVersionIdQuery {
    public static TypedQuery<PageVersionBlock> GetPageRegionDetailsByPageVersionIdQuery(EntityManager em, int pageVersionId) {
        TypedQuery<PageVersionBlock> q = em.createQuery("select b from PageVersionBlock b where b.pageBlockType.isArchived = false and b.pageVersionId = :pageVersionId", PageVersionBlock.class);
        q.setParameter("pageVersionId", pageVersionId);
        return q;
    }
}
```

FILE: GetPageRegionDetailsByPageVersionIdQuery.jpql | JpqlQuery
```text
select b from PageVersionBlock b where b.pageBlockType.isArchived = false and b.pageVersionId = :pageVersionId
```

FILE: GetPageRenderDetailsByIdQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageRenderDetailsByIdQuery {
    public static TypedQuery<PageVersion> GetPageRenderDetailsByIdQuery(EntityManager em, int pageId, int pageVersionId) {
        TypedQuery<PageVersion> q = em.createQuery("select distinct v from PageVersion v left join fetch v.page left join fetch v.openGraphImageAsset left join fetch v.pageTemplate t left join fetch t.pageTemplateRegions where v.pageTemplate.isArchived = false and v.pageId = :pageId and v.pageVersionId = :pageVersionId", PageVersion.class);
        q.setParameter("pageId", pageId);
        q.setParameter("pageVersionId", pageVersionId);
        q.setMaxResults(1);
        return q;
    }
}
```

FILE: GetPageRenderDetailsByIdQuery.jpql | JpqlQuery
```text
select distinct v from PageVersion v left join fetch v.page left join fetch v.openGraphImageAsset left join fetch v.pageTemplate t left join fetch t.pageTemplateRegions where v.pageTemplate.isArchived = false and v.pageId = :pageId and v.pageVersionId = :pageVersionId
```

FILE: GetPageRenderDetailsByIdQuery_GetPageBlocksAsync.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageRenderDetailsByIdQuery_GetPageBlocksAsync {
    public static TypedQuery<PageVersionBlock> GetPageRenderDetailsByIdQuery_GetPageBlocksAsync(EntityManager em, int pageVersionId) {
        TypedQuery<PageVersionBlock> q = em.createQuery("select b from PageVersionBlock b where b.pageBlockType.isArchived = false and b.pageVersionId = :pageVersionId", PageVersionBlock.class);
        q.setParameter("pageVersionId", pageVersionId);
        return q;
    }
}
```

FILE: GetPageRenderDetailsByIdQuery_GetPageBlocksAsync.jpql | JpqlQuery
```text
select b from PageVersionBlock b where b.pageBlockType.isArchived = false and b.pageVersionId = :pageVersionId
```

FILE: GetPageRenderDetailsByIdRangeQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
import java.util.Collection;

public class GetPageRenderDetailsByIdRangeQuery {
    public static TypedQuery<PageVersionBlock> GetPageRenderDetailsByIdRangeQuery(EntityManager em, Collection<Integer> pageVersionIds) {
        TypedQuery<PageVersionBlock> q = em.createQuery("select b from PageVersionBlock b where b.pageBlockType.isArchived = false and b.pageVersionId in :pageVersionIds", PageVersionBlock.class);
        q.setParameter("pageVersionIds", pageVersionIds);
        return q;
    }
}
```

FILE: GetPageRenderDetailsByIdRangeQuery.jpql | JpqlQuery
```text
select b from PageVersionBlock b where b.pageBlockType.isArchived = false and b.pageVersionId in :pageVersionIds
```

FILE: GetPageRenderSummaryByIdQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageRenderSummaryByIdQuery {
    public static TypedQuery<PageVersion> GetPageRenderSummaryByIdQuery(EntityManager em, int pageId, int pageVersionId) {
        TypedQuery<PageVersion> q = em.createQuery("select v from PageVersion v left join fetch v.openGraphImageAsset where v.pageTemplate.isArchived = false and v.pageId = :pageId and v.pageVersionId = :pageVersionId", PageVersion.class);
        q.setParameter("pageId", pageId);
        q.setParameter("pageVersionId", pageVersionId);
        q.setMaxResults(1);
        return q;
    }
}
```

FILE: GetPageRenderSummaryByIdQuery.jpql | JpqlQuery
```text
select v from PageVersion v left join fetch v.openGraphImageAsset where v.pageTemplate.isArchived = false and v.pageId = :pageId and v.pageVersionId = :pageVersionId
```

FILE: GetPageRouteLookupQuery_GetPagesAsync.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageRouteLookupQuery_GetPagesAsync {
    public static TypedQuery<Page> GetPageRouteLookupQuery_GetPagesAsync(EntityManager em) {
        return em.createQuery("select distinct p from Page p left join fetch p.accessRules", Page.class);
    }
}
```

FILE: GetPageRouteLookupQuery_GetPagesAsync.jpql | JpqlQuery
```text
select distinct p from Page p left join fetch p.accessRules
```

FILE: GetPageRouteLookupQuery_GetPageVersionsAsync.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageRouteLookupQuery_GetPageVersionsAsync {
    public static Query GetPageRouteLookupQuery_GetPageVersionsAsync(EntityManager em) {
        return em.createQuery("select v.pageId, v.pageVersionId, v.title, v.workFlowStatusId, v.createDate, v.excludeFromSitemap, v.pageTemplateId from PageVersion v where v.pageTemplate.isArchived = false");
    }
}
```

FILE: GetPageRouteLookupQuery_GetPageVersionsAsync.jpql | JpqlQuery
```text
select v.pageId, v.pageVersionId, v.title, v.workFlowStatusId, v.createDate, v.excludeFromSitemap, v.pageTemplateId from PageVersion v where v.pageTemplate.isArchived = false
```

FILE: GetPageRouteLookupQuery_GetPageTemplatesAsync.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageRouteLookupQuery_GetPageTemplatesAsync {
    public static Query GetPageRouteLookupQuery_GetPageTemplatesAsync(EntityManager em) {
        return em.createQuery("select t.pageTemplateId, case when (select count(r) from PageTemplateRegion r where r.pageTemplate = t and r.isCustomEntityRegion = false) > 0 then true else false end, case when (select count(r) from PageTemplateRegion r where r.pageTemplate = t and r.isCustomEntityRegion = true) > 0 then true else false end from PageTemplate t where t.isArchived = false");
    }
}
```

FILE: GetPageRouteLookupQuery_GetPageTemplatesAsync.jpql | JpqlQuery
```text
select t.pageTemplateId, case when (select count(r) from PageTemplateRegion r where r.pageTemplate = t and r.isCustomEntityRegion = false) > 0 then true else false end, case when (select count(r) from PageTemplateRegion r where r.pageTemplate = t and r.isCustomEntityRegion = true) > 0 then true else false end from PageTemplate t where t.isArchived = false
```

FILE: GetPageRouteLookupQuery_GetAccessRulesAsync.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageRouteLookupQuery_GetAccessRulesAsync {
    public static TypedQuery<PageAccessRule> GetPageRouteLookupQuery_GetAccessRulesAsync(EntityManager em) {
        return em.createQuery("select r from PageAccessRule r order by r.userAreaCode, r.roleId", PageAccessRule.class);
    }
}
```

FILE: GetPageRouteLookupQuery_GetAccessRulesAsync.jpql | JpqlQuery
```text
select r from PageAccessRule r order by r.userAreaCode, r.roleId
```

FILE: GetPageSummariesByIdRangeQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
import java.util.Collection;

public class GetPageSummariesByIdRangeQuery {
    public static TypedQuery<Page> GetPageSummariesByIdRangeQuery(EntityManager em, Collection<Integer> pageIds) {
        TypedQuery<Page> q = em.createQuery("select distinct pg from PagePublishStatusQuery p join fetch p.page pg join fetch pg.creator where p.publishStatusQueryId = 0 and p.pageVersion.pageTemplate.isArchived = false and p.pageId in :pageIds", Page.class);
        q.setParameter("pageIds", pageIds);
        return q;
    }
}
```

FILE: GetPageSummariesByIdRangeQuery.jpql | JpqlQuery
```text
select distinct pg from PagePublishStatusQuery p join fetch p.page pg join fetch pg.creator where p.publishStatusQueryId = 0 and p.pageVersion.pageTemplate.isArchived = false and p.pageId in :pageIds
```

FILE: GetPageTemplateDetailsByIdQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageTemplateDetailsByIdQuery {
    public static TypedQuery<PageTemplate> GetPageTemplateDetailsByIdQuery(EntityManager em, int pageTemplateId) {
        TypedQuery<PageTemplate> q = em.createQuery("select distinct t from PageTemplate t left join fetch t.pageTemplateRegions where t.pageTemplateId = :pageTemplateId", PageTemplate.class);
        q.setParameter("pageTemplateId", pageTemplateId);
        q.setMaxResults(1);
        return q;
    }
}
```

FILE: GetPageTemplateDetailsByIdQuery.jpql | JpqlQuery
```text
select distinct t from PageTemplate t left join fetch t.pageTemplateRegions where t.pageTemplateId = :pageTemplateId
```

FILE: GetPageVersionBlockEntityMicroSummariesByIdRangeQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;
import java.util.Collection;

public class GetPageVersionBlockEntityMicroSummariesByIdRangeQuery {
    public static Query GetPageVersionBlockEntityMicroSummariesByIdRangeQuery(EntityManager em, Collection<Integer> pageVersionBlockIds) {
        Query q = em.createQuery("select b.pageVersionBlockId, b.pageVersion.pageId, b.pageVersion.title, 'PAG', 'Page', case when (select count(q) from PagePublishStatusQuery q where q.pageVersion = b.pageVersion) = 0 then true else false end from PageVersionBlock b where b.pageBlockType.isArchived = false and b.pageVersionBlockId in :pageVersionBlockIds");
        q.setParameter("pageVersionBlockIds", pageVersionBlockIds);
        return q;
    }
}
```

FILE: GetPageVersionBlockEntityMicroSummariesByIdRangeQuery.jpql | JpqlQuery
```text
select b.pageVersionBlockId, b.pageVersion.pageId, b.pageVersion.title, 'PAG', 'Page', case when (select count(q) from PagePublishStatusQuery q where q.pageVersion = b.pageVersion) = 0 then true else false end from PageVersionBlock b where b.pageBlockType.isArchived = false and b.pageVersionBlockId in :pageVersionBlockIds
```

FILE: GetPageVersionBlockRenderDetailsByIdQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageVersionBlockRenderDetailsByIdQuery {
    public static Query GetPageVersionBlockRenderDetailsByIdQuery(EntityManager em, int pageVersionBlockId) {
        Query q = em.createQuery("select b, b.pageBlockType.fileName from PageVersionBlock b where b.pageBlockType.isArchived = false and b.pageVersionBlockId = :pageVersionBlockId");
        q.setParameter("pageVersionBlockId", pageVersionBlockId);
        q.setMaxResults(1);
        return q;
    }
}
```

FILE: GetPageVersionBlockRenderDetailsByIdQuery.jpql | JpqlQuery
```text
select b, b.pageBlockType.fileName from PageVersionBlock b where b.pageBlockType.isArchived = false and b.pageVersionBlockId = :pageVersionBlockId
```

FILE: GetPageVersionBlockRenderDetailsByIdQuery_GetOrderedBlockIds.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageVersionBlockRenderDetailsByIdQuery_GetOrderedBlockIds {
    public static Query GetPageVersionBlockRenderDetailsByIdQuery_GetOrderedBlockIds(EntityManager em, int pageVersionId, int pageTemplateRegionId) {
        Query q = em.createQuery("select b.pageVersionBlockId from PageVersionBlock b where b.pageBlockType.isArchived = false and b.pageVersionId = :pageVersionId and b.pageTemplateRegionId = :pageTemplateRegionId order by b.ordering");
        q.setParameter("pageVersionId", pageVersionId);
        q.setParameter("pageTemplateRegionId", pageTemplateRegionId);
        return q;
    }
}
```

FILE: GetPageVersionBlockRenderDetailsByIdQuery_GetOrderedBlockIds.jpql | JpqlQuery
```text
select b.pageVersionBlockId from PageVersionBlock b where b.pageBlockType.isArchived = false and b.pageVersionId = :pageVersionId and b.pageTemplateRegionId = :pageTemplateRegionId order by b.ordering
```

FILE: GetPageVersionEntityMicroSummariesByIdRangeQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;
import java.util.Collection;

public class GetPageVersionEntityMicroSummariesByIdRangeQuery {
    public static Query GetPageVersionEntityMicroSummariesByIdRangeQuery(EntityManager em, Collection<Integer> pageVersionIds) {
        Query q = em.createQuery("select v.pageVersionId, v.pageId, v.title, 'PAG', 'Page', case when (select count(q) from PagePublishStatusQuery q where q.pageVersion = v) = 0 then true else false end from PageVersion v where v.pageVersionId in :pageVersionIds");
        q.setParameter("pageVersionIds", pageVersionIds);
        return q;
    }
}
```

FILE: GetPageVersionEntityMicroSummariesByIdRangeQuery.jpql | JpqlQuery
```text
select v.pageVersionId, v.pageId, v.title, 'PAG', 'Page', case when (select count(q) from PagePublishStatusQuery q where q.pageVersion = v) = 0 then true else false end from PageVersion v where v.pageVersionId in :pageVersionIds
```

FILE: GetPageVersionSummariesByPageIdQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageVersionSummariesByPageIdQuery {
    public static TypedQuery<PageVersion> GetPageVersionSummariesByPageIdQuery(EntityManager em, int id) {
        TypedQuery<PageVersion> q = em.createQuery("select distinct v from PageVersion v left join fetch v.creator left join fetch v.pageTemplate left join fetch v.openGraphImageAsset where v.pageTemplate.isArchived = false and v.pageId = :id order by case when v.workFlowStatusId = 1 then 1 else 0 end desc, v.createDate desc", PageVersion.class);
        q.setParameter("id", id);
        return q;
    }
}
```

FILE: GetPageVersionSummariesByPageIdQuery.jpql | JpqlQuery
```text
select distinct v from PageVersion v left join fetch v.creator left join fetch v.pageTemplate left join fetch v.openGraphImageAsset where v.pageTemplate.isArchived = false and v.pageId = :id order by case when v.workFlowStatusId = 1 then 1 else 0 end desc, v.createDate desc
```

FILE: GetRoleDetailsByRoleCodeQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetRoleDetailsByRoleCodeQuery {
    public static Query GetRoleDetailsByRoleCodeQuery(EntityManager em) {
        return em.createQuery("select r.roleCode, r.roleId from Role r where r.roleCode is not null");
    }
}
```

FILE: GetRoleDetailsByRoleCodeQuery.jpql | JpqlQuery
```text
select r.roleCode, r.roleId from Role r where r.roleCode is not null
```

FILE: GetUpdateCurrentUserCommandByIdQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetUpdateCurrentUserCommandByIdQuery {
    public static Query GetUpdateCurrentUserCommandByIdQuery(EntityManager em, int userId) {
        Query q = em.createQuery("select u.email, u.firstName, u.lastName from User u where u.isSystemAccount = false and u.deletedDate is null and u.deactivatedDate is null and u.userId = :userId");
        q.setParameter("userId", userId);
        q.setMaxResults(1);
        return q;
    }
}
```

FILE: GetUpdateCurrentUserCommandByIdQuery.jpql | JpqlQuery
```text
select u.email, u.firstName, u.lastName from User u where u.isSystemAccount = false and u.deletedDate is null and u.deactivatedDate is null and u.userId = :userId
```

FILE: GetUpdatePageAccessRuleSetCommandByIdQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUpdatePageAccessRuleSetCommandByIdQuery {
    public static TypedQuery<Page> GetUpdatePageAccessRuleSetCommandByIdQuery(EntityManager em, int id) {
        TypedQuery<Page> q = em.createQuery("select distinct p from Page p left join fetch p.accessRules where p.pageId = :id", Page.class);
        q.setParameter("id", id);
        q.setMaxResults(1);
        return q;
    }
}
```

FILE: GetUpdatePageAccessRuleSetCommandByIdQuery.jpql | JpqlQuery
```text
select distinct p from Page p left join fetch p.accessRules where p.pageId = :id
```

FILE: GetUpdatePageCommandByIdQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUpdatePageCommandByIdQuery {
    public static TypedQuery<Page> GetUpdatePageCommandByIdQuery(EntityManager em, int id) {
        TypedQuery<Page> q = em.createQuery("select distinct p from Page p left join fetch p.pageTags pt left join fetch pt.tag where p.pageId = :id", Page.class);
        q.setParameter("id", id);
        q.setMaxResults(1);
        return q;
    }
}
```

FILE: GetUpdatePageCommandByIdQuery.jpql | JpqlQuery
```text
select distinct p from Page p left join fetch p.pageTags pt left join fetch pt.tag where p.pageId = :id
```

FILE: GetUpdatePageDirectoryAccessRuleSetCommandByIdQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUpdatePageDirectoryAccessRuleSetCommandByIdQuery {
    public static TypedQuery<PageDirectory> GetUpdatePageDirectoryAccessRuleSetCommandByIdQuery(EntityManager em, int id) {
        TypedQuery<PageDirectory> q = em.createQuery("select distinct d from PageDirectory d left join fetch d.accessRules where d.pageDirectoryId = :id", PageDirectory.class);
        q.setParameter("id", id);
        q.setMaxResults(1);
        return q;
    }
}
```

FILE: GetUpdatePageDirectoryAccessRuleSetCommandByIdQuery.jpql | JpqlQuery
```text
select distinct d from PageDirectory d left join fetch d.accessRules where d.pageDirectoryId = :id
```

FILE: GetUpdatePageDirectoryCommandByIdQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUpdatePageDirectoryCommandByIdQuery {
    public static TypedQuery<PageDirectory> GetUpdatePageDirectoryCommandByIdQuery(EntityManager em, int id) {
        TypedQuery<PageDirectory> q = em.createQuery("select d from PageDirectory d where d.pageDirectoryId = :id", PageDirectory.class);
        q.setParameter("id", id);
        q.setMaxResults(1);
        return q;
    }
}
```

FILE: GetUpdatePageDirectoryCommandByIdQuery.jpql | JpqlQuery
```text
select d from PageDirectory d where d.pageDirectoryId = :id
```

FILE: GetUpdatePageDraftVersionCommandByIdQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetUpdatePageDraftVersionCommandByIdQuery {
    public static Query GetUpdatePageDraftVersionCommandByIdQuery(EntityManager em, int id) {
        Query q = em.createQuery("select v.metaDescription, v.openGraphDescription, v.openGraphImageId, v.openGraphTitle, v.pageId, case when v.excludeFromSitemap = false then true else false end, v.title from PageVersion v where v.pageTemplate.isArchived = false and v.pageId = :id and v.workFlowStatusId = 1");
        q.setParameter("id", id);
        q.setMaxResults(1);
        return q;
    }
}
```

FILE: GetUpdatePageDraftVersionCommandByIdQuery.jpql | JpqlQuery
```text
select v.metaDescription, v.openGraphDescription, v.openGraphImageId, v.openGraphTitle, v.pageId, case when v.excludeFromSitemap = false then true else false end, v.title from PageVersion v where v.pageTemplate.isArchived = false and v.pageId = :id and v.workFlowStatusId = 1
```

FILE: GetUpdatePageVersionBlockCommandByIdQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetUpdatePageVersionBlockCommandByIdQuery {
    public static Query GetUpdatePageVersionBlockCommandByIdQuery(EntityManager em, int id) {
        Query q = em.createQuery("select b, b.pageBlockType.fileName from PageVersionBlock b where b.pageVersionBlockId = :id");
        q.setParameter("id", id);
        q.setMaxResults(1);
        return q;
    }
}
```

FILE: GetUpdatePageVersionBlockCommandByIdQuery.jpql | JpqlQuery
```text
select b, b.pageBlockType.fileName from PageVersionBlock b where b.pageVersionBlockId = :id
```

FILE: GetUpdateUserCommandByIdQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUpdateUserCommandByIdQuery {
    public static TypedQuery<User> GetUpdateUserCommandByIdQuery(EntityManager em, int id) {
        TypedQuery<User> q = em.createQuery("select u from User u where u.deletedDate is null and u.isSystemAccount = false and u.userId = :id", User.class);
        q.setParameter("id", id);
        q.setMaxResults(1);
        return q;
    }
}
```

FILE: GetUpdateUserCommandByIdQuery.jpql | JpqlQuery
```text
select u from User u where u.deletedDate is null and u.isSystemAccount = false and u.userId = :id
```

FILE: GetUserDetailsByIdQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserDetailsByIdQuery {
    public static TypedQuery<User> GetUserDetailsByIdQuery(EntityManager em, int userId) {
        TypedQuery<User> q = em.createQuery("select u from User u left join fetch u.creator left join fetch u.role where u.userId = :userId", User.class);
        q.setParameter("userId", userId);
        q.setMaxResults(1);
        return q;
    }
}
```

FILE: GetUserDetailsByIdQuery.jpql | JpqlQuery
```text
select u from User u left join fetch u.creator left join fetch u.role where u.userId = :userId
```

FILE: GetUserMicroSummaryByEmailQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserMicroSummaryByEmailQuery {
    public static TypedQuery<User> GetUserMicroSummaryByEmailQuery(EntityManager em, String userAreaCode, String email) {
        TypedQuery<User> q = em.createQuery("select u from User u where u.userAreaCode = :userAreaCode and u.email = :email", User.class);
        q.setParameter("userAreaCode", userAreaCode);
        q.setParameter("email", email);
        q.setMaxResults(1);
        return q;
    }
}
```

FILE: GetUserMicroSummaryByEmailQuery.jpql | JpqlQuery
```text
select u from User u where u.userAreaCode = :userAreaCode and u.email = :email
```

FILE: GetUserMicroSummaryByIdQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserMicroSummaryByIdQuery {
    public static TypedQuery<User> GetUserMicroSummaryByIdQuery(EntityManager em, int userId) {
        TypedQuery<User> q = em.createQuery("select u from User u where u.userId = :userId", User.class);
        q.setParameter("userId", userId);
        q.setMaxResults(1);
        return q;
    }
}
```

FILE: GetUserMicroSummaryByIdQuery.jpql | JpqlQuery
```text
select u from User u where u.userId = :userId
```

FILE: GetUserMicroSummaryByUsernameQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserMicroSummaryByUsernameQuery {
    public static TypedQuery<User> GetUserMicroSummaryByUsernameQuery(EntityManager em, String userAreaCode, String uniqueUsername) {
        TypedQuery<User> q = em.createQuery("select u from User u where u.userAreaCode = :userAreaCode and u.uniqueUsername = :uniqueUsername", User.class);
        q.setParameter("userAreaCode", userAreaCode);
        q.setParameter("uniqueUsername", uniqueUsername);
        q.setMaxResults(1);
        return q;
    }
}
```

FILE: GetUserMicroSummaryByUsernameQuery.jpql | JpqlQuery
```text
select u from User u where u.userAreaCode = :userAreaCode and u.uniqueUsername = :uniqueUsername
```

FILE: GetUserSummaryByIdQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserSummaryByIdQuery {
    public static TypedQuery<User> GetUserSummaryByIdQuery(EntityManager em, int userId) {
        TypedQuery<User> q = em.createQuery("select u from User u left join fetch u.role left join fetch u.creator where u.userId = :userId", User.class);
        q.setParameter("userId", userId);
        q.setMaxResults(1);
        return q;
    }
}
```

FILE: GetUserSummaryByIdQuery.jpql | JpqlQuery
```text
select u from User u left join fetch u.role left join fetch u.creator where u.userId = :userId
```

FILE: ValidateUserAccountVerificationByEmailQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class ValidateUserAccountVerificationByEmailQuery {
    public static Query ValidateUserAccountVerificationByEmailQuery(EntityManager em, int userId) {
        Query q = em.createQuery("select u.email from User u where u.userId = :userId");
        q.setParameter("userId", userId);
        q.setMaxResults(1);
        return q;
    }
}
```

FILE: ValidateUserAccountVerificationByEmailQuery.jpql | JpqlQuery
```text
select u.email from User u where u.userId = :userId
```

REPORT:
```json
{
  "model": "ChatGPT",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "EclipseLink 5.0.0 with SQLServer target database is assumed to accept quoted table names via @Table(name=\"\\\"TableName\\\"\") and java.time.LocalDateTime mappings for SQL Server datetime2 columns.",
    "Composite primary keys are mapped with @IdClass and separate public key classes.",
    "Query classes are named after the Cofoundry query implied by each handler (handler name without the Handler suffix); helper queries are suffixed with the enclosing method name.",
    "For queries whose source projection contains Cofoundry entity-definition constants not present in the input, the constants were assumed to be 'PAG'/'Page' for pages and 'PDR'/'Page Directory' for page directories.",
    "WorkFlowStatus.Draft and WorkFlowStatus.Published were assumed to have database values 1 and 2, and PublishStatusQuery.Latest was assumed to have value 0.",
    "Commented-out EF query fragments in the input were not translated; only uncommented query expressions were translated.",
    "Collection navigations were mapped as java.util.Set to avoid multiple-bag fetch-join problems in EclipseLink."
  ]
}
```