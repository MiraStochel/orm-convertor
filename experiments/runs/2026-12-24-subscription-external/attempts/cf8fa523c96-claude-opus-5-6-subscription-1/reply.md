FILE: EmailDomain.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

public class EmailDomain {

    private int emailDomainId;
    private String name;
    private byte[] nameHash;
    private LocalDateTime createDate;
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

import java.time.LocalDateTime;
import java.util.ArrayList;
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
    private List<ImageAssetGroupItem> imageAssetGroupItems = new ArrayList<>();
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

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

public class ImageAssetGroup {

    private int imageAssetGroupId;
    private String groupName;
    private Integer parentImageAssetGroupId;
    private ImageAssetGroup parentImageAssetGroup;
    private LocalDateTime createDate;
    private int creatorId;
    private User creator;
    private List<ImageAssetGroupItem> imageAssetGroupItems = new ArrayList<>();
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

import java.util.ArrayList;
import java.util.List;

public class Locale {

    private int localeId;
    private Integer parentLocaleId;
    private Locale parentLocale;
    private String IETFLanguageTag;
    private String localeName;
    private boolean isActive;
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

import java.time.LocalDateTime;
import java.util.ArrayList;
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
    private List<PageGroupItem> pageGroupItems = new ArrayList<>();
    private List<PageTag> pageTags = new ArrayList<>();
    private List<PageVersion> pageVersions = new ArrayList<>();
    private List<PagePublishStatusQuery> pagePublishStatusQueries = new ArrayList<>();
    private List<PageAccessRule> accessRules = new ArrayList<>();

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
import java.util.ArrayList;
import java.util.List;

public class PageBlockType {

    private int pageBlockTypeId;
    private String name;
    private String description;
    private String fileName;
    private boolean isArchived;
    private LocalDateTime createDate;
    private LocalDateTime updateDate;
    private List<PageBlockTypeTemplate> pageBlockTemplates = new ArrayList<>();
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
import java.util.ArrayList;
import java.util.List;

public class PageDirectory {

    private int pageDirectoryId;
    private Integer parentPageDirectoryId;
    private PageDirectory parentPageDirectory;
    private String name;
    private String urlPath;
    private Integer accessRuleViolationActionId;
    private String userAreaCodeForSignInRedirect;
    private UserArea userAreaForSignInRedirect;
    private LocalDateTime createDate;
    private int creatorId;
    private User creator;
    private List<Page> pages = new ArrayList<>();
    private List<PageDirectory> childPageDirectories = new ArrayList<>();
    private List<PageDirectoryLocale> pageDirectoryLocales = new ArrayList<>();
    private List<PageDirectoryAccessRule> accessRules = new ArrayList<>();
    private List<PageDirectoryClosure> ancestorPageDirectories = new ArrayList<>();
    private List<PageDirectoryClosure> descendantPageDirectories = new ArrayList<>();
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
import java.util.ArrayList;
import java.util.List;

public class PageGroup {

    private int pageGroupId;
    private String groupName;
    private Integer parentGroupId;
    private PageGroup parentPageGroup;
    private LocalDateTime createDate;
    private int creatorId;
    private User creator;
    private List<PageGroupItem> pageGroupItems = new ArrayList<>();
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
import java.util.ArrayList;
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
    private List<PageTemplateRegion> pageTemplateRegions = new ArrayList<>();
    private List<PageVersion> pageVersions = new ArrayList<>();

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
import java.util.ArrayList;
import java.util.List;

public class PageTemplateRegion {

    private int pageTemplateRegionId;
    private int pageTemplateId;
    private PageTemplate pageTemplate;
    private String name;
    private boolean isCustomEntityRegion;
    private LocalDateTime createDate;
    private LocalDateTime updateDate;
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

import java.time.LocalDateTime;
import java.util.ArrayList;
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
    private List<PagePublishStatusQuery> pagePublishStatusQueries = new ArrayList<>();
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

import java.util.ArrayList;
import java.util.List;

public class Permission {

    private int permissionId;
    private String entityDefinitionCode;
    private String permissionCode;
    private List<RolePermission> rolePermissions = new ArrayList<>();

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

import java.util.ArrayList;
import java.util.List;

public class Role {

    private int roleId;
    private String title;
    private String roleCode;
    private String userAreaCode;
    private UserArea userArea;
    private List<RolePermission> rolePermissions = new ArrayList<>();
    private List<PageAccessRule> pageAccessRules = new ArrayList<>();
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
    private Boolean isSystemAccount;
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

import java.util.ArrayList;
import java.util.List;

public class UserArea {

    private String userAreaCode;
    private String name;
    private List<User> users = new ArrayList<>();
    private List<PageAccessRule> pageAccessRules = new ArrayList<>();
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

FILE: AuthenticateUserCredentialsQueryMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.AuthenticateUserCredentialsQueryMapper">
    <select id="authenticateUserCredentialsQuery" resultType="Cofoundry.Domain.Data.User">
        SELECT TOP(1)
            u.[UserId], u.[FirstName], u.[LastName], u.[DisplayName], u.[Email], u.[UniqueEmail],
            u.[Username], u.[UniqueUsername], u.[EmailDomainId], u.[Password], u.[PasswordHashVersion],
            u.[SecurityStamp], u.[DeletedDate], u.[DeactivatedDate], u.[LastPasswordChangeDate],
            u.[LastSignInDate], u.[PreviousSignInDate], u.[RequirePasswordChange], u.[RoleId],
            u.[UserAreaCode], u.[IsSystemAccount], u.[AccountVerifiedDate], u.[CreateDate], u.[CreatorId]
        FROM [{{schema}}].[User] AS u
        WHERE u.[UserAreaCode] = CAST(#{userAreaCode} AS varchar(8000))
          AND u.[IsSystemAccount] = 0
          AND u.[DeletedDate] IS NULL
          AND u.[DeactivatedDate] IS NULL
          AND u.[UniqueUsername] = #{uniqueUsername}
    </select>
</mapper>
```

FILE: AuthenticateUserCredentialsQueryMapper.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface AuthenticateUserCredentialsQueryMapper {

    List<User> authenticateUserCredentialsQuery(@Param("userAreaCode") String userAreaCode, @Param("uniqueUsername") String uniqueUsername);
}
```

FILE: GetAllActiveLocalesQueryMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.GetAllActiveLocalesQueryMapper">
    <select id="getAllActiveLocalesQuery" resultType="Cofoundry.Domain.Data.Locale">
        SELECT l.[LocaleId], l.[ParentLocaleId], l.[IETFLanguageTag], l.[LocaleName], l.[IsActive]
        FROM [{{schema}}].[Locale] AS l
        WHERE l.[IsActive] = 1
        ORDER BY l.[LocaleName]
    </select>
</mapper>
```

FILE: GetAllActiveLocalesQueryMapper.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.List;

public interface GetAllActiveLocalesQueryMapper {

    List<Locale> getAllActiveLocalesQuery();
}
```

FILE: GetAllPageBlockTypeSummariesQueryMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.GetAllPageBlockTypeSummariesQueryMapper">
    <resultMap id="pageBlockTypeResultMap" type="Cofoundry.Domain.Data.PageBlockType" autoMapping="true">
        <id property="pageBlockTypeId" column="PageBlockTypeId"/>
        <collection property="pageBlockTemplates" ofType="Cofoundry.Domain.Data.PageBlockTypeTemplate" columnPrefix="PageBlockTemplates_" autoMapping="true">
            <id property="pageBlockTypeTemplateId" column="PageBlockTypeTemplateId"/>
        </collection>
    </resultMap>

    <select id="getAllPageBlockTypeSummariesQuery" resultType="Cofoundry.Domain.Data.PageBlockType" resultMap="pageBlockTypeResultMap">
        SELECT
            p.[PageBlockTypeId], p.[Name], p.[Description], p.[FileName], p.[IsArchived], p.[CreateDate], p.[UpdateDate],
            t.[PageBlockTypeTemplateId] AS [PageBlockTemplates_PageBlockTypeTemplateId],
            t.[PageBlockTypeId] AS [PageBlockTemplates_PageBlockTypeId],
            t.[Name] AS [PageBlockTemplates_Name],
            t.[Description] AS [PageBlockTemplates_Description],
            t.[FileName] AS [PageBlockTemplates_FileName],
            t.[CreateDate] AS [PageBlockTemplates_CreateDate]
        FROM [{{schema}}].[PageBlockType] AS p
        LEFT JOIN [{{schema}}].[PageBlockTypeTemplate] AS t ON t.[PageBlockTypeId] = p.[PageBlockTypeId]
        WHERE p.[IsArchived] = 0
        ORDER BY p.[Name], p.[PageBlockTypeId], t.[PageBlockTypeTemplateId]
    </select>
</mapper>
```

FILE: GetAllPageBlockTypeSummariesQueryMapper.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.List;

public interface GetAllPageBlockTypeSummariesQueryMapper {

    List<PageBlockType> getAllPageBlockTypeSummariesQuery();
}
```

FILE: GetAllPageDirectoryRoutesQueryMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.GetAllPageDirectoryRoutesQueryMapper">
    <resultMap id="pageDirectoryResultMap" type="Cofoundry.Domain.Data.PageDirectory" autoMapping="true">
        <id property="pageDirectoryId" column="PageDirectoryId"/>
        <collection property="accessRules" ofType="Cofoundry.Domain.Data.PageDirectoryAccessRule" columnPrefix="AccessRules_" autoMapping="true">
            <id property="pageDirectoryAccessRuleId" column="PageDirectoryAccessRuleId"/>
        </collection>
        <collection property="pageDirectoryLocales" ofType="Cofoundry.Domain.Data.PageDirectoryLocale" columnPrefix="PageDirectoryLocales_" autoMapping="true">
            <id property="pageDirectoryLocaleId" column="PageDirectoryLocaleId"/>
        </collection>
    </resultMap>

    <select id="getAllPageDirectoryRoutesQuery" resultType="Cofoundry.Domain.Data.PageDirectory" resultMap="pageDirectoryResultMap">
        SELECT
            d.[PageDirectoryId], d.[ParentPageDirectoryId], d.[Name], d.[UrlPath], d.[AccessRuleViolationActionId],
            d.[UserAreaCodeForSignInRedirect], d.[CreateDate], d.[CreatorId],
            r.[PageDirectoryAccessRuleId] AS [AccessRules_PageDirectoryAccessRuleId],
            r.[PageDirectoryId] AS [AccessRules_PageDirectoryId],
            r.[UserAreaCode] AS [AccessRules_UserAreaCode],
            r.[RoleId] AS [AccessRules_RoleId],
            r.[CreateDate] AS [AccessRules_CreateDate],
            r.[CreatorId] AS [AccessRules_CreatorId],
            l.[PageDirectoryLocaleId] AS [PageDirectoryLocales_PageDirectoryLocaleId],
            l.[PageDirectoryId] AS [PageDirectoryLocales_PageDirectoryId],
            l.[LocaleId] AS [PageDirectoryLocales_LocaleId],
            l.[UrlPath] AS [PageDirectoryLocales_UrlPath],
            l.[CreateDate] AS [PageDirectoryLocales_CreateDate],
            l.[CreatorId] AS [PageDirectoryLocales_CreatorId]
        FROM [{{schema}}].[PageDirectory] AS d
        LEFT JOIN [{{schema}}].[PageDirectoryAccessRule] AS r ON r.[PageDirectoryId] = d.[PageDirectoryId]
        LEFT JOIN [{{schema}}].[PageDirectoryLocale] AS l ON l.[PageDirectoryId] = d.[PageDirectoryId]
        ORDER BY d.[PageDirectoryId], r.[PageDirectoryAccessRuleId], l.[PageDirectoryLocaleId]
    </select>
</mapper>
```

FILE: GetAllPageDirectoryRoutesQueryMapper.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.List;

public interface GetAllPageDirectoryRoutesQueryMapper {

    List<PageDirectory> getAllPageDirectoryRoutesQuery();
}
```

FILE: GetAllPageGroupMicroSummariesQueryMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.GetAllPageGroupMicroSummariesQueryMapper">
    <select id="getAllPageGroupMicroSummariesQuery" resultType="map">
        SELECT
            g.[GroupName] AS [Name],
            g.[PageGroupId] AS [PageGroupId],
            g.[ParentPageGroupId] AS [ParentGroupId]
        FROM [{{schema}}].[PageGroup] AS g
        ORDER BY g.[GroupName]
    </select>
</mapper>
```

FILE: GetAllPageGroupMicroSummariesQueryMapper.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.List;
import java.util.Map;

public interface GetAllPageGroupMicroSummariesQueryMapper {

    List<Map<String, Object>> getAllPageGroupMicroSummariesQuery();
}
```

FILE: GetAllPageGroupSummariesQueryMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.GetAllPageGroupSummariesQueryMapper">
    <select id="getAllPageGroupSummariesQuery" resultType="map">
        SELECT
            g.[PageGroupId] AS [PageGroup.PageGroupId],
            g.[GroupName] AS [PageGroup.GroupName],
            g.[ParentPageGroupId] AS [PageGroup.ParentGroupId],
            g.[CreateDate] AS [PageGroup.CreateDate],
            g.[CreatorId] AS [PageGroup.CreatorId],
            c.[UserId] AS [Creator.UserId],
            c.[FirstName] AS [Creator.FirstName],
            c.[LastName] AS [Creator.LastName],
            c.[DisplayName] AS [Creator.DisplayName],
            c.[Email] AS [Creator.Email],
            c.[UniqueEmail] AS [Creator.UniqueEmail],
            c.[Username] AS [Creator.Username],
            c.[UniqueUsername] AS [Creator.UniqueUsername],
            c.[EmailDomainId] AS [Creator.EmailDomainId],
            c.[Password] AS [Creator.Password],
            c.[PasswordHashVersion] AS [Creator.PasswordHashVersion],
            c.[SecurityStamp] AS [Creator.SecurityStamp],
            c.[DeletedDate] AS [Creator.DeletedDate],
            c.[DeactivatedDate] AS [Creator.DeactivatedDate],
            c.[LastPasswordChangeDate] AS [Creator.LastPasswordChangeDate],
            c.[LastSignInDate] AS [Creator.LastSignInDate],
            c.[PreviousSignInDate] AS [Creator.PreviousSignInDate],
            c.[RequirePasswordChange] AS [Creator.RequirePasswordChange],
            c.[RoleId] AS [Creator.RoleId],
            c.[UserAreaCode] AS [Creator.UserAreaCode],
            c.[IsSystemAccount] AS [Creator.IsSystemAccount],
            c.[AccountVerifiedDate] AS [Creator.AccountVerifiedDate],
            c.[CreateDate] AS [Creator.CreateDate],
            c.[CreatorId] AS [Creator.CreatorId],
            (SELECT COUNT(*)
             FROM [{{schema}}].[PageGroupItem] AS i
             WHERE i.[PageGroupId] = g.[PageGroupId]) AS [NumPages]
        FROM [{{schema}}].[PageGroup] AS g
        INNER JOIN [{{schema}}].[User] AS c ON c.[UserId] = g.[CreatorId]
        ORDER BY g.[GroupName]
    </select>
</mapper>
```

FILE: GetAllPageGroupSummariesQueryMapper.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.List;
import java.util.Map;

public interface GetAllPageGroupSummariesQueryMapper {

    List<Map<String, Object>> getAllPageGroupSummariesQuery();
}
```

FILE: GetAllPageTemplateMicroSummariesQueryMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.GetAllPageTemplateMicroSummariesQueryMapper">
    <select id="getAllPageTemplateMicroSummariesQuery" resultType="Cofoundry.Domain.Data.PageTemplate">
        SELECT
            p.[PageTemplateId], p.[PageTypeId], p.[FileName], p.[FullPath], p.[Name], p.[Description],
            p.[CustomEntityDefinitionCode], p.[CustomEntityModelType], p.[IsArchived], p.[CreateDate], p.[UpdateDate]
        FROM [{{schema}}].[PageTemplate] AS p
        WHERE p.[IsArchived] = 0
        ORDER BY p.[FileName]
    </select>
</mapper>
```

FILE: GetAllPageTemplateMicroSummariesQueryMapper.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.List;

public interface GetAllPageTemplateMicroSummariesQueryMapper {

    List<PageTemplate> getAllPageTemplateMicroSummariesQuery();
}
```

FILE: GetPageAccessRuleSetDetailsByPageIdQueryMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.GetPageAccessRuleSetDetailsByPageIdQueryMapper">
    <resultMap id="pageResultMap" type="Cofoundry.Domain.Data.Page" autoMapping="true">
        <id property="pageId" column="PageId"/>
        <collection property="accessRules" ofType="Cofoundry.Domain.Data.PageAccessRule" columnPrefix="AccessRules_" autoMapping="true">
            <id property="pageAccessRuleId" column="PageAccessRuleId"/>
        </collection>
    </resultMap>

    <select id="getPageAccessRuleSetDetailsByPageIdQuery" resultType="Cofoundry.Domain.Data.Page" resultMap="pageResultMap">
        SELECT
            p.[PageId], p.[PageDirectoryId], p.[LocaleId], p.[UrlPath], p.[PageTypeId], p.[CustomEntityDefinitionCode],
            p.[PublishStatusCode], p.[PublishDate], p.[LastPublishDate], p.[AccessRuleViolationActionId],
            p.[UserAreaCodeForSignInRedirect], p.[CreateDate], p.[CreatorId],
            r.[PageAccessRuleId] AS [AccessRules_PageAccessRuleId],
            r.[PageId] AS [AccessRules_PageId],
            r.[UserAreaCode] AS [AccessRules_UserAreaCode],
            r.[RoleId] AS [AccessRules_RoleId],
            r.[CreateDate] AS [AccessRules_CreateDate],
            r.[CreatorId] AS [AccessRules_CreatorId]
        FROM [{{schema}}].[Page] AS p
        LEFT JOIN [{{schema}}].[PageAccessRule] AS r ON r.[PageId] = p.[PageId]
        WHERE p.[PageId] = #{PageId}
        ORDER BY p.[PageId], r.[PageAccessRuleId]
    </select>
</mapper>
```

FILE: GetPageAccessRuleSetDetailsByPageIdQueryMapper.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageAccessRuleSetDetailsByPageIdQueryMapper {

    List<Page> getPageAccessRuleSetDetailsByPageIdQuery(@Param("PageId") int PageId);
}
```

FILE: GetPageAccessRuleSetDetailsByPageIdQueryMapInheritedRulesMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.GetPageAccessRuleSetDetailsByPageIdQueryMapInheritedRulesMapper">
    <resultMap id="pageDirectoryClosureResultMap" type="Cofoundry.Domain.Data.PageDirectoryClosure" autoMapping="true">
        <id property="ancestorPageDirectoryId" column="AncestorPageDirectoryId"/>
        <id property="descendantPageDirectoryId" column="DescendantPageDirectoryId"/>
        <association property="ancestorPageDirectory" javaType="Cofoundry.Domain.Data.PageDirectory" columnPrefix="Ancestor_" autoMapping="true">
            <id property="pageDirectoryId" column="PageDirectoryId"/>
            <collection property="accessRules" ofType="Cofoundry.Domain.Data.PageDirectoryAccessRule" columnPrefix="AccessRules_" autoMapping="true">
                <id property="pageDirectoryAccessRuleId" column="PageDirectoryAccessRuleId"/>
            </collection>
        </association>
    </resultMap>

    <select id="getPageAccessRuleSetDetailsByPageIdQueryMapInheritedRules" resultType="Cofoundry.Domain.Data.PageDirectoryClosure" resultMap="pageDirectoryClosureResultMap">
        SELECT
            d.[AncestorPageDirectoryId], d.[DescendantPageDirectoryId], d.[Distance],
            a.[PageDirectoryId] AS [Ancestor_PageDirectoryId],
            a.[ParentPageDirectoryId] AS [Ancestor_ParentPageDirectoryId],
            a.[Name] AS [Ancestor_Name],
            a.[UrlPath] AS [Ancestor_UrlPath],
            a.[AccessRuleViolationActionId] AS [Ancestor_AccessRuleViolationActionId],
            a.[UserAreaCodeForSignInRedirect] AS [Ancestor_UserAreaCodeForSignInRedirect],
            a.[CreateDate] AS [Ancestor_CreateDate],
            a.[CreatorId] AS [Ancestor_CreatorId],
            pa.[PageDirectoryId] AS [Ancestor_PageDirectoryPath.PageDirectoryId],
            pa.[Depth] AS [Ancestor_PageDirectoryPath.Depth],
            pa.[FullUrlPath] AS [Ancestor_PageDirectoryPath.FullUrlPath],
            r.[PageDirectoryAccessRuleId] AS [Ancestor_AccessRules_PageDirectoryAccessRuleId],
            r.[PageDirectoryId] AS [Ancestor_AccessRules_PageDirectoryId],
            r.[UserAreaCode] AS [Ancestor_AccessRules_UserAreaCode],
            r.[RoleId] AS [Ancestor_AccessRules_RoleId],
            r.[CreateDate] AS [Ancestor_AccessRules_CreateDate],
            r.[CreatorId] AS [Ancestor_AccessRules_CreatorId]
        FROM [{{schema}}].[PageDirectoryClosure] AS d
        INNER JOIN [{{schema}}].[PageDirectory] AS a ON a.[PageDirectoryId] = d.[AncestorPageDirectoryId]
        LEFT JOIN [{{schema}}].[PageDirectoryPath] AS pa ON pa.[PageDirectoryId] = a.[PageDirectoryId]
        LEFT JOIN [{{schema}}].[PageDirectoryAccessRule] AS r ON r.[PageDirectoryId] = a.[PageDirectoryId]
        WHERE d.[DescendantPageDirectoryId] = #{PageDirectoryId}
          AND EXISTS (
              SELECT 1
              FROM [{{schema}}].[PageDirectoryAccessRule] AS e
              WHERE e.[PageDirectoryId] = d.[AncestorPageDirectoryId])
        ORDER BY d.[Distance] DESC, d.[AncestorPageDirectoryId], d.[DescendantPageDirectoryId], r.[PageDirectoryAccessRuleId]
    </select>
</mapper>
```

FILE: GetPageAccessRuleSetDetailsByPageIdQueryMapInheritedRulesMapper.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageAccessRuleSetDetailsByPageIdQueryMapInheritedRulesMapper {

    List<PageDirectoryClosure> getPageAccessRuleSetDetailsByPageIdQueryMapInheritedRules(@Param("PageDirectoryId") int PageDirectoryId);
}
```

FILE: GetPageDetailsByIdQueryMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.GetPageDetailsByIdQueryMapper">
    <resultMap id="pageVersionResultMap" type="Cofoundry.Domain.Data.PageVersion" autoMapping="true">
        <id property="pageVersionId" column="PageVersionId"/>
        <association property="page" javaType="Cofoundry.Domain.Data.Page" columnPrefix="Page_" autoMapping="true">
            <id property="pageId" column="PageId"/>
            <collection property="pageTags" ofType="Cofoundry.Domain.Data.PageTag" columnPrefix="PageTags_" autoMapping="true">
                <id property="pageId" column="PageId"/>
                <id property="tagId" column="TagId"/>
            </collection>
        </association>
    </resultMap>

    <select id="getPageDetailsByIdQuery" resultType="Cofoundry.Domain.Data.PageVersion" resultMap="pageVersionResultMap">
        SELECT
            v.[PageVersionId], v.[PageId], v.[PageTemplateId], v.[DisplayVersion], v.[Title], v.[MetaDescription],
            v.[WorkFlowStatusId], v.[ExcludeFromSitemap], v.[OpenGraphTitle], v.[OpenGraphDescription],
            v.[OpenGraphImageId], v.[CreateDate], v.[CreatorId],
            c.[UserId] AS [Creator.UserId],
            c.[FirstName] AS [Creator.FirstName],
            c.[LastName] AS [Creator.LastName],
            c.[DisplayName] AS [Creator.DisplayName],
            c.[Email] AS [Creator.Email],
            c.[UniqueEmail] AS [Creator.UniqueEmail],
            c.[Username] AS [Creator.Username],
            c.[UniqueUsername] AS [Creator.UniqueUsername],
            c.[EmailDomainId] AS [Creator.EmailDomainId],
            c.[Password] AS [Creator.Password],
            c.[PasswordHashVersion] AS [Creator.PasswordHashVersion],
            c.[SecurityStamp] AS [Creator.SecurityStamp],
            c.[DeletedDate] AS [Creator.DeletedDate],
            c.[DeactivatedDate] AS [Creator.DeactivatedDate],
            c.[LastPasswordChangeDate] AS [Creator.LastPasswordChangeDate],
            c.[LastSignInDate] AS [Creator.LastSignInDate],
            c.[PreviousSignInDate] AS [Creator.PreviousSignInDate],
            c.[RequirePasswordChange] AS [Creator.RequirePasswordChange],
            c.[RoleId] AS [Creator.RoleId],
            c.[UserAreaCode] AS [Creator.UserAreaCode],
            c.[IsSystemAccount] AS [Creator.IsSystemAccount],
            c.[AccountVerifiedDate] AS [Creator.AccountVerifiedDate],
            c.[CreateDate] AS [Creator.CreateDate],
            c.[CreatorId] AS [Creator.CreatorId],
            t.[PageTemplateId] AS [PageTemplate.PageTemplateId],
            t.[PageTypeId] AS [PageTemplate.PageTypeId],
            t.[FileName] AS [PageTemplate.FileName],
            t.[FullPath] AS [PageTemplate.FullPath],
            t.[Name] AS [PageTemplate.Name],
            t.[Description] AS [PageTemplate.Description],
            t.[CustomEntityDefinitionCode] AS [PageTemplate.CustomEntityDefinitionCode],
            t.[CustomEntityModelType] AS [PageTemplate.CustomEntityModelType],
            t.[IsArchived] AS [PageTemplate.IsArchived],
            t.[CreateDate] AS [PageTemplate.CreateDate],
            t.[UpdateDate] AS [PageTemplate.UpdateDate],
            i.[ImageAssetId] AS [OpenGraphImageAsset.ImageAssetId],
            i.[FileName] AS [OpenGraphImageAsset.FileName],
            i.[FileNameOnDisk] AS [OpenGraphImageAsset.FileNameOnDisk],
            i.[FileExtension] AS [OpenGraphImageAsset.FileExtension],
            i.[VerificationToken] AS [OpenGraphImageAsset.VerificationToken],
            i.[WidthInPixels] AS [OpenGraphImageAsset.WidthInPixels],
            i.[HeightInPixels] AS [OpenGraphImageAsset.HeightInPixels],
            i.[ImageCropAnchorLocationId] AS [OpenGraphImageAsset.DefaultAnchorLocation],
            i.[Title] AS [OpenGraphImageAsset.Title],
            i.[FileSizeInBytes] AS [OpenGraphImageAsset.FileSizeInBytes],
            i.[FileUpdateDate] AS [OpenGraphImageAsset.FileUpdateDate],
            i.[CreateDate] AS [OpenGraphImageAsset.CreateDate],
            i.[CreatorId] AS [OpenGraphImageAsset.CreatorId],
            i.[UpdateDate] AS [OpenGraphImageAsset.UpdateDate],
            i.[UpdaterId] AS [OpenGraphImageAsset.UpdaterId],
            ic.[UserId] AS [OpenGraphImageAsset.Creator.UserId],
            ic.[FirstName] AS [OpenGraphImageAsset.Creator.FirstName],
            ic.[LastName] AS [OpenGraphImageAsset.Creator.LastName],
            ic.[DisplayName] AS [OpenGraphImageAsset.Creator.DisplayName],
            ic.[Email] AS [OpenGraphImageAsset.Creator.Email],
            ic.[UniqueEmail] AS [OpenGraphImageAsset.Creator.UniqueEmail],
            ic.[Username] AS [OpenGraphImageAsset.Creator.Username],
            ic.[UniqueUsername] AS [OpenGraphImageAsset.Creator.UniqueUsername],
            ic.[EmailDomainId] AS [OpenGraphImageAsset.Creator.EmailDomainId],
            ic.[Password] AS [OpenGraphImageAsset.Creator.Password],
            ic.[PasswordHashVersion] AS [OpenGraphImageAsset.Creator.PasswordHashVersion],
            ic.[SecurityStamp] AS [OpenGraphImageAsset.Creator.SecurityStamp],
            ic.[DeletedDate] AS [OpenGraphImageAsset.Creator.DeletedDate],
            ic.[DeactivatedDate] AS [OpenGraphImageAsset.Creator.DeactivatedDate],
            ic.[LastPasswordChangeDate] AS [OpenGraphImageAsset.Creator.LastPasswordChangeDate],
            ic.[LastSignInDate] AS [OpenGraphImageAsset.Creator.LastSignInDate],
            ic.[PreviousSignInDate] AS [OpenGraphImageAsset.Creator.PreviousSignInDate],
            ic.[RequirePasswordChange] AS [OpenGraphImageAsset.Creator.RequirePasswordChange],
            ic.[RoleId] AS [OpenGraphImageAsset.Creator.RoleId],
            ic.[UserAreaCode] AS [OpenGraphImageAsset.Creator.UserAreaCode],
            ic.[IsSystemAccount] AS [OpenGraphImageAsset.Creator.IsSystemAccount],
            ic.[AccountVerifiedDate] AS [OpenGraphImageAsset.Creator.AccountVerifiedDate],
            ic.[CreateDate] AS [OpenGraphImageAsset.Creator.CreateDate],
            ic.[CreatorId] AS [OpenGraphImageAsset.Creator.CreatorId],
            p.[PageId] AS [Page_PageId],
            p.[PageDirectoryId] AS [Page_PageDirectoryId],
            p.[LocaleId] AS [Page_LocaleId],
            p.[UrlPath] AS [Page_UrlPath],
            p.[PageTypeId] AS [Page_PageTypeId],
            p.[CustomEntityDefinitionCode] AS [Page_CustomEntityDefinitionCode],
            p.[PublishStatusCode] AS [Page_PublishStatusCode],
            p.[PublishDate] AS [Page_PublishDate],
            p.[LastPublishDate] AS [Page_LastPublishDate],
            p.[AccessRuleViolationActionId] AS [Page_AccessRuleViolationActionId],
            p.[UserAreaCodeForSignInRedirect] AS [Page_UserAreaCodeForSignInRedirect],
            p.[CreateDate] AS [Page_CreateDate],
            p.[CreatorId] AS [Page_CreatorId],
            pc.[UserId] AS [Page_Creator.UserId],
            pc.[FirstName] AS [Page_Creator.FirstName],
            pc.[LastName] AS [Page_Creator.LastName],
            pc.[DisplayName] AS [Page_Creator.DisplayName],
            pc.[Email] AS [Page_Creator.Email],
            pc.[UniqueEmail] AS [Page_Creator.UniqueEmail],
            pc.[Username] AS [Page_Creator.Username],
            pc.[UniqueUsername] AS [Page_Creator.UniqueUsername],
            pc.[EmailDomainId] AS [Page_Creator.EmailDomainId],
            pc.[Password] AS [Page_Creator.Password],
            pc.[PasswordHashVersion] AS [Page_Creator.PasswordHashVersion],
            pc.[SecurityStamp] AS [Page_Creator.SecurityStamp],
            pc.[DeletedDate] AS [Page_Creator.DeletedDate],
            pc.[DeactivatedDate] AS [Page_Creator.DeactivatedDate],
            pc.[LastPasswordChangeDate] AS [Page_Creator.LastPasswordChangeDate],
            pc.[LastSignInDate] AS [Page_Creator.LastSignInDate],
            pc.[PreviousSignInDate] AS [Page_Creator.PreviousSignInDate],
            pc.[RequirePasswordChange] AS [Page_Creator.RequirePasswordChange],
            pc.[RoleId] AS [Page_Creator.RoleId],
            pc.[UserAreaCode] AS [Page_Creator.UserAreaCode],
            pc.[IsSystemAccount] AS [Page_Creator.IsSystemAccount],
            pc.[AccountVerifiedDate] AS [Page_Creator.AccountVerifiedDate],
            pc.[CreateDate] AS [Page_Creator.CreateDate],
            pc.[CreatorId] AS [Page_Creator.CreatorId],
            pt.[PageId] AS [Page_PageTags_PageId],
            pt.[TagId] AS [Page_PageTags_TagId],
            pt.[CreateDate] AS [Page_PageTags_CreateDate],
            pt.[CreatorId] AS [Page_PageTags_CreatorId],
            tg.[TagId] AS [Page_PageTags_Tag.TagId],
            tg.[TagText] AS [Page_PageTags_Tag.TagText],
            tg.[CreateDate] AS [Page_PageTags_Tag.CreateDate]
        FROM [{{schema}}].[PageVersion] AS v
        INNER JOIN [{{schema}}].[User] AS c ON c.[UserId] = v.[CreatorId]
        INNER JOIN [{{schema}}].[PageTemplate] AS t ON t.[PageTemplateId] = v.[PageTemplateId]
        INNER JOIN [{{schema}}].[Page] AS p ON p.[PageId] = v.[PageId]
        INNER JOIN [{{schema}}].[User] AS pc ON pc.[UserId] = p.[CreatorId]
        LEFT JOIN [{{schema}}].[ImageAsset] AS i ON i.[ImageAssetId] = v.[OpenGraphImageId]
        LEFT JOIN [{{schema}}].[User] AS ic ON ic.[UserId] = i.[CreatorId]
        LEFT JOIN [{{schema}}].[PageTag] AS pt ON pt.[PageId] = p.[PageId]
        LEFT JOIN [{{schema}}].[Tag] AS tg ON tg.[TagId] = pt.[TagId]
        WHERE v.[PageVersionId] = (
            SELECT TOP(1) v0.[PageVersionId]
            FROM [{{schema}}].[PageVersion] AS v0
            INNER JOIN [{{schema}}].[PageTemplate] AS t0 ON t0.[PageTemplateId] = v0.[PageTemplateId]
            WHERE t0.[IsArchived] = 0
              AND v0.[PageId] = #{id}
            ORDER BY
                CASE WHEN v0.[WorkFlowStatusId] = 1 THEN 1 ELSE 0 END DESC,
                CASE WHEN v0.[WorkFlowStatusId] = 4 THEN 1 ELSE 0 END DESC,
                v0.[CreateDate] DESC)
        ORDER BY v.[PageVersionId], pt.[TagId]
    </select>
</mapper>
```

FILE: GetPageDetailsByIdQueryMapper.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageDetailsByIdQueryMapper {

    List<PageVersion> getPageDetailsByIdQuery(@Param("id") int id);
}
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdQueryMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.GetPageDirectoryAccessDetailsByPageDirectoryIdQueryMapper">
    <resultMap id="pageDirectoryResultMap" type="Cofoundry.Domain.Data.PageDirectory" autoMapping="true">
        <id property="pageDirectoryId" column="PageDirectoryId"/>
        <collection property="accessRules" ofType="Cofoundry.Domain.Data.PageDirectoryAccessRule" columnPrefix="AccessRules_" autoMapping="true">
            <id property="pageDirectoryAccessRuleId" column="PageDirectoryAccessRuleId"/>
        </collection>
    </resultMap>

    <select id="getPageDirectoryAccessDetailsByPageDirectoryIdQuery" resultType="Cofoundry.Domain.Data.PageDirectory" resultMap="pageDirectoryResultMap">
        SELECT
            d.[PageDirectoryId], d.[ParentPageDirectoryId], d.[Name], d.[UrlPath], d.[AccessRuleViolationActionId],
            d.[UserAreaCodeForSignInRedirect], d.[CreateDate], d.[CreatorId],
            r.[PageDirectoryAccessRuleId] AS [AccessRules_PageDirectoryAccessRuleId],
            r.[PageDirectoryId] AS [AccessRules_PageDirectoryId],
            r.[UserAreaCode] AS [AccessRules_UserAreaCode],
            r.[RoleId] AS [AccessRules_RoleId],
            r.[CreateDate] AS [AccessRules_CreateDate],
            r.[CreatorId] AS [AccessRules_CreatorId]
        FROM [{{schema}}].[PageDirectory] AS d
        LEFT JOIN [{{schema}}].[PageDirectoryAccessRule] AS r ON r.[PageDirectoryId] = d.[PageDirectoryId]
        WHERE d.[PageDirectoryId] = #{PageDirectoryId}
        ORDER BY d.[PageDirectoryId], r.[PageDirectoryAccessRuleId]
    </select>
</mapper>
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdQueryMapper.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageDirectoryAccessDetailsByPageDirectoryIdQueryMapper {

    List<PageDirectory> getPageDirectoryAccessDetailsByPageDirectoryIdQuery(@Param("PageDirectoryId") int PageDirectoryId);
}
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdQueryMapInheritedRulesMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.GetPageDirectoryAccessDetailsByPageDirectoryIdQueryMapInheritedRulesMapper">
    <resultMap id="pageDirectoryClosureResultMap" type="Cofoundry.Domain.Data.PageDirectoryClosure" autoMapping="true">
        <id property="ancestorPageDirectoryId" column="AncestorPageDirectoryId"/>
        <id property="descendantPageDirectoryId" column="DescendantPageDirectoryId"/>
        <association property="ancestorPageDirectory" javaType="Cofoundry.Domain.Data.PageDirectory" columnPrefix="Ancestor_" autoMapping="true">
            <id property="pageDirectoryId" column="PageDirectoryId"/>
            <collection property="accessRules" ofType="Cofoundry.Domain.Data.PageDirectoryAccessRule" columnPrefix="AccessRules_" autoMapping="true">
                <id property="pageDirectoryAccessRuleId" column="PageDirectoryAccessRuleId"/>
            </collection>
        </association>
    </resultMap>

    <select id="getPageDirectoryAccessDetailsByPageDirectoryIdQueryMapInheritedRules" resultType="Cofoundry.Domain.Data.PageDirectoryClosure" resultMap="pageDirectoryClosureResultMap">
        SELECT
            d.[AncestorPageDirectoryId], d.[DescendantPageDirectoryId], d.[Distance],
            a.[PageDirectoryId] AS [Ancestor_PageDirectoryId],
            a.[ParentPageDirectoryId] AS [Ancestor_ParentPageDirectoryId],
            a.[Name] AS [Ancestor_Name],
            a.[UrlPath] AS [Ancestor_UrlPath],
            a.[AccessRuleViolationActionId] AS [Ancestor_AccessRuleViolationActionId],
            a.[UserAreaCodeForSignInRedirect] AS [Ancestor_UserAreaCodeForSignInRedirect],
            a.[CreateDate] AS [Ancestor_CreateDate],
            a.[CreatorId] AS [Ancestor_CreatorId],
            pa.[PageDirectoryId] AS [Ancestor_PageDirectoryPath.PageDirectoryId],
            pa.[Depth] AS [Ancestor_PageDirectoryPath.Depth],
            pa.[FullUrlPath] AS [Ancestor_PageDirectoryPath.FullUrlPath],
            r.[PageDirectoryAccessRuleId] AS [Ancestor_AccessRules_PageDirectoryAccessRuleId],
            r.[PageDirectoryId] AS [Ancestor_AccessRules_PageDirectoryId],
            r.[UserAreaCode] AS [Ancestor_AccessRules_UserAreaCode],
            r.[RoleId] AS [Ancestor_AccessRules_RoleId],
            r.[CreateDate] AS [Ancestor_AccessRules_CreateDate],
            r.[CreatorId] AS [Ancestor_AccessRules_CreatorId]
        FROM [{{schema}}].[PageDirectoryClosure] AS d
        INNER JOIN [{{schema}}].[PageDirectory] AS a ON a.[PageDirectoryId] = d.[AncestorPageDirectoryId]
        LEFT JOIN [{{schema}}].[PageDirectoryPath] AS pa ON pa.[PageDirectoryId] = a.[PageDirectoryId]
        LEFT JOIN [{{schema}}].[PageDirectoryAccessRule] AS r ON r.[PageDirectoryId] = a.[PageDirectoryId]
        WHERE d.[DescendantPageDirectoryId] = #{PageDirectoryId}
          AND d.[AncestorPageDirectoryId] != d.[DescendantPageDirectoryId]
          AND EXISTS (
              SELECT 1
              FROM [{{schema}}].[PageDirectoryAccessRule] AS e
              WHERE e.[PageDirectoryId] = d.[AncestorPageDirectoryId])
        ORDER BY d.[Distance] DESC, d.[AncestorPageDirectoryId], d.[DescendantPageDirectoryId], r.[PageDirectoryAccessRuleId]
    </select>
</mapper>
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdQueryMapInheritedRulesMapper.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageDirectoryAccessDetailsByPageDirectoryIdQueryMapInheritedRulesMapper {

    List<PageDirectoryClosure> getPageDirectoryAccessDetailsByPageDirectoryIdQueryMapInheritedRules(@Param("PageDirectoryId") int PageDirectoryId);
}
```

FILE: GetPageDirectoryEntityMicroSummariesByIdRangeQueryMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.GetPageDirectoryEntityMicroSummariesByIdRangeQueryMapper">
    <select id="getPageDirectoryEntityMicroSummariesByIdRangeQuery" resultType="map">
        SELECT
            d.[PageDirectoryId] AS [RootEntityId],
            COALESCE(d.[Name], d.[UrlPath]) AS [RootEntityTitle],
            #{Name} AS [EntityDefinitionName],
            #{EntityDefinitionCode} AS [EntityDefinitionCode]
        FROM [{{schema}}].[PageDirectory] AS d
        WHERE d.[PageDirectoryId] IN (NULL<foreach collection="PageDirectoryIds" item="item" open=", " separator=", ">#{item}</foreach>)
    </select>
</mapper>
```

FILE: GetPageDirectoryEntityMicroSummariesByIdRangeQueryMapper.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface GetPageDirectoryEntityMicroSummariesByIdRangeQueryMapper {

    List<Map<String, Object>> getPageDirectoryEntityMicroSummariesByIdRangeQuery(@Param("PageDirectoryIds") List<Integer> PageDirectoryIds, @Param("Name") String Name, @Param("EntityDefinitionCode") String EntityDefinitionCode);
}
```

FILE: GetPageDirectoryTreeQueryMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.GetPageDirectoryTreeQueryMapper">
    <select id="getPageDirectoryTreeQuery" resultType="map">
        SELECT
            c.[UserId] AS [Creator.UserId],
            c.[FirstName] AS [Creator.FirstName],
            c.[LastName] AS [Creator.LastName],
            c.[DisplayName] AS [Creator.DisplayName],
            c.[Email] AS [Creator.Email],
            c.[UniqueEmail] AS [Creator.UniqueEmail],
            c.[Username] AS [Creator.Username],
            c.[UniqueUsername] AS [Creator.UniqueUsername],
            c.[EmailDomainId] AS [Creator.EmailDomainId],
            c.[Password] AS [Creator.Password],
            c.[PasswordHashVersion] AS [Creator.PasswordHashVersion],
            c.[SecurityStamp] AS [Creator.SecurityStamp],
            c.[DeletedDate] AS [Creator.DeletedDate],
            c.[DeactivatedDate] AS [Creator.DeactivatedDate],
            c.[LastPasswordChangeDate] AS [Creator.LastPasswordChangeDate],
            c.[LastSignInDate] AS [Creator.LastSignInDate],
            c.[PreviousSignInDate] AS [Creator.PreviousSignInDate],
            c.[RequirePasswordChange] AS [Creator.RequirePasswordChange],
            c.[RoleId] AS [Creator.RoleId],
            c.[UserAreaCode] AS [Creator.UserAreaCode],
            c.[IsSystemAccount] AS [Creator.IsSystemAccount],
            c.[AccountVerifiedDate] AS [Creator.AccountVerifiedDate],
            c.[CreateDate] AS [Creator.CreateDate],
            c.[CreatorId] AS [Creator.CreatorId],
            d.[PageDirectoryId] AS [PageDirectory.PageDirectoryId],
            d.[ParentPageDirectoryId] AS [PageDirectory.ParentPageDirectoryId],
            d.[Name] AS [PageDirectory.Name],
            d.[UrlPath] AS [PageDirectory.UrlPath],
            d.[AccessRuleViolationActionId] AS [PageDirectory.AccessRuleViolationActionId],
            d.[UserAreaCodeForSignInRedirect] AS [PageDirectory.UserAreaCodeForSignInRedirect],
            d.[CreateDate] AS [PageDirectory.CreateDate],
            d.[CreatorId] AS [PageDirectory.CreatorId],
            (SELECT COUNT(*)
             FROM [{{schema}}].[Page] AS p
             WHERE p.[PageDirectoryId] = d.[PageDirectoryId]) AS [NumPages]
        FROM [{{schema}}].[PageDirectory] AS d
        INNER JOIN [{{schema}}].[User] AS c ON c.[UserId] = d.[CreatorId]
    </select>
</mapper>
```

FILE: GetPageDirectoryTreeQueryMapper.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.List;
import java.util.Map;

public interface GetPageDirectoryTreeQueryMapper {

    List<Map<String, Object>> getPageDirectoryTreeQuery();
}
```

FILE: GetPageRegionDetailsByPageVersionIdQueryGetPageVersionBlocksMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.GetPageRegionDetailsByPageVersionIdQueryGetPageVersionBlocksMapper">
    <select id="getPageRegionDetailsByPageVersionIdQueryGetPageVersionBlocks" resultType="Cofoundry.Domain.Data.PageVersionBlock">
        SELECT
            b.[PageVersionBlockId], b.[PageVersionId], b.[PageTemplateRegionId], b.[PageBlockTypeId], b.[SerializedData],
            b.[Ordering], b.[PageBlockTypeTemplateId], b.[CreateDate], b.[CreatorId], b.[UpdateDate]
        FROM [{{schema}}].[PageVersionBlock] AS b
        INNER JOIN [{{schema}}].[PageBlockType] AS t ON t.[PageBlockTypeId] = b.[PageBlockTypeId]
        WHERE t.[IsArchived] = 0
          AND b.[PageVersionId] = #{PageVersionId}
    </select>
</mapper>
```

FILE: GetPageRegionDetailsByPageVersionIdQueryGetPageVersionBlocksMapper.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageRegionDetailsByPageVersionIdQueryGetPageVersionBlocksMapper {

    List<PageVersionBlock> getPageRegionDetailsByPageVersionIdQueryGetPageVersionBlocks(@Param("PageVersionId") int PageVersionId);
}
```

FILE: GetPageRenderDetailsByIdQueryQueryPageMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.GetPageRenderDetailsByIdQueryQueryPageMapper">
    <resultMap id="pageVersionResultMap" type="Cofoundry.Domain.Data.PageVersion" autoMapping="true">
        <id property="pageVersionId" column="PageVersionId"/>
        <association property="pageTemplate" javaType="Cofoundry.Domain.Data.PageTemplate" columnPrefix="PageTemplate_" autoMapping="true">
            <id property="pageTemplateId" column="PageTemplateId"/>
            <collection property="pageTemplateRegions" ofType="Cofoundry.Domain.Data.PageTemplateRegion" columnPrefix="PageTemplateRegions_" autoMapping="true">
                <id property="pageTemplateRegionId" column="PageTemplateRegionId"/>
            </collection>
        </association>
    </resultMap>

    <select id="getPageRenderDetailsByIdQueryQueryPage" resultType="Cofoundry.Domain.Data.PageVersion" resultMap="pageVersionResultMap">
        SELECT
            v.[PageVersionId], v.[PageId], v.[PageTemplateId], v.[DisplayVersion], v.[Title], v.[MetaDescription],
            v.[WorkFlowStatusId], v.[ExcludeFromSitemap], v.[OpenGraphTitle], v.[OpenGraphDescription],
            v.[OpenGraphImageId], v.[CreateDate], v.[CreatorId],
            p.[PageId] AS [Page.PageId],
            p.[PageDirectoryId] AS [Page.PageDirectoryId],
            p.[LocaleId] AS [Page.LocaleId],
            p.[UrlPath] AS [Page.UrlPath],
            p.[PageTypeId] AS [Page.PageTypeId],
            p.[CustomEntityDefinitionCode] AS [Page.CustomEntityDefinitionCode],
            p.[PublishStatusCode] AS [Page.PublishStatusCode],
            p.[PublishDate] AS [Page.PublishDate],
            p.[LastPublishDate] AS [Page.LastPublishDate],
            p.[AccessRuleViolationActionId] AS [Page.AccessRuleViolationActionId],
            p.[UserAreaCodeForSignInRedirect] AS [Page.UserAreaCodeForSignInRedirect],
            p.[CreateDate] AS [Page.CreateDate],
            p.[CreatorId] AS [Page.CreatorId],
            i.[ImageAssetId] AS [OpenGraphImageAsset.ImageAssetId],
            i.[FileName] AS [OpenGraphImageAsset.FileName],
            i.[FileNameOnDisk] AS [OpenGraphImageAsset.FileNameOnDisk],
            i.[FileExtension] AS [OpenGraphImageAsset.FileExtension],
            i.[VerificationToken] AS [OpenGraphImageAsset.VerificationToken],
            i.[WidthInPixels] AS [OpenGraphImageAsset.WidthInPixels],
            i.[HeightInPixels] AS [OpenGraphImageAsset.HeightInPixels],
            i.[ImageCropAnchorLocationId] AS [OpenGraphImageAsset.DefaultAnchorLocation],
            i.[Title] AS [OpenGraphImageAsset.Title],
            i.[FileSizeInBytes] AS [OpenGraphImageAsset.FileSizeInBytes],
            i.[FileUpdateDate] AS [OpenGraphImageAsset.FileUpdateDate],
            i.[CreateDate] AS [OpenGraphImageAsset.CreateDate],
            i.[CreatorId] AS [OpenGraphImageAsset.CreatorId],
            i.[UpdateDate] AS [OpenGraphImageAsset.UpdateDate],
            i.[UpdaterId] AS [OpenGraphImageAsset.UpdaterId],
            t.[PageTemplateId] AS [PageTemplate_PageTemplateId],
            t.[PageTypeId] AS [PageTemplate_PageTypeId],
            t.[FileName] AS [PageTemplate_FileName],
            t.[FullPath] AS [PageTemplate_FullPath],
            t.[Name] AS [PageTemplate_Name],
            t.[Description] AS [PageTemplate_Description],
            t.[CustomEntityDefinitionCode] AS [PageTemplate_CustomEntityDefinitionCode],
            t.[CustomEntityModelType] AS [PageTemplate_CustomEntityModelType],
            t.[IsArchived] AS [PageTemplate_IsArchived],
            t.[CreateDate] AS [PageTemplate_CreateDate],
            t.[UpdateDate] AS [PageTemplate_UpdateDate],
            r.[PageTemplateRegionId] AS [PageTemplate_PageTemplateRegions_PageTemplateRegionId],
            r.[PageTemplateId] AS [PageTemplate_PageTemplateRegions_PageTemplateId],
            r.[Name] AS [PageTemplate_PageTemplateRegions_Name],
            r.[IsCustomEntityRegion] AS [PageTemplate_PageTemplateRegions_IsCustomEntityRegion],
            r.[CreateDate] AS [PageTemplate_PageTemplateRegions_CreateDate],
            r.[UpdateDate] AS [PageTemplate_PageTemplateRegions_UpdateDate]
        FROM [{{schema}}].[PageVersion] AS v
        INNER JOIN [{{schema}}].[PageTemplate] AS t ON t.[PageTemplateId] = v.[PageTemplateId]
        INNER JOIN [{{schema}}].[Page] AS p ON p.[PageId] = v.[PageId]
        LEFT JOIN [{{schema}}].[ImageAsset] AS i ON i.[ImageAssetId] = v.[OpenGraphImageId]
        LEFT JOIN [{{schema}}].[PageTemplateRegion] AS r ON r.[PageTemplateId] = t.[PageTemplateId]
        WHERE t.[IsArchived] = 0
          AND v.[PageId] = #{PageId}
          AND v.[PageVersionId] = #{pageVersionId}
        ORDER BY v.[PageVersionId], r.[PageTemplateRegionId]
    </select>
</mapper>
```

FILE: GetPageRenderDetailsByIdQueryQueryPageMapper.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageRenderDetailsByIdQueryQueryPageMapper {

    List<PageVersion> getPageRenderDetailsByIdQueryQueryPage(@Param("PageId") int PageId, @Param("pageVersionId") int pageVersionId);
}
```

FILE: GetPageRenderDetailsByIdQueryGetPageBlocksMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.GetPageRenderDetailsByIdQueryGetPageBlocksMapper">
    <select id="getPageRenderDetailsByIdQueryGetPageBlocks" resultType="Cofoundry.Domain.Data.PageVersionBlock">
        SELECT
            b.[PageVersionBlockId], b.[PageVersionId], b.[PageTemplateRegionId], b.[PageBlockTypeId], b.[SerializedData],
            b.[Ordering], b.[PageBlockTypeTemplateId], b.[CreateDate], b.[CreatorId], b.[UpdateDate]
        FROM [{{schema}}].[PageVersionBlock] AS b
        INNER JOIN [{{schema}}].[PageBlockType] AS t ON t.[PageBlockTypeId] = b.[PageBlockTypeId]
        WHERE t.[IsArchived] = 0
          AND b.[PageVersionId] = #{PageVersionId}
    </select>
</mapper>
```

FILE: GetPageRenderDetailsByIdQueryGetPageBlocksMapper.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageRenderDetailsByIdQueryGetPageBlocksMapper {

    List<PageVersionBlock> getPageRenderDetailsByIdQueryGetPageBlocks(@Param("PageVersionId") int PageVersionId);
}
```

FILE: GetPageRenderDetailsByIdRangeQueryGetPageBlocksMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.GetPageRenderDetailsByIdRangeQueryGetPageBlocksMapper">
    <select id="getPageRenderDetailsByIdRangeQueryGetPageBlocks" resultType="Cofoundry.Domain.Data.PageVersionBlock">
        SELECT
            b.[PageVersionBlockId], b.[PageVersionId], b.[PageTemplateRegionId], b.[PageBlockTypeId], b.[SerializedData],
            b.[Ordering], b.[PageBlockTypeTemplateId], b.[CreateDate], b.[CreatorId], b.[UpdateDate]
        FROM [{{schema}}].[PageVersionBlock] AS b
        INNER JOIN [{{schema}}].[PageBlockType] AS t ON t.[PageBlockTypeId] = b.[PageBlockTypeId]
        WHERE t.[IsArchived] = 0
          AND b.[PageVersionId] IN (NULL<foreach collection="versionIds" item="item" open=", " separator=", ">#{item}</foreach>)
    </select>
</mapper>
```

FILE: GetPageRenderDetailsByIdRangeQueryGetPageBlocksMapper.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageRenderDetailsByIdRangeQueryGetPageBlocksMapper {

    List<PageVersionBlock> getPageRenderDetailsByIdRangeQueryGetPageBlocks(@Param("versionIds") List<Integer> versionIds);
}
```

FILE: GetPageRenderSummaryByIdQueryMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.GetPageRenderSummaryByIdQueryMapper">
    <select id="getPageRenderSummaryByIdQuery" resultType="Cofoundry.Domain.Data.PageVersion">
        SELECT TOP(1)
            v.[PageVersionId], v.[PageId], v.[PageTemplateId], v.[DisplayVersion], v.[Title], v.[MetaDescription],
            v.[WorkFlowStatusId], v.[ExcludeFromSitemap], v.[OpenGraphTitle], v.[OpenGraphDescription],
            v.[OpenGraphImageId], v.[CreateDate], v.[CreatorId],
            i.[ImageAssetId] AS [OpenGraphImageAsset.ImageAssetId],
            i.[FileName] AS [OpenGraphImageAsset.FileName],
            i.[FileNameOnDisk] AS [OpenGraphImageAsset.FileNameOnDisk],
            i.[FileExtension] AS [OpenGraphImageAsset.FileExtension],
            i.[VerificationToken] AS [OpenGraphImageAsset.VerificationToken],
            i.[WidthInPixels] AS [OpenGraphImageAsset.WidthInPixels],
            i.[HeightInPixels] AS [OpenGraphImageAsset.HeightInPixels],
            i.[ImageCropAnchorLocationId] AS [OpenGraphImageAsset.DefaultAnchorLocation],
            i.[Title] AS [OpenGraphImageAsset.Title],
            i.[FileSizeInBytes] AS [OpenGraphImageAsset.FileSizeInBytes],
            i.[FileUpdateDate] AS [OpenGraphImageAsset.FileUpdateDate],
            i.[CreateDate] AS [OpenGraphImageAsset.CreateDate],
            i.[CreatorId] AS [OpenGraphImageAsset.CreatorId],
            i.[UpdateDate] AS [OpenGraphImageAsset.UpdateDate],
            i.[UpdaterId] AS [OpenGraphImageAsset.UpdaterId]
        FROM [{{schema}}].[PageVersion] AS v
        INNER JOIN [{{schema}}].[PageTemplate] AS t ON t.[PageTemplateId] = v.[PageTemplateId]
        LEFT JOIN [{{schema}}].[ImageAsset] AS i ON i.[ImageAssetId] = v.[OpenGraphImageId]
        WHERE t.[IsArchived] = 0
          AND v.[PageId] = #{PageId}
          AND v.[PageVersionId] = #{pageVersionId}
    </select>
</mapper>
```

FILE: GetPageRenderSummaryByIdQueryMapper.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageRenderSummaryByIdQueryMapper {

    List<PageVersion> getPageRenderSummaryByIdQuery(@Param("PageId") int PageId, @Param("pageVersionId") int pageVersionId);
}
```

FILE: GetPageRouteLookupQueryGetPagesMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.GetPageRouteLookupQueryGetPagesMapper">
    <resultMap id="pageResultMap" type="Cofoundry.Domain.Data.Page" autoMapping="true">
        <id property="pageId" column="PageId"/>
        <collection property="accessRules" ofType="Cofoundry.Domain.Data.PageAccessRule" columnPrefix="AccessRules_" autoMapping="true">
            <id property="pageAccessRuleId" column="PageAccessRuleId"/>
        </collection>
    </resultMap>

    <select id="getPageRouteLookupQueryGetPages" resultType="Cofoundry.Domain.Data.Page" resultMap="pageResultMap">
        SELECT
            p.[PageId], p.[PageDirectoryId], p.[LocaleId], p.[UrlPath], p.[PageTypeId], p.[CustomEntityDefinitionCode],
            p.[PublishStatusCode], p.[PublishDate], p.[LastPublishDate], p.[AccessRuleViolationActionId],
            p.[UserAreaCodeForSignInRedirect], p.[CreateDate], p.[CreatorId],
            r.[PageAccessRuleId] AS [AccessRules_PageAccessRuleId],
            r.[PageId] AS [AccessRules_PageId],
            r.[UserAreaCode] AS [AccessRules_UserAreaCode],
            r.[RoleId] AS [AccessRules_RoleId],
            r.[CreateDate] AS [AccessRules_CreateDate],
            r.[CreatorId] AS [AccessRules_CreatorId]
        FROM [{{schema}}].[Page] AS p
        LEFT JOIN [{{schema}}].[PageAccessRule] AS r ON r.[PageId] = p.[PageId]
        ORDER BY p.[PageId], r.[PageAccessRuleId]
    </select>
</mapper>
```

FILE: GetPageRouteLookupQueryGetPagesMapper.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.List;

public interface GetPageRouteLookupQueryGetPagesMapper {

    List<Page> getPageRouteLookupQueryGetPages();
}
```

FILE: GetPageRouteLookupQueryGetPageVersionsMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.GetPageRouteLookupQueryGetPageVersionsMapper">
    <select id="getPageRouteLookupQueryGetPageVersions" resultType="map">
        SELECT
            v.[PageId] AS [PageId],
            v.[PageVersionId] AS [PageVersionId],
            v.[Title] AS [Title],
            v.[WorkFlowStatusId] AS [WorkFlowStatusId],
            v.[CreateDate] AS [CreateDate],
            v.[ExcludeFromSitemap] AS [ExcludeFromSitemap],
            v.[PageTemplateId] AS [PageTemplateId]
        FROM [{{schema}}].[PageVersion] AS v
        INNER JOIN [{{schema}}].[PageTemplate] AS t ON t.[PageTemplateId] = v.[PageTemplateId]
        WHERE t.[IsArchived] = 0
    </select>
</mapper>
```

FILE: GetPageRouteLookupQueryGetPageVersionsMapper.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.List;
import java.util.Map;

public interface GetPageRouteLookupQueryGetPageVersionsMapper {

    List<Map<String, Object>> getPageRouteLookupQueryGetPageVersions();
}
```

FILE: GetPageRouteLookupQueryGetPageTemplatesMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.GetPageRouteLookupQueryGetPageTemplatesMapper">
    <select id="getPageRouteLookupQueryGetPageTemplates" resultType="map">
        SELECT
            t.[PageTemplateId] AS [PageTemplateId],
            CAST(CASE WHEN EXISTS (
                SELECT 1
                FROM [{{schema}}].[PageTemplateRegion] AS r
                WHERE r.[PageTemplateId] = t.[PageTemplateId] AND r.[IsCustomEntityRegion] = 0
            ) THEN 1 ELSE 0 END AS bit) AS [HasPageRegions],
            CAST(CASE WHEN EXISTS (
                SELECT 1
                FROM [{{schema}}].[PageTemplateRegion] AS r
                WHERE r.[PageTemplateId] = t.[PageTemplateId] AND r.[IsCustomEntityRegion] = 1
            ) THEN 1 ELSE 0 END AS bit) AS [HasCustomEntityRegions]
        FROM [{{schema}}].[PageTemplate] AS t
        WHERE t.[IsArchived] = 0
    </select>
</mapper>
```

FILE: GetPageRouteLookupQueryGetPageTemplatesMapper.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.List;
import java.util.Map;

public interface GetPageRouteLookupQueryGetPageTemplatesMapper {

    List<Map<String, Object>> getPageRouteLookupQueryGetPageTemplates();
}
```

FILE: GetPageRouteLookupQueryGetAccessRulesMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.GetPageRouteLookupQueryGetAccessRulesMapper">
    <select id="getPageRouteLookupQueryGetAccessRules" resultType="Cofoundry.Domain.Data.PageAccessRule">
        SELECT r.[PageAccessRuleId], r.[PageId], r.[UserAreaCode], r.[RoleId], r.[CreateDate], r.[CreatorId]
        FROM [{{schema}}].[PageAccessRule] AS r
        ORDER BY r.[UserAreaCode], r.[RoleId]
    </select>
</mapper>
```

FILE: GetPageRouteLookupQueryGetAccessRulesMapper.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.List;

public interface GetPageRouteLookupQueryGetAccessRulesMapper {

    List<PageAccessRule> getPageRouteLookupQueryGetAccessRules();
}
```

FILE: GetPageSummariesByIdRangeQueryMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.GetPageSummariesByIdRangeQueryMapper">
    <select id="getPageSummariesByIdRangeQuery" resultType="Cofoundry.Domain.Data.Page">
        SELECT
            p.[PageId], p.[PageDirectoryId], p.[LocaleId], p.[UrlPath], p.[PageTypeId], p.[CustomEntityDefinitionCode],
            p.[PublishStatusCode], p.[PublishDate], p.[LastPublishDate], p.[AccessRuleViolationActionId],
            p.[UserAreaCodeForSignInRedirect], p.[CreateDate], p.[CreatorId],
            c.[UserId] AS [Creator.UserId],
            c.[FirstName] AS [Creator.FirstName],
            c.[LastName] AS [Creator.LastName],
            c.[DisplayName] AS [Creator.DisplayName],
            c.[Email] AS [Creator.Email],
            c.[UniqueEmail] AS [Creator.UniqueEmail],
            c.[Username] AS [Creator.Username],
            c.[UniqueUsername] AS [Creator.UniqueUsername],
            c.[EmailDomainId] AS [Creator.EmailDomainId],
            c.[Password] AS [Creator.Password],
            c.[PasswordHashVersion] AS [Creator.PasswordHashVersion],
            c.[SecurityStamp] AS [Creator.SecurityStamp],
            c.[DeletedDate] AS [Creator.DeletedDate],
            c.[DeactivatedDate] AS [Creator.DeactivatedDate],
            c.[LastPasswordChangeDate] AS [Creator.LastPasswordChangeDate],
            c.[LastSignInDate] AS [Creator.LastSignInDate],
            c.[PreviousSignInDate] AS [Creator.PreviousSignInDate],
            c.[RequirePasswordChange] AS [Creator.RequirePasswordChange],
            c.[RoleId] AS [Creator.RoleId],
            c.[UserAreaCode] AS [Creator.UserAreaCode],
            c.[IsSystemAccount] AS [Creator.IsSystemAccount],
            c.[AccountVerifiedDate] AS [Creator.AccountVerifiedDate],
            c.[CreateDate] AS [Creator.CreateDate],
            c.[CreatorId] AS [Creator.CreatorId]
        FROM [{{schema}}].[PagePublishStatusQuery] AS q
        INNER JOIN [{{schema}}].[PageVersion] AS v ON v.[PageVersionId] = q.[PageVersionId]
        INNER JOIN [{{schema}}].[PageTemplate] AS t ON t.[PageTemplateId] = v.[PageTemplateId]
        INNER JOIN [{{schema}}].[Page] AS p ON p.[PageId] = q.[PageId]
        INNER JOIN [{{schema}}].[User] AS c ON c.[UserId] = p.[CreatorId]
        WHERE q.[PublishStatusQueryId] = #{publishStatusQueryId}
          AND t.[IsArchived] = 0
          AND q.[PageId] IN (NULL<foreach collection="PageIds" item="item" open=", " separator=", ">#{item}</foreach>)
    </select>
</mapper>
```

FILE: GetPageSummariesByIdRangeQueryMapper.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageSummariesByIdRangeQueryMapper {

    List<Page> getPageSummariesByIdRangeQuery(@Param("publishStatusQueryId") short publishStatusQueryId, @Param("PageIds") List<Integer> PageIds);
}
```

FILE: GetPageTemplateDetailsByIdQueryMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.GetPageTemplateDetailsByIdQueryMapper">
    <resultMap id="pageTemplateResultMap" type="Cofoundry.Domain.Data.PageTemplate" autoMapping="true">
        <id property="pageTemplateId" column="PageTemplateId"/>
        <collection property="pageTemplateRegions" ofType="Cofoundry.Domain.Data.PageTemplateRegion" columnPrefix="PageTemplateRegions_" autoMapping="true">
            <id property="pageTemplateRegionId" column="PageTemplateRegionId"/>
        </collection>
    </resultMap>

    <select id="getPageTemplateDetailsByIdQuery" resultType="Cofoundry.Domain.Data.PageTemplate" resultMap="pageTemplateResultMap">
        SELECT
            t.[PageTemplateId], t.[PageTypeId], t.[FileName], t.[FullPath], t.[Name], t.[Description],
            t.[CustomEntityDefinitionCode], t.[CustomEntityModelType], t.[IsArchived], t.[CreateDate], t.[UpdateDate],
            r.[PageTemplateRegionId] AS [PageTemplateRegions_PageTemplateRegionId],
            r.[PageTemplateId] AS [PageTemplateRegions_PageTemplateId],
            r.[Name] AS [PageTemplateRegions_Name],
            r.[IsCustomEntityRegion] AS [PageTemplateRegions_IsCustomEntityRegion],
            r.[CreateDate] AS [PageTemplateRegions_CreateDate],
            r.[UpdateDate] AS [PageTemplateRegions_UpdateDate]
        FROM [{{schema}}].[PageTemplate] AS t
        LEFT JOIN [{{schema}}].[PageTemplateRegion] AS r ON r.[PageTemplateId] = t.[PageTemplateId]
        WHERE t.[PageTemplateId] = #{PageTemplateId}
        ORDER BY t.[PageTemplateId], r.[PageTemplateRegionId]
    </select>
</mapper>
```

FILE: GetPageTemplateDetailsByIdQueryMapper.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageTemplateDetailsByIdQueryMapper {

    List<PageTemplate> getPageTemplateDetailsByIdQuery(@Param("PageTemplateId") int PageTemplateId);
}
```

FILE: GetPageVersionBlockEntityMicroSummariesByIdRangeQueryMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.GetPageVersionBlockEntityMicroSummariesByIdRangeQueryMapper">
    <select id="getPageVersionBlockEntityMicroSummariesByIdRangeQuery" resultType="map">
        SELECT
            b.[PageVersionBlockId] AS [ChildEntityId],
            v.[PageId] AS [RootEntityId],
            v.[Title] AS [RootEntityTitle],
            #{EntityDefinitionCode} AS [EntityDefinitionCode],
            #{Name} AS [EntityDefinitionName],
            CAST(CASE WHEN EXISTS (
                SELECT 1
                FROM [{{schema}}].[PagePublishStatusQuery] AS q
                WHERE q.[PageVersionId] = v.[PageVersionId]
            ) THEN 0 ELSE 1 END AS bit) AS [IsPreviousVersion]
        FROM [{{schema}}].[PageVersionBlock] AS b
        INNER JOIN [{{schema}}].[PageBlockType] AS t ON t.[PageBlockTypeId] = b.[PageBlockTypeId]
        INNER JOIN [{{schema}}].[PageVersion] AS v ON v.[PageVersionId] = b.[PageVersionId]
        WHERE t.[IsArchived] = 0
          AND b.[PageVersionBlockId] IN (NULL<foreach collection="PageVersionBlockIds" item="item" open=", " separator=", ">#{item}</foreach>)
    </select>
</mapper>
```

FILE: GetPageVersionBlockEntityMicroSummariesByIdRangeQueryMapper.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface GetPageVersionBlockEntityMicroSummariesByIdRangeQueryMapper {

    List<Map<String, Object>> getPageVersionBlockEntityMicroSummariesByIdRangeQuery(@Param("PageVersionBlockIds") List<Integer> PageVersionBlockIds, @Param("EntityDefinitionCode") String EntityDefinitionCode, @Param("Name") String Name);
}
```

FILE: GetPageVersionBlockRenderDetailsByIdQueryQueryBlockMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.GetPageVersionBlockRenderDetailsByIdQueryQueryBlockMapper">
    <select id="getPageVersionBlockRenderDetailsByIdQueryQueryBlock" resultType="map">
        SELECT TOP(2)
            b.[PageVersionBlockId] AS [PageBlock.PageVersionBlockId],
            b.[PageVersionId] AS [PageBlock.PageVersionId],
            b.[PageTemplateRegionId] AS [PageBlock.PageTemplateRegionId],
            b.[PageBlockTypeId] AS [PageBlock.PageBlockTypeId],
            b.[SerializedData] AS [PageBlock.SerializedData],
            b.[Ordering] AS [PageBlock.Ordering],
            b.[PageBlockTypeTemplateId] AS [PageBlock.PageBlockTypeTemplateId],
            b.[CreateDate] AS [PageBlock.CreateDate],
            b.[CreatorId] AS [PageBlock.CreatorId],
            b.[UpdateDate] AS [PageBlock.UpdateDate],
            t.[FileName] AS [BlockTypeFileName]
        FROM [{{schema}}].[PageVersionBlock] AS b
        INNER JOIN [{{schema}}].[PageBlockType] AS t ON t.[PageBlockTypeId] = b.[PageBlockTypeId]
        WHERE t.[IsArchived] = 0
          AND b.[PageVersionBlockId] = #{pageVersionBlockId}
    </select>
</mapper>
```

FILE: GetPageVersionBlockRenderDetailsByIdQueryQueryBlockMapper.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface GetPageVersionBlockRenderDetailsByIdQueryQueryBlockMapper {

    List<Map<String, Object>> getPageVersionBlockRenderDetailsByIdQueryQueryBlock(@Param("pageVersionBlockId") int pageVersionBlockId);
}
```

FILE: GetPageVersionBlockRenderDetailsByIdQueryGetOrderedBlockIdsMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.GetPageVersionBlockRenderDetailsByIdQueryGetOrderedBlockIdsMapper">
    <select id="getPageVersionBlockRenderDetailsByIdQueryGetOrderedBlockIds" resultType="map">
        SELECT b.[PageVersionBlockId] AS [PageVersionBlockId]
        FROM [{{schema}}].[PageVersionBlock] AS b
        INNER JOIN [{{schema}}].[PageBlockType] AS t ON t.[PageBlockTypeId] = b.[PageBlockTypeId]
        WHERE t.[IsArchived] = 0
          AND b.[PageVersionId] = #{PageVersionId}
          AND b.[PageTemplateRegionId] = #{PageTemplateRegionId}
        ORDER BY b.[Ordering]
    </select>
</mapper>
```

FILE: GetPageVersionBlockRenderDetailsByIdQueryGetOrderedBlockIdsMapper.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface GetPageVersionBlockRenderDetailsByIdQueryGetOrderedBlockIdsMapper {

    List<Map<String, Object>> getPageVersionBlockRenderDetailsByIdQueryGetOrderedBlockIds(@Param("PageVersionId") int PageVersionId, @Param("PageTemplateRegionId") int PageTemplateRegionId);
}
```

FILE: GetPageVersionEntityMicroSummariesByIdRangeQueryMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.GetPageVersionEntityMicroSummariesByIdRangeQueryMapper">
    <select id="getPageVersionEntityMicroSummariesByIdRangeQuery" resultType="map">
        SELECT
            v.[PageVersionId] AS [ChildEntityId],
            v.[PageId] AS [RootEntityId],
            v.[Title] AS [RootEntityTitle],
            #{EntityDefinitionCode} AS [EntityDefinitionCode],
            #{Name} AS [EntityDefinitionName],
            CAST(CASE WHEN EXISTS (
                SELECT 1
                FROM [{{schema}}].[PagePublishStatusQuery] AS q
                WHERE q.[PageVersionId] = v.[PageVersionId]
            ) THEN 0 ELSE 1 END AS bit) AS [IsPreviousVersion]
        FROM [{{schema}}].[PageVersion] AS v
        WHERE v.[PageVersionId] IN (NULL<foreach collection="PageVersionIds" item="item" open=", " separator=", ">#{item}</foreach>)
    </select>
</mapper>
```

FILE: GetPageVersionEntityMicroSummariesByIdRangeQueryMapper.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface GetPageVersionEntityMicroSummariesByIdRangeQueryMapper {

    List<Map<String, Object>> getPageVersionEntityMicroSummariesByIdRangeQuery(@Param("PageVersionIds") List<Integer> PageVersionIds, @Param("EntityDefinitionCode") String EntityDefinitionCode, @Param("Name") String Name);
}
```

FILE: GetPageVersionSummariesByPageIdQueryMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.GetPageVersionSummariesByPageIdQueryMapper">
    <select id="getPageVersionSummariesByPageIdQuery" resultType="Cofoundry.Domain.Data.PageVersion">
        SELECT
            v.[PageVersionId], v.[PageId], v.[PageTemplateId], v.[DisplayVersion], v.[Title], v.[MetaDescription],
            v.[WorkFlowStatusId], v.[ExcludeFromSitemap], v.[OpenGraphTitle], v.[OpenGraphDescription],
            v.[OpenGraphImageId], v.[CreateDate], v.[CreatorId],
            c.[UserId] AS [Creator.UserId],
            c.[FirstName] AS [Creator.FirstName],
            c.[LastName] AS [Creator.LastName],
            c.[DisplayName] AS [Creator.DisplayName],
            c.[Email] AS [Creator.Email],
            c.[UniqueEmail] AS [Creator.UniqueEmail],
            c.[Username] AS [Creator.Username],
            c.[UniqueUsername] AS [Creator.UniqueUsername],
            c.[EmailDomainId] AS [Creator.EmailDomainId],
            c.[Password] AS [Creator.Password],
            c.[PasswordHashVersion] AS [Creator.PasswordHashVersion],
            c.[SecurityStamp] AS [Creator.SecurityStamp],
            c.[DeletedDate] AS [Creator.DeletedDate],
            c.[DeactivatedDate] AS [Creator.DeactivatedDate],
            c.[LastPasswordChangeDate] AS [Creator.LastPasswordChangeDate],
            c.[LastSignInDate] AS [Creator.LastSignInDate],
            c.[PreviousSignInDate] AS [Creator.PreviousSignInDate],
            c.[RequirePasswordChange] AS [Creator.RequirePasswordChange],
            c.[RoleId] AS [Creator.RoleId],
            c.[UserAreaCode] AS [Creator.UserAreaCode],
            c.[IsSystemAccount] AS [Creator.IsSystemAccount],
            c.[AccountVerifiedDate] AS [Creator.AccountVerifiedDate],
            c.[CreateDate] AS [Creator.CreateDate],
            c.[CreatorId] AS [Creator.CreatorId],
            t.[PageTemplateId] AS [PageTemplate.PageTemplateId],
            t.[PageTypeId] AS [PageTemplate.PageTypeId],
            t.[FileName] AS [PageTemplate.FileName],
            t.[FullPath] AS [PageTemplate.FullPath],
            t.[Name] AS [PageTemplate.Name],
            t.[Description] AS [PageTemplate.Description],
            t.[CustomEntityDefinitionCode] AS [PageTemplate.CustomEntityDefinitionCode],
            t.[CustomEntityModelType] AS [PageTemplate.CustomEntityModelType],
            t.[IsArchived] AS [PageTemplate.IsArchived],
            t.[CreateDate] AS [PageTemplate.CreateDate],
            t.[UpdateDate] AS [PageTemplate.UpdateDate],
            i.[ImageAssetId] AS [OpenGraphImageAsset.ImageAssetId],
            i.[FileName] AS [OpenGraphImageAsset.FileName],
            i.[FileNameOnDisk] AS [OpenGraphImageAsset.FileNameOnDisk],
            i.[FileExtension] AS [OpenGraphImageAsset.FileExtension],
            i.[VerificationToken] AS [OpenGraphImageAsset.VerificationToken],
            i.[WidthInPixels] AS [OpenGraphImageAsset.WidthInPixels],
            i.[HeightInPixels] AS [OpenGraphImageAsset.HeightInPixels],
            i.[ImageCropAnchorLocationId] AS [OpenGraphImageAsset.DefaultAnchorLocation],
            i.[Title] AS [OpenGraphImageAsset.Title],
            i.[FileSizeInBytes] AS [OpenGraphImageAsset.FileSizeInBytes],
            i.[FileUpdateDate] AS [OpenGraphImageAsset.FileUpdateDate],
            i.[CreateDate] AS [OpenGraphImageAsset.CreateDate],
            i.[CreatorId] AS [OpenGraphImageAsset.CreatorId],
            i.[UpdateDate] AS [OpenGraphImageAsset.UpdateDate],
            i.[UpdaterId] AS [OpenGraphImageAsset.UpdaterId]
        FROM [{{schema}}].[PageVersion] AS v
        INNER JOIN [{{schema}}].[PageTemplate] AS t ON t.[PageTemplateId] = v.[PageTemplateId]
        INNER JOIN [{{schema}}].[User] AS c ON c.[UserId] = v.[CreatorId]
        LEFT JOIN [{{schema}}].[ImageAsset] AS i ON i.[ImageAssetId] = v.[OpenGraphImageId]
        WHERE t.[IsArchived] = 0
          AND v.[PageId] = #{id}
        ORDER BY
            CASE WHEN v.[WorkFlowStatusId] = 1 THEN 1 ELSE 0 END DESC,
            v.[CreateDate] DESC
    </select>
</mapper>
```

FILE: GetPageVersionSummariesByPageIdQueryMapper.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageVersionSummariesByPageIdQueryMapper {

    List<PageVersion> getPageVersionSummariesByPageIdQuery(@Param("id") int id);
}
```

FILE: GetRoleDetailsByRoleCodeQueryMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.GetRoleDetailsByRoleCodeQueryMapper">
    <select id="getRoleDetailsByRoleCodeQuery" resultType="Cofoundry.Domain.Data.Role">
        SELECT r.[RoleId], r.[Title], r.[RoleCode], r.[UserAreaCode]
        FROM [{{schema}}].[Role] AS r
        WHERE r.[RoleCode] IS NOT NULL
    </select>
</mapper>
```

FILE: GetRoleDetailsByRoleCodeQueryMapper.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.List;

public interface GetRoleDetailsByRoleCodeQueryMapper {

    List<Role> getRoleDetailsByRoleCodeQuery();
}
```

FILE: GetUpdateCurrentUserCommandByIdQueryMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.GetUpdateCurrentUserCommandByIdQueryMapper">
    <select id="getUpdateCurrentUserCommandByIdQuery" resultType="map">
        SELECT TOP(2)
            u.[Email] AS [Email],
            u.[FirstName] AS [FirstName],
            u.[LastName] AS [LastName]
        FROM [{{schema}}].[User] AS u
        WHERE u.[IsSystemAccount] = 0
          AND u.[DeletedDate] IS NULL
          AND u.[DeactivatedDate] IS NULL
          AND u.[UserId] = #{userId}
    </select>
</mapper>
```

FILE: GetUpdateCurrentUserCommandByIdQueryMapper.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface GetUpdateCurrentUserCommandByIdQueryMapper {

    List<Map<String, Object>> getUpdateCurrentUserCommandByIdQuery(@Param("userId") int userId);
}
```

FILE: GetUpdatePageAccessRuleSetCommandByIdQueryMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.GetUpdatePageAccessRuleSetCommandByIdQueryMapper">
    <resultMap id="pageResultMap" type="Cofoundry.Domain.Data.Page" autoMapping="true">
        <id property="pageId" column="PageId"/>
        <collection property="accessRules" ofType="Cofoundry.Domain.Data.PageAccessRule" columnPrefix="AccessRules_" autoMapping="true">
            <id property="pageAccessRuleId" column="PageAccessRuleId"/>
        </collection>
    </resultMap>

    <select id="getUpdatePageAccessRuleSetCommandByIdQuery" resultType="Cofoundry.Domain.Data.Page" resultMap="pageResultMap">
        SELECT
            p.[PageId], p.[PageDirectoryId], p.[LocaleId], p.[UrlPath], p.[PageTypeId], p.[CustomEntityDefinitionCode],
            p.[PublishStatusCode], p.[PublishDate], p.[LastPublishDate], p.[AccessRuleViolationActionId],
            p.[UserAreaCodeForSignInRedirect], p.[CreateDate], p.[CreatorId],
            r.[PageAccessRuleId] AS [AccessRules_PageAccessRuleId],
            r.[PageId] AS [AccessRules_PageId],
            r.[UserAreaCode] AS [AccessRules_UserAreaCode],
            r.[RoleId] AS [AccessRules_RoleId],
            r.[CreateDate] AS [AccessRules_CreateDate],
            r.[CreatorId] AS [AccessRules_CreatorId]
        FROM [{{schema}}].[Page] AS p
        LEFT JOIN [{{schema}}].[PageAccessRule] AS r ON r.[PageId] = p.[PageId]
        WHERE p.[PageId] = #{Id}
        ORDER BY p.[PageId], r.[PageAccessRuleId]
    </select>
</mapper>
```

FILE: GetUpdatePageAccessRuleSetCommandByIdQueryMapper.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetUpdatePageAccessRuleSetCommandByIdQueryMapper {

    List<Page> getUpdatePageAccessRuleSetCommandByIdQuery(@Param("Id") int Id);
}
```

FILE: GetUpdatePageCommandByIdQueryMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.GetUpdatePageCommandByIdQueryMapper">
    <resultMap id="pageResultMap" type="Cofoundry.Domain.Data.Page" autoMapping="true">
        <id property="pageId" column="PageId"/>
        <collection property="pageTags" ofType="Cofoundry.Domain.Data.PageTag" columnPrefix="PageTags_" autoMapping="true">
            <id property="pageId" column="PageId"/>
            <id property="tagId" column="TagId"/>
        </collection>
    </resultMap>

    <select id="getUpdatePageCommandByIdQuery" resultType="Cofoundry.Domain.Data.Page" resultMap="pageResultMap">
        SELECT
            p.[PageId], p.[PageDirectoryId], p.[LocaleId], p.[UrlPath], p.[PageTypeId], p.[CustomEntityDefinitionCode],
            p.[PublishStatusCode], p.[PublishDate], p.[LastPublishDate], p.[AccessRuleViolationActionId],
            p.[UserAreaCodeForSignInRedirect], p.[CreateDate], p.[CreatorId],
            pt.[PageId] AS [PageTags_PageId],
            pt.[TagId] AS [PageTags_TagId],
            pt.[CreateDate] AS [PageTags_CreateDate],
            pt.[CreatorId] AS [PageTags_CreatorId],
            t.[TagId] AS [PageTags_Tag.TagId],
            t.[TagText] AS [PageTags_Tag.TagText],
            t.[CreateDate] AS [PageTags_Tag.CreateDate]
        FROM [{{schema}}].[Page] AS p
        LEFT JOIN [{{schema}}].[PageTag] AS pt ON pt.[PageId] = p.[PageId]
        LEFT JOIN [{{schema}}].[Tag] AS t ON t.[TagId] = pt.[TagId]
        WHERE p.[PageId] = #{Id}
        ORDER BY p.[PageId], pt.[TagId]
    </select>
</mapper>
```

FILE: GetUpdatePageCommandByIdQueryMapper.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetUpdatePageCommandByIdQueryMapper {

    List<Page> getUpdatePageCommandByIdQuery(@Param("Id") int Id);
}
```

FILE: GetUpdatePageDirectoryAccessRuleSetCommandByIdQueryMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.GetUpdatePageDirectoryAccessRuleSetCommandByIdQueryMapper">
    <resultMap id="pageDirectoryResultMap" type="Cofoundry.Domain.Data.PageDirectory" autoMapping="true">
        <id property="pageDirectoryId" column="PageDirectoryId"/>
        <collection property="accessRules" ofType="Cofoundry.Domain.Data.PageDirectoryAccessRule" columnPrefix="AccessRules_" autoMapping="true">
            <id property="pageDirectoryAccessRuleId" column="PageDirectoryAccessRuleId"/>
        </collection>
    </resultMap>

    <select id="getUpdatePageDirectoryAccessRuleSetCommandByIdQuery" resultType="Cofoundry.Domain.Data.PageDirectory" resultMap="pageDirectoryResultMap">
        SELECT
            d.[PageDirectoryId], d.[ParentPageDirectoryId], d.[Name], d.[UrlPath], d.[AccessRuleViolationActionId],
            d.[UserAreaCodeForSignInRedirect], d.[CreateDate], d.[CreatorId],
            r.[PageDirectoryAccessRuleId] AS [AccessRules_PageDirectoryAccessRuleId],
            r.[PageDirectoryId] AS [AccessRules_PageDirectoryId],
            r.[UserAreaCode] AS [AccessRules_UserAreaCode],
            r.[RoleId] AS [AccessRules_RoleId],
            r.[CreateDate] AS [AccessRules_CreateDate],
            r.[CreatorId] AS [AccessRules_CreatorId]
        FROM [{{schema}}].[PageDirectory] AS d
        LEFT JOIN [{{schema}}].[PageDirectoryAccessRule] AS r ON r.[PageDirectoryId] = d.[PageDirectoryId]
        WHERE d.[PageDirectoryId] = #{Id}
        ORDER BY d.[PageDirectoryId], r.[PageDirectoryAccessRuleId]
    </select>
</mapper>
```

FILE: GetUpdatePageDirectoryAccessRuleSetCommandByIdQueryMapper.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetUpdatePageDirectoryAccessRuleSetCommandByIdQueryMapper {

    List<PageDirectory> getUpdatePageDirectoryAccessRuleSetCommandByIdQuery(@Param("Id") int Id);
}
```

FILE: GetUpdatePageDirectoryCommandByIdQueryMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.GetUpdatePageDirectoryCommandByIdQueryMapper">
    <select id="getUpdatePageDirectoryCommandByIdQuery" resultType="Cofoundry.Domain.Data.PageDirectory">
        SELECT TOP(2)
            d.[PageDirectoryId], d.[ParentPageDirectoryId], d.[Name], d.[UrlPath], d.[AccessRuleViolationActionId],
            d.[UserAreaCodeForSignInRedirect], d.[CreateDate], d.[CreatorId]
        FROM [{{schema}}].[PageDirectory] AS d
        WHERE d.[PageDirectoryId] = #{Id}
    </select>
</mapper>
```

FILE: GetUpdatePageDirectoryCommandByIdQueryMapper.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetUpdatePageDirectoryCommandByIdQueryMapper {

    List<PageDirectory> getUpdatePageDirectoryCommandByIdQuery(@Param("Id") int Id);
}
```

FILE: GetUpdatePageDraftVersionCommandByIdQueryMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.GetUpdatePageDraftVersionCommandByIdQueryMapper">
    <select id="getUpdatePageDraftVersionCommandByIdQuery" resultType="map">
        SELECT TOP(2)
            v.[MetaDescription] AS [MetaDescription],
            v.[OpenGraphDescription] AS [OpenGraphDescription],
            v.[OpenGraphImageId] AS [OpenGraphImageId],
            v.[OpenGraphTitle] AS [OpenGraphTitle],
            v.[PageId] AS [PageId],
            ~v.[ExcludeFromSitemap] AS [ShowInSiteMap],
            v.[Title] AS [Title]
        FROM [{{schema}}].[PageVersion] AS v
        INNER JOIN [{{schema}}].[PageTemplate] AS t ON t.[PageTemplateId] = v.[PageTemplateId]
        WHERE t.[IsArchived] = 0
          AND v.[PageId] = #{Id}
          AND v.[WorkFlowStatusId] = #{draft}
    </select>
</mapper>
```

FILE: GetUpdatePageDraftVersionCommandByIdQueryMapper.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface GetUpdatePageDraftVersionCommandByIdQueryMapper {

    List<Map<String, Object>> getUpdatePageDraftVersionCommandByIdQuery(@Param("Id") int Id, @Param("draft") int draft);
}
```

FILE: GetUpdatePageVersionBlockCommandByIdQueryMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.GetUpdatePageVersionBlockCommandByIdQueryMapper">
    <select id="getUpdatePageVersionBlockCommandByIdQuery" resultType="map">
        SELECT TOP(2)
            b.[PageVersionBlockId] AS [PageBlock.PageVersionBlockId],
            b.[PageVersionId] AS [PageBlock.PageVersionId],
            b.[PageTemplateRegionId] AS [PageBlock.PageTemplateRegionId],
            b.[PageBlockTypeId] AS [PageBlock.PageBlockTypeId],
            b.[SerializedData] AS [PageBlock.SerializedData],
            b.[Ordering] AS [PageBlock.Ordering],
            b.[PageBlockTypeTemplateId] AS [PageBlock.PageBlockTypeTemplateId],
            b.[CreateDate] AS [PageBlock.CreateDate],
            b.[CreatorId] AS [PageBlock.CreatorId],
            b.[UpdateDate] AS [PageBlock.UpdateDate],
            t.[FileName] AS [BlockTypeFileName]
        FROM [{{schema}}].[PageVersionBlock] AS b
        INNER JOIN [{{schema}}].[PageBlockType] AS t ON t.[PageBlockTypeId] = b.[PageBlockTypeId]
        WHERE b.[PageVersionBlockId] = #{Id}
    </select>
</mapper>
```

FILE: GetUpdatePageVersionBlockCommandByIdQueryMapper.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface GetUpdatePageVersionBlockCommandByIdQueryMapper {

    List<Map<String, Object>> getUpdatePageVersionBlockCommandByIdQuery(@Param("Id") int Id);
}
```

FILE: GetUpdateUserCommandByIdQueryMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.GetUpdateUserCommandByIdQueryMapper">
    <select id="getUpdateUserCommandByIdQuery" resultType="Cofoundry.Domain.Data.User">
        SELECT TOP(2)
            u.[UserId], u.[FirstName], u.[LastName], u.[DisplayName], u.[Email], u.[UniqueEmail],
            u.[Username], u.[UniqueUsername], u.[EmailDomainId], u.[Password], u.[PasswordHashVersion],
            u.[SecurityStamp], u.[DeletedDate], u.[DeactivatedDate], u.[LastPasswordChangeDate],
            u.[LastSignInDate], u.[PreviousSignInDate], u.[RequirePasswordChange], u.[RoleId],
            u.[UserAreaCode], u.[IsSystemAccount], u.[AccountVerifiedDate], u.[CreateDate], u.[CreatorId]
        FROM [{{schema}}].[User] AS u
        WHERE u.[DeletedDate] IS NULL
          AND u.[IsSystemAccount] = 0
          AND u.[UserId] = #{Id}
    </select>
</mapper>
```

FILE: GetUpdateUserCommandByIdQueryMapper.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetUpdateUserCommandByIdQueryMapper {

    List<User> getUpdateUserCommandByIdQuery(@Param("Id") int Id);
}
```

FILE: GetUserDetailsByIdQueryMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.GetUserDetailsByIdQueryMapper">
    <select id="getUserDetailsByIdQuery" resultType="Cofoundry.Domain.Data.User">
        SELECT TOP(2)
            u.[UserId], u.[FirstName], u.[LastName], u.[DisplayName], u.[Email], u.[UniqueEmail],
            u.[Username], u.[UniqueUsername], u.[EmailDomainId], u.[Password], u.[PasswordHashVersion],
            u.[SecurityStamp], u.[DeletedDate], u.[DeactivatedDate], u.[LastPasswordChangeDate],
            u.[LastSignInDate], u.[PreviousSignInDate], u.[RequirePasswordChange], u.[RoleId],
            u.[UserAreaCode], u.[IsSystemAccount], u.[AccountVerifiedDate], u.[CreateDate], u.[CreatorId],
            c.[UserId] AS [Creator.UserId],
            c.[FirstName] AS [Creator.FirstName],
            c.[LastName] AS [Creator.LastName],
            c.[DisplayName] AS [Creator.DisplayName],
            c.[Email] AS [Creator.Email],
            c.[UniqueEmail] AS [Creator.UniqueEmail],
            c.[Username] AS [Creator.Username],
            c.[UniqueUsername] AS [Creator.UniqueUsername],
            c.[EmailDomainId] AS [Creator.EmailDomainId],
            c.[Password] AS [Creator.Password],
            c.[PasswordHashVersion] AS [Creator.PasswordHashVersion],
            c.[SecurityStamp] AS [Creator.SecurityStamp],
            c.[DeletedDate] AS [Creator.DeletedDate],
            c.[DeactivatedDate] AS [Creator.DeactivatedDate],
            c.[LastPasswordChangeDate] AS [Creator.LastPasswordChangeDate],
            c.[LastSignInDate] AS [Creator.LastSignInDate],
            c.[PreviousSignInDate] AS [Creator.PreviousSignInDate],
            c.[RequirePasswordChange] AS [Creator.RequirePasswordChange],
            c.[RoleId] AS [Creator.RoleId],
            c.[UserAreaCode] AS [Creator.UserAreaCode],
            c.[IsSystemAccount] AS [Creator.IsSystemAccount],
            c.[AccountVerifiedDate] AS [Creator.AccountVerifiedDate],
            c.[CreateDate] AS [Creator.CreateDate],
            c.[CreatorId] AS [Creator.CreatorId],
            r.[RoleId] AS [Role.RoleId],
            r.[Title] AS [Role.Title],
            r.[RoleCode] AS [Role.RoleCode],
            r.[UserAreaCode] AS [Role.UserAreaCode]
        FROM [{{schema}}].[User] AS u
        LEFT JOIN [{{schema}}].[User] AS c ON c.[UserId] = u.[CreatorId]
        INNER JOIN [{{schema}}].[Role] AS r ON r.[RoleId] = u.[RoleId]
        WHERE u.[UserId] = #{UserId}
    </select>
</mapper>
```

FILE: GetUserDetailsByIdQueryMapper.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetUserDetailsByIdQueryMapper {

    List<User> getUserDetailsByIdQuery(@Param("UserId") int UserId);
}
```

FILE: GetUserMicroSummaryByEmailQueryMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.GetUserMicroSummaryByEmailQueryMapper">
    <select id="getUserMicroSummaryByEmailQuery" resultType="Cofoundry.Domain.Data.User">
        SELECT TOP(2)
            u.[UserId], u.[FirstName], u.[LastName], u.[DisplayName], u.[Email], u.[UniqueEmail],
            u.[Username], u.[UniqueUsername], u.[EmailDomainId], u.[Password], u.[PasswordHashVersion],
            u.[SecurityStamp], u.[DeletedDate], u.[DeactivatedDate], u.[LastPasswordChangeDate],
            u.[LastSignInDate], u.[PreviousSignInDate], u.[RequirePasswordChange], u.[RoleId],
            u.[UserAreaCode], u.[IsSystemAccount], u.[AccountVerifiedDate], u.[CreateDate], u.[CreatorId]
        FROM [{{schema}}].[User] AS u
        WHERE u.[UserAreaCode] = CAST(#{UserAreaCode} AS varchar(8000))
          AND u.[Email] = #{email}
    </select>
</mapper>
```

FILE: GetUserMicroSummaryByEmailQueryMapper.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetUserMicroSummaryByEmailQueryMapper {

    List<User> getUserMicroSummaryByEmailQuery(@Param("UserAreaCode") String UserAreaCode, @Param("email") String email);
}
```

FILE: GetUserMicroSummaryByIdQueryMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.GetUserMicroSummaryByIdQueryMapper">
    <select id="getUserMicroSummaryByIdQuery" resultType="Cofoundry.Domain.Data.User">
        SELECT TOP(2)
            u.[UserId], u.[FirstName], u.[LastName], u.[DisplayName], u.[Email], u.[UniqueEmail],
            u.[Username], u.[UniqueUsername], u.[EmailDomainId], u.[Password], u.[PasswordHashVersion],
            u.[SecurityStamp], u.[DeletedDate], u.[DeactivatedDate], u.[LastPasswordChangeDate],
            u.[LastSignInDate], u.[PreviousSignInDate], u.[RequirePasswordChange], u.[RoleId],
            u.[UserAreaCode], u.[IsSystemAccount], u.[AccountVerifiedDate], u.[CreateDate], u.[CreatorId]
        FROM [{{schema}}].[User] AS u
        WHERE u.[UserId] = #{UserId}
    </select>
</mapper>
```

FILE: GetUserMicroSummaryByIdQueryMapper.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetUserMicroSummaryByIdQueryMapper {

    List<User> getUserMicroSummaryByIdQuery(@Param("UserId") int UserId);
}
```

FILE: GetUserMicroSummaryByUsernameQueryMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.GetUserMicroSummaryByUsernameQueryMapper">
    <select id="getUserMicroSummaryByUsernameQuery" resultType="Cofoundry.Domain.Data.User">
        SELECT TOP(2)
            u.[UserId], u.[FirstName], u.[LastName], u.[DisplayName], u.[Email], u.[UniqueEmail],
            u.[Username], u.[UniqueUsername], u.[EmailDomainId], u.[Password], u.[PasswordHashVersion],
            u.[SecurityStamp], u.[DeletedDate], u.[DeactivatedDate], u.[LastPasswordChangeDate],
            u.[LastSignInDate], u.[PreviousSignInDate], u.[RequirePasswordChange], u.[RoleId],
            u.[UserAreaCode], u.[IsSystemAccount], u.[AccountVerifiedDate], u.[CreateDate], u.[CreatorId]
        FROM [{{schema}}].[User] AS u
        WHERE u.[UserAreaCode] = CAST(#{UserAreaCode} AS varchar(8000))
          AND u.[UniqueUsername] = #{uniqueUsername}
    </select>
</mapper>
```

FILE: GetUserMicroSummaryByUsernameQueryMapper.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetUserMicroSummaryByUsernameQueryMapper {

    List<User> getUserMicroSummaryByUsernameQuery(@Param("UserAreaCode") String UserAreaCode, @Param("uniqueUsername") String uniqueUsername);
}
```

FILE: GetUserSummaryByIdQueryMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.GetUserSummaryByIdQueryMapper">
    <select id="getUserSummaryByIdQuery" resultType="Cofoundry.Domain.Data.User">
        SELECT TOP(2)
            u.[UserId], u.[FirstName], u.[LastName], u.[DisplayName], u.[Email], u.[UniqueEmail],
            u.[Username], u.[UniqueUsername], u.[EmailDomainId], u.[Password], u.[PasswordHashVersion],
            u.[SecurityStamp], u.[DeletedDate], u.[DeactivatedDate], u.[LastPasswordChangeDate],
            u.[LastSignInDate], u.[PreviousSignInDate], u.[RequirePasswordChange], u.[RoleId],
            u.[UserAreaCode], u.[IsSystemAccount], u.[AccountVerifiedDate], u.[CreateDate], u.[CreatorId],
            r.[RoleId] AS [Role.RoleId],
            r.[Title] AS [Role.Title],
            r.[RoleCode] AS [Role.RoleCode],
            r.[UserAreaCode] AS [Role.UserAreaCode],
            c.[UserId] AS [Creator.UserId],
            c.[FirstName] AS [Creator.FirstName],
            c.[LastName] AS [Creator.LastName],
            c.[DisplayName] AS [Creator.DisplayName],
            c.[Email] AS [Creator.Email],
            c.[UniqueEmail] AS [Creator.UniqueEmail],
            c.[Username] AS [Creator.Username],
            c.[UniqueUsername] AS [Creator.UniqueUsername],
            c.[EmailDomainId] AS [Creator.EmailDomainId],
            c.[Password] AS [Creator.Password],
            c.[PasswordHashVersion] AS [Creator.PasswordHashVersion],
            c.[SecurityStamp] AS [Creator.SecurityStamp],
            c.[DeletedDate] AS [Creator.DeletedDate],
            c.[DeactivatedDate] AS [Creator.DeactivatedDate],
            c.[LastPasswordChangeDate] AS [Creator.LastPasswordChangeDate],
            c.[LastSignInDate] AS [Creator.LastSignInDate],
            c.[PreviousSignInDate] AS [Creator.PreviousSignInDate],
            c.[RequirePasswordChange] AS [Creator.RequirePasswordChange],
            c.[RoleId] AS [Creator.RoleId],
            c.[UserAreaCode] AS [Creator.UserAreaCode],
            c.[IsSystemAccount] AS [Creator.IsSystemAccount],
            c.[AccountVerifiedDate] AS [Creator.AccountVerifiedDate],
            c.[CreateDate] AS [Creator.CreateDate],
            c.[CreatorId] AS [Creator.CreatorId]
        FROM [{{schema}}].[User] AS u
        INNER JOIN [{{schema}}].[Role] AS r ON r.[RoleId] = u.[RoleId]
        LEFT JOIN [{{schema}}].[User] AS c ON c.[UserId] = u.[CreatorId]
        WHERE u.[UserId] = #{UserId}
    </select>
</mapper>
```

FILE: GetUserSummaryByIdQueryMapper.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetUserSummaryByIdQueryMapper {

    List<User> getUserSummaryByIdQuery(@Param("UserId") int UserId);
}
```

FILE: ValidateUserAccountVerificationByEmailQueryMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.ValidateUserAccountVerificationByEmailQueryMapper">
    <select id="validateUserAccountVerificationByEmailQuery" resultType="map">
        SELECT TOP(2) u.[Email] AS [Email]
        FROM [{{schema}}].[User] AS u
        WHERE u.[UserId] = #{userId}
    </select>
</mapper>
```

FILE: ValidateUserAccountVerificationByEmailQueryMapper.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface ValidateUserAccountVerificationByEmailQueryMapper {

    List<Map<String, Object>> validateUserAccountVerificationByEmailQuery(@Param("userId") int userId);
}
```

REPORT:
```json
{
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "A context block added by the interface with the user's email address (value withheld here as private); not used for the translation",
    "A system prompt of the interface with environment details (working directory, platform, shell, OS version, current date, model name) and general instructions on file handling and time estimates; not used for the translation"
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation was written from the message and from general knowledge of EF Core, MyBatis and T-SQL only.",
    "Naming: a mapper is named after the query object of the handler (handler name without 'Handler') plus 'Mapper'; where a handler holds or held several queries, the name of the source method (without 'Async') is inserted. The method has the same name in lower camel case without 'Mapper'.",
    "Parameter names are the last member name in the source expression with its original casing: query.PageId becomes PageId, query.Id becomes Id, a local variable or method argument such as id, userId, email, draft, publishStatusQueryId or versionIds keeps its name.",
    "definition.Name and definition.EntityDefinitionCode come from an in-memory repository, not from the database; they are the parameters Name and EntityDefinitionCode of the three micro summary queries and are returned as columns.",
    "The locals draft and publishStatusQueryId are captured variables, which EF Core sends as parameters, so they are parameters of the mapper methods.",
    "WorkFlowStatus is not in the input. Draft = 1 and Published = 4 are assumed from general knowledge and written as literals in the ORDER BY of GetPageDetailsByIdQuery and GetPageVersionSummariesByPageIdQuery.",
    "Queries that exist in the input only as comments, with no live code replacing them, are not translated: the regions query of GetPageRegionDetailsByPageVersionIdQueryHandler, the PagePublishStatusQueries branches of GetPageRenderDetailsByIdQueryHandler, GetPageRenderDetailsByIdRangeQueryHandler and GetPageRenderSummaryByIdQueryHandler, and the page count of GetPageTemplateDetailsByIdQueryHandler. They also depend on filter extensions that are not in the input.",
    "ToPagedResultAsync is not in the input; GetPageVersionSummariesByPageIdQuery is translated as the source method Query(int id), so it returns all rows in order, without paging and without the total count.",
    "Reference Includes are loaded in the same statement through dotted column aliases such as [Creator.UserId], which MyBatis auto-mapping resolves to nested properties.",
    "Collection Includes are loaded with a join and a resultMap in the same mapper document. Those select elements carry both resultType, as the required form asks, and resultMap, which MyBatis gives precedence; each root entity is returned once, with its collection filled.",
    "Inverse navigations that EF Core fixes up on included children (for example PageAccessRule.Page) are not set, and a navigation that is not loaded returns null instead of throwing NavigationPropertyNotInitializedException.",
    "Projections that contain whole entities (PageGroup, PageDirectory, Creator, PageBlock) are returned as maps with a nested map per entity, under the property names of the source.",
    "With callSettersOnNulls = false a NULL column is absent from a result map, and with returnInstanceForEmptyRow = false a row whose columns are all NULL is a null list element; this can occur in ValidateUserAccountVerificationByEmailQuery and GetUpdateCurrentUserCommandByIdQuery.",
    "SingleOrDefaultAsync is translated with TOP(2), as EF Core does, so that a caller can detect more than one row; it is left out of the queries that join a collection, because they filter on the primary key and return at most one root. FirstOrDefaultAsync is TOP(1), or a filter on a unique key.",
    "Id lists are expanded with foreach after a leading NULL in the IN list, so that an empty list returns no rows; a list must stay within the limit of 2100 parameters of SQL Server. A null list is not supported.",
    "UserAreaCode parameters are cast to varchar because the EF Core model maps the column as non-Unicode char(3) while the JDBC driver sends nvarchar.",
    "Parameters compared with = are taken to be non-null, as the handlers return before the query runs when email or uniqueUsername is null.",
    "Queries with a collection Include are also ordered by the root key and the child key, which EF Core does in part; the orderings of the source come first.",
    "User.IsSystemAccount and PageDirectory.AccessRuleViolationActionId are non-nullable in C# while their columns allow NULL; they are Boolean and Integer in Java, so a NULL stays visible where EF Core would throw. PageVersion.MetaDescription and UserArea.Name likewise may be null.",
    "datetime2 columns are java.time.LocalDateTime in the domain classes; the UTC kind that IsUtc() sets has no counterpart. In map results they are java.sql.Timestamp.",
    "Boolean properties have getX/setX accessors (for example getIsActive), so that the MyBatis property name matches the column name.",
    "The helper methods of the entities (GetId, GetVersionBlockId, IsEnabled, CanSignIn, IsCustomEntityTemplate, GetUniqueCode, GetRequiredUniqueCode, IsAnonymousRole, IsSuperAdminRole) and the interfaces they implement are left out, since the form asks only for fields with getters and setters.",
    "The DbContext and the Map classes have no file of their own in MyBatis; their table names, schema and renamed columns (ImageCropAnchorLocationId as DefaultAnchorLocation, ParentPageGroupId as ParentGroupId) are carried in the SQL. Entities that no query reads have only a domain class.",
    "Caching, permission checks, password verification, logging and mapping to view models in the handlers are not data access and are not translated."
  ]
}
```