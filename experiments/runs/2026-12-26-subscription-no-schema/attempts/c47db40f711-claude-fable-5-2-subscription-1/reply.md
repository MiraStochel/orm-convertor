FILE: EmailDomain.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import java.time.LocalDateTime;
import java.util.List;

public class EmailDomain {
    private int emailDomainId;
    private String name;
    private byte[] nameHash;
    private LocalDateTime createDate;
    private List<User> users;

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

import java.time.LocalDateTime;
import java.util.List;

public class ImageAsset {
    private int imageAssetId;
    private String fileName;
    private String fileNameOnDisk;
    private String fileExtension;
    private String verificationToken;
    private int widthInPixels;
    private int heightInPixels;
    private Integer defaultAnchorLocation;
    private String title;
    private long fileSizeInBytes;
    private LocalDateTime fileUpdateDate;
    private LocalDateTime createDate;
    private int creatorId;
    private User creator;
    private LocalDateTime updateDate;
    private int updaterId;
    private User updater;
    private List<ImageAssetGroupItem> imageAssetGroupItems;
    private List<ImageAssetTag> imageAssetTags;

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

import java.time.LocalDateTime;
import java.util.List;

public class ImageAssetGroup {
    private int imageAssetGroupId;
    private String groupName;
    private Integer parentImageAssetGroupId;
    private ImageAssetGroup parentImageAssetGroup;
    private LocalDateTime createDate;
    private int creatorId;
    private User creator;
    private List<ImageAssetGroupItem> imageAssetGroupItems;
    private List<ImageAssetGroup> childImageAssetGroups;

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

FILE: ImageAssetGroupItem.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import java.time.LocalDateTime;

public class ImageAssetGroupItem {
    private int imageAssetId;
    private ImageAsset imageAsset;
    private int imageAssetGroupId;
    private ImageAssetGroup imageAssetGroup;
    private int ordering;
    private LocalDateTime createDate;
    private int creatorId;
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

FILE: ImageAssetTag.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import java.time.LocalDateTime;

public class ImageAssetTag {
    private int imageAssetId;
    private ImageAsset imageAsset;
    private int tagId;
    private Tag tag;
    private LocalDateTime createDate;
    private int creatorId;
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

import java.util.List;

public class Locale {
    private int localeId;
    private Integer parentLocaleId;
    private Locale parentLocale;
    private String IETFLanguageTag;
    private String localeName;
    private boolean isActive;
    private List<Locale> childLocales;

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

import java.time.LocalDateTime;
import java.util.List;

public class Page {
    private int pageId;
    private int pageDirectoryId;
    private PageDirectory pageDirectory;
    private Integer localeId;
    private Locale locale;
    private String urlPath;
    private int pageTypeId;
    private String customEntityDefinitionCode;
    private String publishStatusCode;
    private LocalDateTime publishDate;
    private LocalDateTime lastPublishDate;
    private int accessRuleViolationActionId;
    private String userAreaCodeForSignInRedirect;
    private UserArea userAreaForSignInRedirect;
    private LocalDateTime createDate;
    private int creatorId;
    private User creator;
    private List<PageGroupItem> pageGroupItems;
    private List<PageTag> pageTags;
    private List<PageVersion> pageVersions;
    private List<PagePublishStatusQuery> pagePublishStatusQueries;
    private List<PageAccessRule> accessRules;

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

import java.time.LocalDateTime;

public class PageAccessRule {
    private int pageAccessRuleId;
    private int pageId;
    private Page page;
    private String userAreaCode;
    private UserArea userArea;
    private Integer roleId;
    private Role role;
    private LocalDateTime createDate;
    private int creatorId;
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

import java.time.LocalDateTime;
import java.util.List;

public class PageBlockType {
    private int pageBlockTypeId;
    private String name;
    private String description;
    private String fileName;
    private boolean isArchived;
    private LocalDateTime createDate;
    private LocalDateTime updateDate;
    private List<PageBlockTypeTemplate> pageBlockTemplates;
    private List<PageVersionBlock> pageVersionBlocks;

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

import java.time.LocalDateTime;

public class PageBlockTypeTemplate {
    private int pageBlockTypeTemplateId;
    private int pageBlockTypeId;
    private PageBlockType pageBlockType;
    private String name;
    private String description;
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

import java.time.LocalDateTime;
import java.util.List;

public class PageDirectory {
    private int pageDirectoryId;
    private Integer parentPageDirectoryId;
    private PageDirectory parentPageDirectory;
    private String name;
    private String urlPath;
    private int accessRuleViolationActionId;
    private String userAreaCodeForSignInRedirect;
    private UserArea userAreaForSignInRedirect;
    private LocalDateTime createDate;
    private int creatorId;
    private User creator;
    private List<Page> pages;
    private List<PageDirectory> childPageDirectories;
    private List<PageDirectoryLocale> pageDirectoryLocales;
    private List<PageDirectoryAccessRule> accessRules;
    private List<PageDirectoryClosure> ancestorPageDirectories;
    private List<PageDirectoryClosure> descendantPageDirectories;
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

import java.time.LocalDateTime;

public class PageDirectoryAccessRule {
    private int pageDirectoryAccessRuleId;
    private int pageDirectoryId;
    private PageDirectory pageDirectory;
    private String userAreaCode;
    private UserArea userArea;
    private Integer roleId;
    private Role role;
    private LocalDateTime createDate;
    private int creatorId;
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

public class PageDirectoryClosure {
    private int ancestorPageDirectoryId;
    private PageDirectory ancestorPageDirectory;
    private int descendantPageDirectoryId;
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
}
```

FILE: PageDirectoryLocale.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import java.time.LocalDateTime;

public class PageDirectoryLocale {
    private int pageDirectoryLocaleId;
    private int pageDirectoryId;
    private PageDirectory pageDirectory;
    private int localeId;
    private Locale locale;
    private String urlPath;
    private LocalDateTime createDate;
    private int creatorId;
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

public class PageDirectoryPath {
    private int pageDirectoryId;
    private PageDirectory pageDirectory;
    private int depth;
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

import java.time.LocalDateTime;
import java.util.List;

public class PageGroup {
    private int pageGroupId;
    private String groupName;
    private Integer parentGroupId;
    private PageGroup parentPageGroup;
    private LocalDateTime createDate;
    private int creatorId;
    private User creator;
    private List<PageGroupItem> pageGroupItems;
    private List<PageGroup> childPageGroups;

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

FILE: PageGroupItem.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import java.time.LocalDateTime;

public class PageGroupItem {
    private int pageId;
    private Page page;
    private int pageGroupId;
    private PageGroup pageGroup;
    private int ordering;
    private LocalDateTime createDate;
    private int creatorId;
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

FILE: PagePublishStatusQuery.java | JavaEntity
```java
package Cofoundry.Domain.Data;

public class PagePublishStatusQuery {
    private int pageId;
    private short publishStatusQueryId;
    private int pageVersionId;
    private Page page;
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

FILE: PageTag.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import java.time.LocalDateTime;

public class PageTag {
    private int pageId;
    private Page page;
    private int tagId;
    private Tag tag;
    private LocalDateTime createDate;
    private int creatorId;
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

import java.time.LocalDateTime;
import java.util.List;

public class PageTemplate {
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
    private List<PageTemplateRegion> pageTemplateRegions;
    private List<PageVersion> pageVersions;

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

import java.time.LocalDateTime;
import java.util.List;

public class PageTemplateRegion {
    private int pageTemplateRegionId;
    private int pageTemplateId;
    private PageTemplate pageTemplate;
    private String name;
    private boolean isCustomEntityRegion;
    private LocalDateTime createDate;
    private LocalDateTime updateDate;
    private List<PageVersionBlock> pageVersionBlocks;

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

import java.time.LocalDateTime;
import java.util.List;

public class PageVersion {
    private int pageVersionId;
    private int pageId;
    private Page page;
    private int pageTemplateId;
    private PageTemplate pageTemplate;
    private int displayVersion;
    private String title;
    private String metaDescription;
    private int workFlowStatusId;
    private boolean excludeFromSitemap;
    private String openGraphTitle;
    private String openGraphDescription;
    private Integer openGraphImageId;
    private ImageAsset openGraphImageAsset;
    private LocalDateTime createDate;
    private int creatorId;
    private User creator;
    private List<PagePublishStatusQuery> pagePublishStatusQueries;
    private List<PageVersionBlock> pageVersionBlocks;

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

import java.time.LocalDateTime;

public class PageVersionBlock {
    private int pageVersionBlockId;
    private int pageVersionId;
    private PageVersion pageVersion;
    private int pageTemplateRegionId;
    private PageTemplateRegion pageTemplateRegion;
    private int pageBlockTypeId;
    private PageBlockType pageBlockType;
    private String serializedData;
    private int ordering;
    private Integer pageBlockTypeTemplateId;
    private PageBlockTypeTemplate pageBlockTypeTemplate;
    private LocalDateTime createDate;
    private int creatorId;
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

import java.util.List;

public class Permission {
    private int permissionId;
    private String entityDefinitionCode;
    private String permissionCode;
    private List<RolePermission> rolePermissions;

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

import java.util.List;

public class Role {
    private int roleId;
    private String title;
    private String roleCode;
    private String userAreaCode;
    private UserArea userArea;
    private List<RolePermission> rolePermissions;
    private List<PageAccessRule> pageAccessRules;
    private List<PageDirectoryAccessRule> pageDirectoryAccessRules;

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

FILE: RolePermission.java | JavaEntity
```java
package Cofoundry.Domain.Data;

public class RolePermission {
    private int roleId;
    private Role role;
    private int permissionId;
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

import java.time.LocalDateTime;

public class Tag {
    private int tagId;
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

import java.time.LocalDateTime;

public class User {
    private int userId;
    private String firstName;
    private String lastName;
    private String displayName;
    private String email;
    private String uniqueEmail;
    private String username;
    private String uniqueUsername;
    private Integer emailDomainId;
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
    private int roleId;
    private Role role;
    private String userAreaCode;
    private UserArea userArea;
    private boolean isSystemAccount;
    private LocalDateTime accountVerifiedDate;
    private LocalDateTime createDate;
    private Integer creatorId;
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
package Cofoundry.Domain.Data;

import java.util.List;

public class UserArea {
    private String userAreaCode;
    private String name;
    private List<User> users;
    private List<PageAccessRule> pageAccessRules;
    private List<PageDirectoryAccessRule> pageDirectoryAccessRules;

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

FILE: AuthenticateUserCredentialsQueryHandler_GetUserAsync.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.AuthenticateUserCredentialsQueryHandler_GetUserAsync">
  <select id="GetUserAsync" resultType="Cofoundry.Domain.Data.User">
    SELECT TOP(1) [u].[UserId], [u].[FirstName], [u].[LastName], [u].[DisplayName], [u].[Email], [u].[UniqueEmail], [u].[Username], [u].[UniqueUsername], [u].[EmailDomainId], [u].[Password], [u].[PasswordHashVersion], [u].[SecurityStamp], [u].[DeletedDate], [u].[DeactivatedDate], [u].[LastPasswordChangeDate], [u].[LastSignInDate], [u].[PreviousSignInDate], [u].[RequirePasswordChange], [u].[RoleId], [u].[UserAreaCode], [u].[IsSystemAccount], [u].[AccountVerifiedDate], [u].[CreateDate], [u].[CreatorId]
    FROM [{{schema}}].[User] AS [u]
    WHERE [u].[UserAreaCode] = CAST(#{userAreaCode,jdbcType=VARCHAR} AS varchar(8000))
      AND [u].[IsSystemAccount] = CAST(0 AS bit)
      AND [u].[DeletedDate] IS NULL
      AND [u].[DeactivatedDate] IS NULL
      AND [u].[UniqueUsername] = #{uniqueUsername,jdbcType=NVARCHAR}
  </select>
</mapper>
```

FILE: AuthenticateUserCredentialsQueryHandler_GetUserAsync.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface AuthenticateUserCredentialsQueryHandler_GetUserAsync {
    List<User> GetUserAsync(@Param("userAreaCode") String userAreaCode, @Param("uniqueUsername") String uniqueUsername);
}
```

FILE: GetAllActiveLocalesQueryHandler_GetAllLocales.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.GetAllActiveLocalesQueryHandler_GetAllLocales">
  <select id="GetAllLocales" resultType="Cofoundry.Domain.Data.Locale">
    SELECT [l].[LocaleId], [l].[ParentLocaleId], [l].[IETFLanguageTag], [l].[LocaleName], [l].[IsActive]
    FROM [{{schema}}].[Locale] AS [l]
    WHERE [l].[IsActive] = CAST(1 AS bit)
    ORDER BY [l].[LocaleName]
  </select>
</mapper>
```

FILE: GetAllActiveLocalesQueryHandler_GetAllLocales.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.List;

public interface GetAllActiveLocalesQueryHandler_GetAllLocales {
    List<Locale> GetAllLocales();
}
```

FILE: GetAllPageBlockTypeSummariesQueryHandler_Query.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.GetAllPageBlockTypeSummariesQueryHandler_Query">
  <select id="Query" resultType="Cofoundry.Domain.Data.PageBlockType">
    SELECT [t].[PageBlockTypeId], [t].[Name], [t].[Description], [t].[FileName], [t].[IsArchived], [t].[CreateDate], [t].[UpdateDate]
    FROM [{{schema}}].[PageBlockType] AS [t]
    WHERE [t].[IsArchived] = CAST(0 AS bit)
    ORDER BY [t].[Name], [t].[PageBlockTypeId]
  </select>
</mapper>
```

FILE: GetAllPageBlockTypeSummariesQueryHandler_Query.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.List;

public interface GetAllPageBlockTypeSummariesQueryHandler_Query {
    List<PageBlockType> Query();
}
```

FILE: GetAllPageDirectoryRoutesQueryHandler_ExecuteAsync.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.GetAllPageDirectoryRoutesQueryHandler_ExecuteAsync">
  <select id="ExecuteAsync" resultType="Cofoundry.Domain.Data.PageDirectory">
    SELECT [d].[PageDirectoryId], [d].[ParentPageDirectoryId], [d].[Name], [d].[UrlPath], [d].[AccessRuleViolationActionId], [d].[UserAreaCodeForSignInRedirect], [d].[CreateDate], [d].[CreatorId]
    FROM [{{schema}}].[PageDirectory] AS [d]
    ORDER BY [d].[PageDirectoryId]
  </select>
</mapper>
```

FILE: GetAllPageDirectoryRoutesQueryHandler_ExecuteAsync.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.List;

public interface GetAllPageDirectoryRoutesQueryHandler_ExecuteAsync {
    List<PageDirectory> ExecuteAsync();
}
```

FILE: GetAllPageGroupMicroSummariesQueryHandler_ExecuteAsync.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.GetAllPageGroupMicroSummariesQueryHandler_ExecuteAsync">
  <select id="ExecuteAsync" resultType="map">
    SELECT [g].[GroupName] AS [Name], [g].[PageGroupId] AS [PageGroupId], [g].[ParentPageGroupId] AS [ParentGroupId]
    FROM [{{schema}}].[PageGroup] AS [g]
    ORDER BY [g].[GroupName]
  </select>
</mapper>
```

FILE: GetAllPageGroupMicroSummariesQueryHandler_ExecuteAsync.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.List;
import java.util.Map;

public interface GetAllPageGroupMicroSummariesQueryHandler_ExecuteAsync {
    List<Map<String, Object>> ExecuteAsync();
}
```

FILE: GetAllPageGroupSummariesQueryHandler_ExecuteAsync.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.GetAllPageGroupSummariesQueryHandler_ExecuteAsync">
  <select id="ExecuteAsync" resultType="map">
    SELECT [g].[PageGroupId] AS [PageGroup_PageGroupId], [g].[GroupName] AS [PageGroup_GroupName], [g].[ParentPageGroupId] AS [PageGroup_ParentGroupId], [g].[CreateDate] AS [PageGroup_CreateDate], [g].[CreatorId] AS [PageGroup_CreatorId],
      [u].[UserId] AS [Creator_UserId], [u].[FirstName] AS [Creator_FirstName], [u].[LastName] AS [Creator_LastName], [u].[DisplayName] AS [Creator_DisplayName], [u].[Email] AS [Creator_Email], [u].[UniqueEmail] AS [Creator_UniqueEmail], [u].[Username] AS [Creator_Username], [u].[UniqueUsername] AS [Creator_UniqueUsername], [u].[EmailDomainId] AS [Creator_EmailDomainId], [u].[Password] AS [Creator_Password], [u].[PasswordHashVersion] AS [Creator_PasswordHashVersion], [u].[SecurityStamp] AS [Creator_SecurityStamp], [u].[DeletedDate] AS [Creator_DeletedDate], [u].[DeactivatedDate] AS [Creator_DeactivatedDate], [u].[LastPasswordChangeDate] AS [Creator_LastPasswordChangeDate], [u].[LastSignInDate] AS [Creator_LastSignInDate], [u].[PreviousSignInDate] AS [Creator_PreviousSignInDate], [u].[RequirePasswordChange] AS [Creator_RequirePasswordChange], [u].[RoleId] AS [Creator_RoleId], [u].[UserAreaCode] AS [Creator_UserAreaCode], [u].[IsSystemAccount] AS [Creator_IsSystemAccount], [u].[AccountVerifiedDate] AS [Creator_AccountVerifiedDate], [u].[CreateDate] AS [Creator_CreateDate], [u].[CreatorId] AS [Creator_CreatorId],
      (SELECT COUNT(*) FROM [{{schema}}].[PageGroupItem] AS [i] WHERE [g].[PageGroupId] = [i].[PageGroupId]) AS [NumPages]
    FROM [{{schema}}].[PageGroup] AS [g]
    INNER JOIN [{{schema}}].[User] AS [u] ON [g].[CreatorId] = [u].[UserId]
    ORDER BY [g].[GroupName]
  </select>
</mapper>
```

FILE: GetAllPageGroupSummariesQueryHandler_ExecuteAsync.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.List;
import java.util.Map;

public interface GetAllPageGroupSummariesQueryHandler_ExecuteAsync {
    List<Map<String, Object>> ExecuteAsync();
}
```

FILE: GetAllPageTemplateMicroSummariesQueryHandler_ExecuteAsync.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.GetAllPageTemplateMicroSummariesQueryHandler_ExecuteAsync">
  <select id="ExecuteAsync" resultType="Cofoundry.Domain.Data.PageTemplate">
    SELECT [t].[PageTemplateId], [t].[PageTypeId], [t].[FileName], [t].[FullPath], [t].[Name], [t].[Description], [t].[CustomEntityDefinitionCode], [t].[CustomEntityModelType], [t].[IsArchived], [t].[CreateDate], [t].[UpdateDate]
    FROM [{{schema}}].[PageTemplate] AS [t]
    WHERE [t].[IsArchived] = CAST(0 AS bit)
    ORDER BY [t].[FileName]
  </select>
</mapper>
```

FILE: GetAllPageTemplateMicroSummariesQueryHandler_ExecuteAsync.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.List;

public interface GetAllPageTemplateMicroSummariesQueryHandler_ExecuteAsync {
    List<PageTemplate> ExecuteAsync();
}
```

FILE: GetPageAccessRuleSetDetailsByPageIdQueryHandler_ExecuteAsync.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.GetPageAccessRuleSetDetailsByPageIdQueryHandler_ExecuteAsync">
  <select id="ExecuteAsync" resultType="Cofoundry.Domain.Data.Page">
    SELECT TOP(2) [p].[PageId], [p].[PageDirectoryId], [p].[LocaleId], [p].[UrlPath], [p].[PageTypeId], [p].[CustomEntityDefinitionCode], [p].[PublishStatusCode], [p].[PublishDate], [p].[LastPublishDate], [p].[AccessRuleViolationActionId], [p].[UserAreaCodeForSignInRedirect], [p].[CreateDate], [p].[CreatorId]
    FROM [{{schema}}].[Page] AS [p]
    WHERE [p].[PageId] = #{query_PageId,jdbcType=INTEGER}
  </select>
</mapper>
```

FILE: GetPageAccessRuleSetDetailsByPageIdQueryHandler_ExecuteAsync.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageAccessRuleSetDetailsByPageIdQueryHandler_ExecuteAsync {
    List<Page> ExecuteAsync(@Param("query_PageId") int query_PageId);
}
```

FILE: GetPageAccessRuleSetDetailsByPageIdQueryHandler_MapInheritedRules.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.GetPageAccessRuleSetDetailsByPageIdQueryHandler_MapInheritedRules">
  <select id="MapInheritedRules" resultType="Cofoundry.Domain.Data.PageDirectoryClosure">
    SELECT [c].[AncestorPageDirectoryId], [c].[DescendantPageDirectoryId], [c].[Distance]
    FROM [{{schema}}].[PageDirectoryClosure] AS [c]
    INNER JOIN [{{schema}}].[PageDirectory] AS [d] ON [c].[AncestorPageDirectoryId] = [d].[PageDirectoryId]
    WHERE [c].[DescendantPageDirectoryId] = #{dbPage_PageDirectoryId,jdbcType=INTEGER}
      AND [c].[DescendantPageDirectoryId] = #{dbPage_PageDirectoryId,jdbcType=INTEGER}
      AND EXISTS (
        SELECT 1
        FROM [{{schema}}].[PageDirectoryAccessRule] AS [r]
        WHERE [r].[PageDirectoryId] = [c].[AncestorPageDirectoryId])
    ORDER BY [c].[Distance] DESC, [c].[AncestorPageDirectoryId], [c].[DescendantPageDirectoryId]
  </select>
</mapper>
```

FILE: GetPageAccessRuleSetDetailsByPageIdQueryHandler_MapInheritedRules.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageAccessRuleSetDetailsByPageIdQueryHandler_MapInheritedRules {
    List<PageDirectoryClosure> MapInheritedRules(@Param("dbPage_PageDirectoryId") int dbPage_PageDirectoryId);
}
```

FILE: GetPageDetailsByIdQueryHandler_GetPageVersionByIdAsync.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.GetPageDetailsByIdQueryHandler_GetPageVersionByIdAsync">
  <select id="GetPageVersionByIdAsync" resultType="Cofoundry.Domain.Data.PageVersion">
    SELECT TOP(1) [v].[PageVersionId], [v].[PageId], [v].[PageTemplateId], [v].[DisplayVersion], [v].[Title], [v].[MetaDescription], [v].[WorkFlowStatusId], [v].[ExcludeFromSitemap], [v].[OpenGraphTitle], [v].[OpenGraphDescription], [v].[OpenGraphImageId], [v].[CreateDate], [v].[CreatorId]
    FROM [{{schema}}].[PageVersion] AS [v]
    INNER JOIN [{{schema}}].[PageTemplate] AS [t] ON [v].[PageTemplateId] = [t].[PageTemplateId]
    INNER JOIN [{{schema}}].[User] AS [u] ON [v].[CreatorId] = [u].[UserId]
    INNER JOIN [{{schema}}].[Page] AS [p] ON [v].[PageId] = [p].[PageId]
    INNER JOIN [{{schema}}].[User] AS [pu] ON [p].[CreatorId] = [pu].[UserId]
    WHERE [t].[IsArchived] = CAST(0 AS bit)
      AND [v].[PageId] = #{id,jdbcType=INTEGER}
    ORDER BY CASE WHEN [v].[WorkFlowStatusId] = 1 THEN CAST(1 AS bit) ELSE CAST(0 AS bit) END DESC,
      CASE WHEN [v].[WorkFlowStatusId] = 4 THEN CAST(1 AS bit) ELSE CAST(0 AS bit) END DESC,
      [v].[CreateDate] DESC
  </select>
</mapper>
```

FILE: GetPageDetailsByIdQueryHandler_GetPageVersionByIdAsync.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageDetailsByIdQueryHandler_GetPageVersionByIdAsync {
    List<PageVersion> GetPageVersionByIdAsync(@Param("id") int id);
}
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler_ExecuteAsync.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler_ExecuteAsync">
  <select id="ExecuteAsync" resultType="Cofoundry.Domain.Data.PageDirectory">
    SELECT TOP(2) [d].[PageDirectoryId], [d].[ParentPageDirectoryId], [d].[Name], [d].[UrlPath], [d].[AccessRuleViolationActionId], [d].[UserAreaCodeForSignInRedirect], [d].[CreateDate], [d].[CreatorId]
    FROM [{{schema}}].[PageDirectory] AS [d]
    WHERE [d].[PageDirectoryId] = #{query_PageDirectoryId,jdbcType=INTEGER}
  </select>
</mapper>
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler_ExecuteAsync.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler_ExecuteAsync {
    List<PageDirectory> ExecuteAsync(@Param("query_PageDirectoryId") int query_PageDirectoryId);
}
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler_MapInheritedRules.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler_MapInheritedRules">
  <select id="MapInheritedRules" resultType="Cofoundry.Domain.Data.PageDirectoryClosure">
    SELECT [c].[AncestorPageDirectoryId], [c].[DescendantPageDirectoryId], [c].[Distance]
    FROM [{{schema}}].[PageDirectoryClosure] AS [c]
    INNER JOIN [{{schema}}].[PageDirectory] AS [d] ON [c].[AncestorPageDirectoryId] = [d].[PageDirectoryId]
    WHERE [c].[DescendantPageDirectoryId] = #{dbPageDirectory_PageDirectoryId,jdbcType=INTEGER}
      AND [c].[AncestorPageDirectoryId] &lt;&gt; [c].[DescendantPageDirectoryId]
      AND [c].[DescendantPageDirectoryId] = #{dbPageDirectory_PageDirectoryId,jdbcType=INTEGER}
      AND EXISTS (
        SELECT 1
        FROM [{{schema}}].[PageDirectoryAccessRule] AS [r]
        WHERE [r].[PageDirectoryId] = [c].[AncestorPageDirectoryId])
    ORDER BY [c].[Distance] DESC, [c].[AncestorPageDirectoryId], [c].[DescendantPageDirectoryId]
  </select>
</mapper>
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler_MapInheritedRules.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler_MapInheritedRules {
    List<PageDirectoryClosure> MapInheritedRules(@Param("dbPageDirectory_PageDirectoryId") int dbPageDirectory_PageDirectoryId);
}
```

FILE: GetPageDirectoryEntityMicroSummariesByIdRangeQueryHandler_ExecuteAsync.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.GetPageDirectoryEntityMicroSummariesByIdRangeQueryHandler_ExecuteAsync">
  <select id="ExecuteAsync" resultType="map">
    SELECT [d].[PageDirectoryId] AS [RootEntityId],
      COALESCE([d].[Name], [d].[UrlPath]) AS [RootEntityTitle],
      #{definition_Name,jdbcType=NVARCHAR} AS [EntityDefinitionName],
      #{definition_EntityDefinitionCode,jdbcType=NVARCHAR} AS [EntityDefinitionCode]
    FROM [{{schema}}].[PageDirectory] AS [d]
    WHERE [d].[PageDirectoryId] IN (NULL<foreach collection="query_PageDirectoryIds" item="item">, #{item,jdbcType=INTEGER}</foreach>)
  </select>
</mapper>
```

FILE: GetPageDirectoryEntityMicroSummariesByIdRangeQueryHandler_ExecuteAsync.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface GetPageDirectoryEntityMicroSummariesByIdRangeQueryHandler_ExecuteAsync {
    List<Map<String, Object>> ExecuteAsync(@Param("query_PageDirectoryIds") List<Integer> query_PageDirectoryIds, @Param("definition_Name") String definition_Name, @Param("definition_EntityDefinitionCode") String definition_EntityDefinitionCode);
}
```

FILE: GetPageDirectoryTreeQueryHandler_ExecuteAsync.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.GetPageDirectoryTreeQueryHandler_ExecuteAsync">
  <select id="ExecuteAsync" resultType="map">
    SELECT [u].[UserId] AS [Creator_UserId], [u].[FirstName] AS [Creator_FirstName], [u].[LastName] AS [Creator_LastName], [u].[DisplayName] AS [Creator_DisplayName], [u].[Email] AS [Creator_Email], [u].[UniqueEmail] AS [Creator_UniqueEmail], [u].[Username] AS [Creator_Username], [u].[UniqueUsername] AS [Creator_UniqueUsername], [u].[EmailDomainId] AS [Creator_EmailDomainId], [u].[Password] AS [Creator_Password], [u].[PasswordHashVersion] AS [Creator_PasswordHashVersion], [u].[SecurityStamp] AS [Creator_SecurityStamp], [u].[DeletedDate] AS [Creator_DeletedDate], [u].[DeactivatedDate] AS [Creator_DeactivatedDate], [u].[LastPasswordChangeDate] AS [Creator_LastPasswordChangeDate], [u].[LastSignInDate] AS [Creator_LastSignInDate], [u].[PreviousSignInDate] AS [Creator_PreviousSignInDate], [u].[RequirePasswordChange] AS [Creator_RequirePasswordChange], [u].[RoleId] AS [Creator_RoleId], [u].[UserAreaCode] AS [Creator_UserAreaCode], [u].[IsSystemAccount] AS [Creator_IsSystemAccount], [u].[AccountVerifiedDate] AS [Creator_AccountVerifiedDate], [u].[CreateDate] AS [Creator_CreateDate], [u].[CreatorId] AS [Creator_CreatorId],
      [d].[PageDirectoryId] AS [PageDirectory_PageDirectoryId], [d].[ParentPageDirectoryId] AS [PageDirectory_ParentPageDirectoryId], [d].[Name] AS [PageDirectory_Name], [d].[UrlPath] AS [PageDirectory_UrlPath], [d].[AccessRuleViolationActionId] AS [PageDirectory_AccessRuleViolationActionId], [d].[UserAreaCodeForSignInRedirect] AS [PageDirectory_UserAreaCodeForSignInRedirect], [d].[CreateDate] AS [PageDirectory_CreateDate], [d].[CreatorId] AS [PageDirectory_CreatorId],
      (SELECT COUNT(*) FROM [{{schema}}].[Page] AS [p] WHERE [d].[PageDirectoryId] = [p].[PageDirectoryId]) AS [NumPages]
    FROM [{{schema}}].[PageDirectory] AS [d]
    INNER JOIN [{{schema}}].[User] AS [u] ON [d].[CreatorId] = [u].[UserId]
  </select>
</mapper>
```

FILE: GetPageDirectoryTreeQueryHandler_ExecuteAsync.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.List;
import java.util.Map;

public interface GetPageDirectoryTreeQueryHandler_ExecuteAsync {
    List<Map<String, Object>> ExecuteAsync();
}
```

FILE: GetPageRegionDetailsByPageVersionIdQueryHandler_GetPageVersionBlocksAsync.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.GetPageRegionDetailsByPageVersionIdQueryHandler_GetPageVersionBlocksAsync">
  <select id="GetPageVersionBlocksAsync" resultType="Cofoundry.Domain.Data.PageVersionBlock">
    SELECT [b].[PageVersionBlockId], [b].[PageVersionId], [b].[PageTemplateRegionId], [b].[PageBlockTypeId], [b].[SerializedData], [b].[Ordering], [b].[PageBlockTypeTemplateId], [b].[CreateDate], [b].[CreatorId], [b].[UpdateDate]
    FROM [{{schema}}].[PageVersionBlock] AS [b]
    INNER JOIN [{{schema}}].[PageBlockType] AS [t] ON [b].[PageBlockTypeId] = [t].[PageBlockTypeId]
    WHERE [t].[IsArchived] = CAST(0 AS bit)
      AND [b].[PageVersionId] = #{query_PageVersionId,jdbcType=INTEGER}
  </select>
</mapper>
```

FILE: GetPageRegionDetailsByPageVersionIdQueryHandler_GetPageVersionBlocksAsync.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageRegionDetailsByPageVersionIdQueryHandler_GetPageVersionBlocksAsync {
    List<PageVersionBlock> GetPageVersionBlocksAsync(@Param("query_PageVersionId") int query_PageVersionId);
}
```

FILE: GetPageRenderDetailsByIdQueryHandler_QueryPageAsync.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.GetPageRenderDetailsByIdQueryHandler_QueryPageAsync">
  <select id="QueryPageAsync" resultType="Cofoundry.Domain.Data.PageVersion">
    SELECT TOP(1) [v].[PageVersionId], [v].[PageId], [v].[PageTemplateId], [v].[DisplayVersion], [v].[Title], [v].[MetaDescription], [v].[WorkFlowStatusId], [v].[ExcludeFromSitemap], [v].[OpenGraphTitle], [v].[OpenGraphDescription], [v].[OpenGraphImageId], [v].[CreateDate], [v].[CreatorId]
    FROM [{{schema}}].[PageVersion] AS [v]
    INNER JOIN [{{schema}}].[PageTemplate] AS [t] ON [v].[PageTemplateId] = [t].[PageTemplateId]
    INNER JOIN [{{sch