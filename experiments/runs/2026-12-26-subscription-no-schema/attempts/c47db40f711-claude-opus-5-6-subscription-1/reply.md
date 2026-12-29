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
    private int accessRuleViolationActionId;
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

FILE: AuthenticateUserCredentialsQueryHandlerMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.AuthenticateUserCredentialsQueryHandlerMapper">
    <select id="getUserAsync" resultType="Cofoundry.Domain.Data.User">
        SELECT TOP (1)
            [u].[UserId], [u].[FirstName], [u].[LastName], [u].[DisplayName], [u].[Email], [u].[UniqueEmail],
            [u].[Username], [u].[UniqueUsername], [u].[EmailDomainId], [u].[Password], [u].[PasswordHashVersion],
            [u].[SecurityStamp], [u].[DeletedDate], [u].[DeactivatedDate], [u].[LastPasswordChangeDate],
            [u].[LastSignInDate], [u].[PreviousSignInDate], [u].[RequirePasswordChange], [u].[RoleId],
            [u].[UserAreaCode], [u].[IsSystemAccount], [u].[AccountVerifiedDate], [u].[CreateDate], [u].[CreatorId]
        FROM [{{schema}}].[User] AS [u]
        WHERE [u].[UserAreaCode] = CAST(#{userAreaCode} AS varchar(8000))
          AND [u].[IsSystemAccount] = CAST(0 AS bit)
          AND [u].[DeletedDate] IS NULL
          AND [u].[DeactivatedDate] IS NULL
          AND [u].[UniqueUsername] = #{uniqueUsername}
    </select>
</mapper>
```

FILE: AuthenticateUserCredentialsQueryHandlerMapper.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface AuthenticateUserCredentialsQueryHandlerMapper {
    List<User> getUserAsync(@Param("userAreaCode") String userAreaCode, @Param("uniqueUsername") String uniqueUsername);
}
```

FILE: GetAllActiveLocalesQueryHandlerMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.GetAllActiveLocalesQueryHandlerMapper">
    <select id="getAllLocales" resultType="Cofoundry.Domain.Data.Locale">
        SELECT
            [l].[LocaleId], [l].[ParentLocaleId], [l].[IETFLanguageTag], [l].[LocaleName], [l].[IsActive]
        FROM [{{schema}}].[Locale] AS [l]
        WHERE [l].[IsActive] = CAST(1 AS bit)
        ORDER BY [l].[LocaleName]
    </select>
</mapper>
```

FILE: GetAllActiveLocalesQueryHandlerMapper.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.List;

public interface GetAllActiveLocalesQueryHandlerMapper {
    List<Locale> getAllLocales();
}
```

FILE: GetAllPageBlockTypeSummariesQueryHandlerMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.GetAllPageBlockTypeSummariesQueryHandlerMapper">
    <select id="query" resultType="Cofoundry.Domain.Data.PageBlockType">
        SELECT
            [p].[PageBlockTypeId], [p].[Name], [p].[Description], [p].[FileName], [p].[IsArchived],
            [p].[CreateDate], [p].[UpdateDate]
        FROM [{{schema}}].[PageBlockType] AS [p]
        WHERE [p].[IsArchived] = CAST(0 AS bit)
        ORDER BY [p].[Name], [p].[PageBlockTypeId]
    </select>
</mapper>
```

FILE: GetAllPageBlockTypeSummariesQueryHandlerMapper.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.List;

public interface GetAllPageBlockTypeSummariesQueryHandlerMapper {
    List<PageBlockType> query();
}
```

FILE: GetAllPageDirectoryRoutesQueryHandlerMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.GetAllPageDirectoryRoutesQueryHandlerMapper">
    <select id="executeAsync" resultType="Cofoundry.Domain.Data.PageDirectory">
        SELECT
            [p].[PageDirectoryId], [p].[ParentPageDirectoryId], [p].[Name], [p].[UrlPath],
            [p].[AccessRuleViolationActionId], [p].[UserAreaCodeForSignInRedirect], [p].[CreateDate], [p].[CreatorId]
        FROM [{{schema}}].[PageDirectory] AS [p]
        ORDER BY [p].[PageDirectoryId]
    </select>
</mapper>
```

FILE: GetAllPageDirectoryRoutesQueryHandlerMapper.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.List;

public interface GetAllPageDirectoryRoutesQueryHandlerMapper {
    List<PageDirectory> executeAsync();
}
```

FILE: GetAllPageGroupMicroSummariesQueryHandlerMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.GetAllPageGroupMicroSummariesQueryHandlerMapper">
    <select id="executeAsync" resultType="map">
        SELECT
            [p].[GroupName] AS [Name],
            [p].[PageGroupId] AS [PageGroupId],
            [p].[ParentPageGroupId] AS [ParentGroupId]
        FROM [{{schema}}].[PageGroup] AS [p]
        ORDER BY [p].[GroupName]
    </select>
</mapper>
```

FILE: GetAllPageGroupMicroSummariesQueryHandlerMapper.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.List;
import java.util.Map;

public interface GetAllPageGroupMicroSummariesQueryHandlerMapper {
    List<Map<String, Object>> executeAsync();
}
```

FILE: GetAllPageGroupSummariesQueryHandlerMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.GetAllPageGroupSummariesQueryHandlerMapper">
    <select id="executeAsync" resultType="map">
        SELECT
            [p].[PageGroupId] AS [PageGroupId],
            [p].[GroupName] AS [GroupName],
            [p].[ParentPageGroupId] AS [ParentGroupId],
            [p].[CreateDate] AS [CreateDate],
            [p].[CreatorId] AS [CreatorId],
            [u].[UserId] AS [CreatorUserId],
            [u].[FirstName] AS [CreatorFirstName],
            [u].[LastName] AS [CreatorLastName],
            [u].[DisplayName] AS [CreatorDisplayName],
            [u].[Email] AS [CreatorEmail],
            [u].[UniqueEmail] AS [CreatorUniqueEmail],
            [u].[Username] AS [CreatorUsername],
            [u].[UniqueUsername] AS [CreatorUniqueUsername],
            [u].[EmailDomainId] AS [CreatorEmailDomainId],
            [u].[Password] AS [CreatorPassword],
            [u].[PasswordHashVersion] AS [CreatorPasswordHashVersion],
            [u].[SecurityStamp] AS [CreatorSecurityStamp],
            [u].[DeletedDate] AS [CreatorDeletedDate],
            [u].[DeactivatedDate] AS [CreatorDeactivatedDate],
            [u].[LastPasswordChangeDate] AS [CreatorLastPasswordChangeDate],
            [u].[LastSignInDate] AS [CreatorLastSignInDate],
            [u].[PreviousSignInDate] AS [CreatorPreviousSignInDate],
            [u].[RequirePasswordChange] AS [CreatorRequirePasswordChange],
            [u].[RoleId] AS [CreatorRoleId],
            [u].[UserAreaCode] AS [CreatorUserAreaCode],
            [u].[IsSystemAccount] AS [CreatorIsSystemAccount],
            [u].[AccountVerifiedDate] AS [CreatorAccountVerifiedDate],
            [u].[CreateDate] AS [CreatorCreateDate],
            [u].[CreatorId] AS [CreatorCreatorId],
            (
                SELECT COUNT(*)
                FROM [{{schema}}].[PageGroupItem] AS [i]
                WHERE [i].[PageGroupId] = [p].[PageGroupId]
            ) AS [NumPages]
        FROM [{{schema}}].[PageGroup] AS [p]
        INNER JOIN [{{schema}}].[User] AS [u] ON [u].[UserId] = [p].[CreatorId]
        ORDER BY [p].[GroupName]
    </select>
</mapper>
```

FILE: GetAllPageGroupSummariesQueryHandlerMapper.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.List;
import java.util.Map;

public interface GetAllPageGroupSummariesQueryHandlerMapper {
    List<Map<String, Object>> executeAsync();
}
```

FILE: GetAllPageTemplateMicroSummariesQueryHandlerMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.GetAllPageTemplateMicroSummariesQueryHandlerMapper">
    <select id="executeAsync" resultType="Cofoundry.Domain.Data.PageTemplate">
        SELECT
            [p].[PageTemplateId], [p].[PageTypeId], [p].[FileName], [p].[FullPath], [p].[Name], [p].[Description],
            [p].[CustomEntityDefinitionCode], [p].[CustomEntityModelType], [p].[IsArchived],
            [p].[CreateDate], [p].[UpdateDate]
        FROM [{{schema}}].[PageTemplate] AS [p]
        WHERE [p].[IsArchived] = CAST(0 AS bit)
        ORDER BY [p].[FileName]
    </select>
</mapper>
```

FILE: GetAllPageTemplateMicroSummariesQueryHandlerMapper.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.List;

public interface GetAllPageTemplateMicroSummariesQueryHandlerMapper {
    List<PageTemplate> executeAsync();
}
```

FILE: GetPageAccessRuleSetDetailsByPageIdQueryHandlerExecuteAsyncMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.GetPageAccessRuleSetDetailsByPageIdQueryHandlerExecuteAsyncMapper">
    <select id="executeAsync" resultType="Cofoundry.Domain.Data.Page">
        SELECT TOP (2)
            [p].[PageId], [p].[PageDirectoryId], [p].[LocaleId], [p].[UrlPath], [p].[PageTypeId],
            [p].[CustomEntityDefinitionCode], [p].[PublishStatusCode], [p].[PublishDate], [p].[LastPublishDate],
            [p].[AccessRuleViolationActionId], [p].[UserAreaCodeForSignInRedirect], [p].[CreateDate], [p].[CreatorId]
        FROM [{{schema}}].[Page] AS [p]
        WHERE [p].[PageId] = #{pageId}
    </select>
</mapper>
```

FILE: GetPageAccessRuleSetDetailsByPageIdQueryHandlerExecuteAsyncMapper.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageAccessRuleSetDetailsByPageIdQueryHandlerExecuteAsyncMapper {
    List<Page> executeAsync(@Param("pageId") int pageId);
}
```

FILE: GetPageAccessRuleSetDetailsByPageIdQueryHandlerMapInheritedRulesMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.GetPageAccessRuleSetDetailsByPageIdQueryHandlerMapInheritedRulesMapper">
    <select id="mapInheritedRules" resultType="Cofoundry.Domain.Data.PageDirectoryClosure">
        SELECT
            [c].[AncestorPageDirectoryId], [c].[DescendantPageDirectoryId], [c].[Distance]
        FROM [{{schema}}].[PageDirectoryClosure] AS [c]
        INNER JOIN [{{schema}}].[PageDirectory] AS [a] ON [a].[PageDirectoryId] = [c].[AncestorPageDirectoryId]
        WHERE [c].[DescendantPageDirectoryId] = #{pageDirectoryId}
          AND EXISTS (
              SELECT 1
              FROM [{{schema}}].[PageDirectoryAccessRule] AS [r]
              WHERE [r].[PageDirectoryId] = [c].[AncestorPageDirectoryId]
          )
        ORDER BY [c].[Distance] DESC, [c].[AncestorPageDirectoryId], [c].[DescendantPageDirectoryId]
    </select>
</mapper>
```

FILE: GetPageAccessRuleSetDetailsByPageIdQueryHandlerMapInheritedRulesMapper.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageAccessRuleSetDetailsByPageIdQueryHandlerMapInheritedRulesMapper {
    List<PageDirectoryClosure> mapInheritedRules(@Param("pageDirectoryId") int pageDirectoryId);
}
```

FILE: GetPageDetailsByIdQueryHandlerMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.GetPageDetailsByIdQueryHandlerMapper">
    <select id="getPageVersionByIdAsync" resultType="Cofoundry.Domain.Data.PageVersion">
        SELECT TOP (1)
            [v].[PageVersionId], [v].[PageId], [v].[PageTemplateId], [v].[DisplayVersion], [v].[Title],
            [v].[MetaDescription], [v].[WorkFlowStatusId], [v].[ExcludeFromSitemap], [v].[OpenGraphTitle],
            [v].[OpenGraphDescription], [v].[OpenGraphImageId], [v].[CreateDate], [v].[CreatorId]
        FROM [{{schema}}].[PageVersion] AS [v]
        INNER JOIN [{{schema}}].[PageTemplate] AS [t] ON [t].[PageTemplateId] = [v].[PageTemplateId]
        INNER JOIN [{{schema}}].[User] AS [u] ON [u].[UserId] = [v].[CreatorId]
        INNER JOIN [{{schema}}].[Page] AS [p] ON [p].[PageId] = [v].[PageId]
        INNER JOIN [{{schema}}].[User] AS [pu] ON [pu].[UserId] = [p].[CreatorId]
        WHERE [t].[IsArchived] = CAST(0 AS bit)
          AND [v].[PageId] = #{id}
        ORDER BY
            CASE WHEN [v].[WorkFlowStatusId] = 1 THEN 1 ELSE 0 END DESC,
            CASE WHEN [v].[WorkFlowStatusId] = 4 THEN 1 ELSE 0 END DESC,
            [v].[CreateDate] DESC
    </select>
</mapper>
```

FILE: GetPageDetailsByIdQueryHandlerMapper.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageDetailsByIdQueryHandlerMapper {
    List<PageVersion> getPageVersionByIdAsync(@Param("id") int id);
}
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandlerExecuteAsyncMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandlerExecuteAsyncMapper">
    <select id="executeAsync" resultType="Cofoundry.Domain.Data.PageDirectory">
        SELECT TOP (2)
            [p].[PageDirectoryId], [p].[ParentPageDirectoryId], [p].[Name], [p].[UrlPath],
            [p].[AccessRuleViolationActionId], [p].[UserAreaCodeForSignInRedirect], [p].[CreateDate], [p].[CreatorId]
        FROM [{{schema}}].[PageDirectory] AS [p]
        WHERE [p].[PageDirectoryId] = #{pageDirectoryId}
    </select>
</mapper>
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandlerExecuteAsyncMapper.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandlerExecuteAsyncMapper {
    List<PageDirectory> executeAsync(@Param("pageDirectoryId") int pageDirectoryId);
}
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandlerMapInheritedRulesMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandlerMapInheritedRulesMapper">
    <select id="mapInheritedRules" resultType="Cofoundry.Domain.Data.PageDirectoryClosure">
        SELECT
            [c].[AncestorPageDirectoryId], [c].[DescendantPageDirectoryId], [c].[Distance]
        FROM [{{schema}}].[PageDirectoryClosure] AS [c]
        INNER JOIN [{{schema}}].[PageDirectory] AS [a] ON [a].[PageDirectoryId] = [c].[AncestorPageDirectoryId]
        WHERE [c].[DescendantPageDirectoryId] = #{pageDirectoryId}
          AND [c].[AncestorPageDirectoryId] != [c].[DescendantPageDirectoryId]
          AND EXISTS (
              SELECT 1
              FROM [{{schema}}].[PageDirectoryAccessRule] AS [r]
              WHERE [r].[PageDirectoryId] = [c].[AncestorPageDirectoryId]
          )
        ORDER BY [c].[Distance] DESC, [c].[AncestorPageDirectoryId], [c].[DescendantPageDirectoryId]
    </select>
</mapper>
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandlerMapInheritedRulesMapper.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandlerMapInheritedRulesMapper {
    List<PageDirectoryClosure> mapInheritedRules(@Param("pageDirectoryId") int pageDirectoryId);
}
```

FILE: GetPageDirectoryEntityMicroSummariesByIdRangeQueryHandlerMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.GetPageDirectoryEntityMicroSummariesByIdRangeQueryHandlerMapper">
    <select id="executeAsync" resultType="map">
        SELECT
            [p].[PageDirectoryId] AS [RootEntityId],
            COALESCE([p].[Name], [p].[UrlPath]) AS [RootEntityTitle],
            #{entityDefinitionName} AS [EntityDefinitionName],
            #{entityDefinitionCode} AS [EntityDefinitionCode]
        FROM [{{schema}}].[PageDirectory] AS [p]
        WHERE
        <choose>
            <when test="pageDirectoryIds != null and pageDirectoryIds.size > 0">
                [p].[PageDirectoryId] IN
                <foreach collection="pageDirectoryIds" item="pageDirectoryId" open="(" separator=", " close=")">#{pageDirectoryId}</foreach>
            </when>
            <otherwise>1 = 0</otherwise>
        </choose>
    </select>
</mapper>
```

FILE: GetPageDirectoryEntityMicroSummariesByIdRangeQueryHandlerMapper.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface GetPageDirectoryEntityMicroSummariesByIdRangeQueryHandlerMapper {
    List<Map<String, Object>> executeAsync(
        @Param("pageDirectoryIds") List<Integer> pageDirectoryIds,
        @Param("entityDefinitionName") String entityDefinitionName,
        @Param("entityDefinitionCode") String entityDefinitionCode);
}
```

FILE: GetPageDirectoryTreeQueryHandlerMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.GetPageDirectoryTreeQueryHandlerMapper">
    <select id="executeAsync" resultType="map">
        SELECT
            [u].[UserId] AS [CreatorUserId],
            [u].[FirstName] AS [CreatorFirstName],
            [u].[LastName] AS [CreatorLastName],
            [u].[DisplayName] AS [CreatorDisplayName],
            [u].[Email] AS [CreatorEmail],
            [u].[UniqueEmail] AS [CreatorUniqueEmail],
            [u].[Username] AS [CreatorUsername],
            [u].[UniqueUsername] AS [CreatorUniqueUsername],
            [u].[EmailDomainId] AS [CreatorEmailDomainId],
            [u].[Password] AS [CreatorPassword],
            [u].[PasswordHashVersion] AS [CreatorPasswordHashVersion],
            [u].[SecurityStamp] AS [CreatorSecurityStamp],
            [u].[DeletedDate] AS [CreatorDeletedDate],
            [u].[DeactivatedDate] AS [CreatorDeactivatedDate],
            [u].[LastPasswordChangeDate] AS [CreatorLastPasswordChangeDate],
            [u].[LastSignInDate] AS [CreatorLastSignInDate],
            [u].[PreviousSignInDate] AS [CreatorPreviousSignInDate],
            [u].[RequirePasswordChange] AS [CreatorRequirePasswordChange],
            [u].[RoleId] AS [CreatorRoleId],
            [u].[UserAreaCode] AS [CreatorUserAreaCode],
            [u].[IsSystemAccount] AS [CreatorIsSystemAccount],
            [u].[AccountVerifiedDate] AS [CreatorAccountVerifiedDate],
            [u].[CreateDate] AS [CreatorCreateDate],
            [u].[CreatorId] AS [CreatorCreatorId],
            [d].[PageDirectoryId] AS [PageDirectoryId],
            [d].[ParentPageDirectoryId] AS [ParentPageDirectoryId],
            [d].[Name] AS [Name],
            [d].[UrlPath] AS [UrlPath],
            [d].[AccessRuleViolationActionId] AS [AccessRuleViolationActionId],
            [d].[UserAreaCodeForSignInRedirect] AS [UserAreaCodeForSignInRedirect],
            [d].[CreateDate] AS [CreateDate],
            [d].[CreatorId] AS [CreatorId],
            (
                SELECT COUNT(*)
                FROM [{{schema}}].[Page] AS [p]
                WHERE [p].[PageDirectoryId] = [d].[PageDirectoryId]
            ) AS [NumPages]
        FROM [{{schema}}].[PageDirectory] AS [d]
        INNER JOIN [{{schema}}].[User] AS [u] ON [u].[UserId] = [d].[CreatorId]
    </select>
</mapper>
```

FILE: GetPageDirectoryTreeQueryHandlerMapper.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.List;
import java.util.Map;

public interface GetPageDirectoryTreeQueryHandlerMapper {
    List<Map<String, Object>> executeAsync();
}
```

FILE: GetPageRegionDetailsByPageVersionIdQueryHandlerMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.GetPageRegionDetailsByPageVersionIdQueryHandlerMapper">
    <select id="getPageVersionBlocksAsync" resultType="Cofoundry.Domain.Data.PageVersionBlock">
        SELECT
            [b].[PageVersionBlockId], [b].[PageVersionId], [b].[PageTemplateRegionId], [b].[PageBlockTypeId],
            [b].[SerializedData], [b].[Ordering], [b].[PageBlockTypeTemplateId], [b].[CreateDate], [b].[CreatorId],
            [b].[UpdateDate]
        FROM [{{schema}}].[PageVersionBlock] AS [b]
        INNER JOIN [{{schema}}].[PageBlockType] AS [t] ON [t].[PageBlockTypeId] = [b].[PageBlockTypeId]
        WHERE [t].[IsArchived] = CAST(0 AS bit)
          AND [b].[PageVersionId] = #{pageVersionId}
    </select>
</mapper>
```

FILE: GetPageRegionDetailsByPageVersionIdQueryHandlerMapper.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageRegionDetailsByPageVersionIdQueryHandlerMapper {
    List<PageVersionBlock> getPageVersionBlocksAsync(@Param("pageVersionId") int pageVersionId);
}
```

FILE: GetPageRenderDetailsByIdQueryHandlerQueryPageAsyncMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.GetPageRenderDetailsByIdQueryHandlerQueryPageAsyncMapper">
    <select id="queryPageAsync" resultType="Cofoundry.Domain.Data.PageVersion">
        SELECT TOP (1)
            [v].[PageVersionId], [v].[PageId], [v].[PageTemplateId], [v].[DisplayVersion], [v].[Title],
            [v].[MetaDescription], [v].[WorkFlowStatusId], [v].[ExcludeFromSitemap], [v].[OpenGraphTitle],
            [v].[OpenGraphDescription], [v].[OpenGraphImageId], [v].[CreateDate], [v].[CreatorId]
        FROM [{{schema}}].[PageVersion] AS [v]
        INNER JOIN [{{schema}}].[PageTemplate] AS [t] ON [t].[PageTemplateId] = [v].[PageTemplateId]
        INNER JOIN [{{schema}}].[Page] AS [p] ON [p].[PageId] = [v].[PageId]
        WHERE [t].[IsArchived] = CAST(0 AS bit)
          AND [v].[PageId] = #{pageId}
          AND [v].[PageVersionId] = #{pageVersionId}
    </select>
</mapper>
```

FILE: GetPageRenderDetailsByIdQueryHandlerQueryPageAsyncMapper.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageRenderDetailsByIdQueryHandlerQueryPageAsyncMapper {
    List<PageVersion> queryPageAsync(@Param("pageId") int pageId, @Param("pageVersionId") int pageVersionId);
}
```

FILE: GetPageRenderDetailsByIdQueryHandlerGetPageBlocksAsyncMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.GetPageRenderDetailsByIdQueryHandlerGetPageBlocksAsyncMapper">
    <select id="getPageBlocksAsync" resultType="Cofoundry.Domain.Data.PageVersionBlock">
        SELECT
            [b].[PageVersionBlockId], [b].[PageVersionId], [b].[PageTemplateRegionId], [b].[PageBlockTypeId],
            [b].[SerializedData], [b].[Ordering], [b].[PageBlockTypeTemplateId], [b].[CreateDate], [b].[CreatorId],
            [b].[UpdateDate]
        FROM [{{schema}}].[PageVersionBlock] AS [b]
        INNER JOIN [{{schema}}].[PageBlockType] AS [t] ON [t].[PageBlockTypeId] = [b].[PageBlockTypeId]
        WHERE [t].[IsArchived] = CAST(0 AS bit)
          AND [b].[PageVersionId] = #{pageVersionId}
    </select>
</mapper>
```

FILE: GetPageRenderDetailsByIdQueryHandlerGetPageBlocksAsyncMapper.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageRenderDetailsByIdQueryHandlerGetPageBlocksAsyncMapper {
    List<PageVersionBlock> getPageBlocksAsync(@Param("pageVersionId") int pageVersionId);
}
```

FILE: GetPageRenderDetailsByIdRangeQueryHandlerMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.GetPageRenderDetailsByIdRangeQueryHandlerMapper">
    <select id="getPageBlocksAsync" resultType="Cofoundry.Domain.Data.PageVersionBlock">
        SELECT
            [b].[PageVersionBlockId], [b].[PageVersionId], [b].[PageTemplateRegionId], [b].[PageBlockTypeId],
            [b].[SerializedData], [b].[Ordering], [b].[PageBlockTypeTemplateId], [b].[CreateDate], [b].[CreatorId],
            [b].[UpdateDate]
        FROM [{{schema}}].[PageVersionBlock] AS [b]
        INNER JOIN [{{schema}}].[PageBlockType] AS [t] ON [t].[PageBlockTypeId] = [b].[PageBlockTypeId]
        WHERE [t].[IsArchived] = CAST(0 AS bit)
          AND
        <choose>
            <when test="versionIds != null and versionIds.size > 0">
                [b].[PageVersionId] IN
                <foreach collection="versionIds" item="versionId" open="(" separator=", " close=")">#{versionId}</foreach>
            </when>
            <otherwise>1 = 0</otherwise>
        </choose>
    </select>
</mapper>
```

FILE: GetPageRenderDetailsByIdRangeQueryHandlerMapper.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageRenderDetailsByIdRangeQueryHandlerMapper {
    List<PageVersionBlock> getPageBlocksAsync(@Param("versionIds") List<Integer> versionIds);
}
```

FILE: GetPageRenderSummaryByIdQueryHandlerMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.GetPageRenderSummaryByIdQueryHandlerMapper">
    <select id="queryPageAsync" resultType="Cofoundry.Domain.Data.PageVersion">
        SELECT TOP (1)
            [v].[PageVersionId], [v].[PageId], [v].[PageTemplateId], [v].[DisplayVersion], [v].[Title],
            [v].[MetaDescription], [v].[WorkFlowStatusId], [v].[ExcludeFromSitemap], [v].[OpenGraphTitle],
            [v].[OpenGraphDescription], [v].[OpenGraphImageId], [v].[CreateDate], [v].[CreatorId]
        FROM [{{schema}}].[PageVersion] AS [v]
        INNER JOIN [{{schema}}].[PageTemplate] AS [t] ON [t].[PageTemplateId] = [v].[PageTemplateId]
        WHERE [t].[IsArchived] = CAST(0 AS bit)
          AND [v].[PageId] = #{pageId}
          AND [v].[PageVersionId] = #{pageVersionId}
    </select>
</mapper>
```

FILE: GetPageRenderSummaryByIdQueryHandlerMapper.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageRenderSummaryByIdQueryHandlerMapper {
    List<PageVersion> queryPageAsync(@Param("pageId") int pageId, @Param("pageVersionId") int pageVersionId);
}
```

FILE: GetPageRouteLookupQueryHandlerGetPagesAsyncMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.GetPageRouteLookupQueryHandlerGetPagesAsyncMapper">
    <select id="getPagesAsync" resultType="Cofoundry.Domain.Data.Page">
        SELECT
            [p].[PageId], [p].[PageDirectoryId], [p].[LocaleId], [p].[UrlPath], [p].[PageTypeId],
            [p].[CustomEntityDefinitionCode], [p].[PublishStatusCode], [p].[PublishDate], [p].[LastPublishDate],
            [p].[AccessRuleViolationActionId], [p].[UserAreaCodeForSignInRedirect], [p].[CreateDate], [p].[CreatorId]
        FROM [{{schema}}].[Page] AS [p]
        ORDER BY [p].[PageId]
    </select>
</mapper>
```

FILE: GetPageRouteLookupQueryHandlerGetPagesAsyncMapper.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.List;

public interface GetPageRouteLookupQueryHandlerGetPagesAsyncMapper {
    List<Page> getPagesAsync();
}
```

FILE: GetPageRouteLookupQueryHandlerGetPageVersionsAsyncMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.GetPageRouteLookupQueryHandlerGetPageVersionsAsyncMapper">
    <select id="getPageVersionsAsync" resultType="map">
        SELECT
            [v].[PageId] AS [PageId],
            [v].[PageVersionId] AS [PageVersionId],
            [v].[Title] AS [Title],
            [v].[WorkFlowStatusId] AS [WorkFlowStatusId],
            [v].[CreateDate] AS [CreateDate],
            [v].[ExcludeFromSitemap] AS [ExcludeFromSitemap],
            [v].[PageTemplateId] AS [PageTemplateId]
        FROM [{{schema}}].[PageVersion] AS [v]
        INNER JOIN [{{schema}}].[PageTemplate] AS [t] ON [t].[PageTemplateId] = [v].[PageTemplateId]
        WHERE [t].[IsArchived] = CAST(0 AS bit)
    </select>
</mapper>
```

FILE: GetPageRouteLookupQueryHandlerGetPageVersionsAsyncMapper.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.List;
import java.util.Map;

public interface GetPageRouteLookupQueryHandlerGetPageVersionsAsyncMapper {
    List<Map<String, Object>> getPageVersionsAsync();
}
```

FILE: GetPageRouteLookupQueryHandlerGetPageTemplatesAsyncMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.GetPageRouteLookupQueryHandlerGetPageTemplatesAsyncMapper">
    <select id="getPageTemplatesAsync" resultType="map">
        SELECT
            [t].[PageTemplateId] AS [PageTemplateId],
            CASE WHEN EXISTS (
                SELECT 1
                FROM [{{schema}}].[PageTemplateRegion] AS [r]
                WHERE [r].[PageTemplateId] = [t].[PageTemplateId]
                  AND [r].[IsCustomEntityRegion] = CAST(0 AS bit)
            ) THEN CAST(1 AS bit) ELSE CAST(0 AS bit) END AS [HasPageRegions],
            CASE WHEN EXISTS (
                SELECT 1
                FROM [{{schema}}].[PageTemplateRegion] AS [r]
                WHERE [r].[PageTemplateId] = [t].[PageTemplateId]
                  AND [r].[IsCustomEntityRegion] = CAST(1 AS bit)
            ) THEN CAST(1 AS bit) ELSE CAST(0 AS bit) END AS [HasCustomEntityRegions]
        FROM [{{schema}}].[PageTemplate] AS [t]
        WHERE [t].[IsArchived] = CAST(0 AS bit)
    </select>
</mapper>
```

FILE: GetPageRouteLookupQueryHandlerGetPageTemplatesAsyncMapper.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.List;
import java.util.Map;

public interface GetPageRouteLookupQueryHandlerGetPageTemplatesAsyncMapper {
    List<Map<String, Object>> getPageTemplatesAsync();
}
```

FILE: GetPageRouteLookupQueryHandlerGetAccessRulesAsyncMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.GetPageRouteLookupQueryHandlerGetAccessRulesAsyncMapper">
    <select id="getAccessRulesAsync" resultType="Cofoundry.Domain.Data.PageAccessRule">
        SELECT
            [r].[PageAccessRuleId], [r].[PageId], [r].[UserAreaCode], [r].[RoleId], [r].[CreateDate], [r].[CreatorId]
        FROM [{{schema}}].[PageAccessRule] AS [r]
        ORDER BY [r].[UserAreaCode], [r].[RoleId]
    </select>
</mapper>
```

FILE: GetPageRouteLookupQueryHandlerGetAccessRulesAsyncMapper.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.List;

public interface GetPageRouteLookupQueryHandlerGetAccessRulesAsyncMapper {
    List<PageAccessRule> getAccessRulesAsync();
}
```

FILE: GetPageSummariesByIdRangeQueryHandlerMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.GetPageSummariesByIdRangeQueryHandlerMapper">
    <select id="queryPages" resultType="Cofoundry.Domain.Data.Page">
        SELECT
            [p].[PageId], [p].[PageDirectoryId], [p].[LocaleId], [p].[UrlPath], [p].[PageTypeId],
            [p].[CustomEntityDefinitionCode], [p].[PublishStatusCode], [p].[PublishDate], [p].[LastPublishDate],
            [p].[AccessRuleViolationActionId], [p].[UserAreaCodeForSignInRedirect], [p].[CreateDate], [p].[CreatorId]
        FROM [{{schema}}].[PagePublishStatusQuery] AS [q]
        INNER JOIN [{{schema}}].[PageVersion] AS [v] ON [v].[PageVersionId] = [q].[PageVersionId]
        INNER JOIN [{{schema}}].[PageTemplate] AS [t] ON [t].[PageTemplateId] = [v].[PageTemplateId]
        INNER JOIN [{{schema}}].[Page] AS [p] ON [p].[PageId] = [q].[PageId]
        INNER JOIN [{{schema}}].[User] AS [u] ON [u].[UserId] = [p].[CreatorId]
        WHERE [q].[PublishStatusQueryId] = #{publishStatusQueryId}
          AND [t].[IsArchived] = CAST(0 AS bit)
          AND
        <choose>
            <when test="pageIds != null and pageIds.size > 0">
                [q].[PageId] IN
                <foreach collection="pageIds" item="pageId" open="(" separator=", " close=")">#{pageId}</foreach>
            </when>
            <otherwise>1 = 0</otherwise>
        </choose>
    </select>
</mapper>
```

FILE: GetPageSummariesByIdRangeQueryHandlerMapper.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageSummariesByIdRangeQueryHandlerMapper {
    List<Page> queryPages(
        @Param("publishStatusQueryId") short publishStatusQueryId,
        @Param("pageIds") List<Integer> pageIds);
}
```

FILE: GetPageTemplateDetailsByIdQueryHandlerMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.GetPageTemplateDetailsByIdQueryHandlerMapper">
    <select id="executeAsync" resultType="Cofoundry.Domain.Data.PageTemplate">
        SELECT TOP (2)
            [p].[PageTemplateId], [p].[PageTypeId], [p].[FileName], [p].[FullPath], [p].[Name], [p].[Description],
            [p].[CustomEntityDefinitionCode], [p].[CustomEntityModelType], [p].[IsArchived],
            [p].[CreateDate], [p].[UpdateDate]
        FROM [{{schema}}].[PageTemplate] AS [p]
        WHERE [p].[PageTemplateId] = #{pageTemplateId}
    </select>
</mapper>
```

FILE: GetPageTemplateDetailsByIdQueryHandlerMapper.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageTemplateDetailsByIdQueryHandlerMapper {
    List<PageTemplate> executeAsync(@Param("pageTemplateId") int pageTemplateId);
}
```

FILE: GetPageVersionBlockEntityMicroSummariesByIdRangeQueryHandlerMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.GetPageVersionBlockEntityMicroSummariesByIdRangeQueryHandlerMapper">
    <select id="executeAsync" resultType="map">
        SELECT
            [b].[PageVersionBlockId] AS [ChildEntityId],
            [v].[PageId] AS [RootEntityId],
            [v].[Title] AS [RootEntityTitle],
            #{entityDefinitionCode} AS [EntityDefinitionCode],
            #{entityDefinitionName} AS [EntityDefinitionName],
            CASE WHEN NOT EXISTS (
                SELECT 1
                FROM [{{schema}}].[PagePublishStatusQuery] AS [q]
                WHERE [q].[PageVersionId] = [v].[PageVersionId]
            ) THEN CAST(1 AS bit) ELSE CAST(0 AS bit) END AS [IsPreviousVersion]
        FROM [{{schema}}].[PageVersionBlock] AS [b]
        INNER JOIN [{{schema}}].[PageBlockType] AS [t] ON [t].[PageBlockTypeId] = [b].[PageBlockTypeId]
        INNER JOIN [{{schema}}].[PageVersion] AS [v] ON [v].[PageVersionId] = [b].[PageVersionId]
        WHERE [t].[IsArchived] = CAST(0 AS bit)
          AND
        <choose>
            <when test="pageVersionBlockIds != null and pageVersionBlockIds.size > 0">
                [b].[PageVersionBlockId] IN
                <foreach collection="pageVersionBlockIds" item="pageVersionBlockId" open="(" separator=", " close=")">#{pageVersionBlockId}</foreach>
            </when>
            <otherwise>1 = 0</otherwise>
        </choose>
    </select>
</mapper>
```

FILE: GetPageVersionBlockEntityMicroSummariesByIdRangeQueryHandlerMapper.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface GetPageVersionBlockEntityMicroSummariesByIdRangeQueryHandlerMapper {
    List<Map<String, Object>> executeAsync(
        @Param("pageVersionBlockIds") List<Integer> pageVersionBlockIds,
        @Param("entityDefinitionCode") String entityDefinitionCode,
        @Param("entityDefinitionName") String entityDefinitionName);
}
```

FILE: GetPageVersionBlockRenderDetailsByIdQueryHandlerQueryBlockMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.GetPageVersionBlockRenderDetailsByIdQueryHandlerQueryBlockMapper">
    <select id="queryBlock" resultType="map">
        SELECT TOP (2)
            [b].[PageVersionBlockId] AS [PageVersionBlockId],
            [b].[PageVersionId] AS [PageVersionId],
            [b].[PageTemplateRegionId] AS [PageTemplateRegionId],
            [b].[PageBlockTypeId] AS [PageBlockTypeId],
            [b].[SerializedData] AS [SerializedData],
            [b].[Ordering] AS [Ordering],
            [b].[PageBlockTypeTemplateId] AS [PageBlockTypeTemplateId],
            [b].[CreateDate] AS [CreateDate],
            [b].[CreatorId] AS [CreatorId],
            [b].[UpdateDate] AS [UpdateDate],
            [t].[FileName] AS [BlockTypeFileName]
        FROM [{{schema}}].[PageVersionBlock] AS [b]
        INNER JOIN [{{schema}}].[PageBlockType] AS [t] ON [t].[PageBlockTypeId] = [b].[PageBlockTypeId]
        WHERE [t].[IsArchived] = CAST(0 AS bit)
          AND [b].[PageVersionBlockId] = #{pageVersionBlockId}
    </select>
</mapper>
```

FILE: GetPageVersionBlockRenderDetailsByIdQueryHandlerQueryBlockMapper.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface GetPageVersionBlockRenderDetailsByIdQueryHandlerQueryBlockMapper {
    List<Map<String, Object>> queryBlock(@Param("pageVersionBlockId") int pageVersionBlockId);
}
```

FILE: GetPageVersionBlockRenderDetailsByIdQueryHandlerGetOrderedBlockIdsMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.GetPageVersionBlockRenderDetailsByIdQueryHandlerGetOrderedBlockIdsMapper">
    <select id="getOrderedBlockIds" resultType="map">
        SELECT
            [b].[PageVersionBlockId] AS [PageVersionBlockId]
        FROM [{{schema}}].[PageVersionBlock] AS [b]
        INNER JOIN [{{schema}}].[PageBlockType] AS [t] ON [t].[PageBlockTypeId] = [b].[PageBlockTypeId]
        WHERE [t].[IsArchived] = CAST(0 AS bit)
          AND [b].[PageVersionId] = #{pageVersionId}
          AND [b].[PageTemplateRegionId] = #{pageTemplateRegionId}
        ORDER BY [b].[Ordering]
    </select>
</mapper>
```

FILE: GetPageVersionBlockRenderDetailsByIdQueryHandlerGetOrderedBlockIdsMapper.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface GetPageVersionBlockRenderDetailsByIdQueryHandlerGetOrderedBlockIdsMapper {
    List<Map<String, Object>> getOrderedBlockIds(
        @Param("pageVersionId") int pageVersionId,
        @Param("pageTemplateRegionId") int pageTemplateRegionId);
}
```

FILE: GetPageVersionEntityMicroSummariesByIdRangeQueryHandlerMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.GetPageVersionEntityMicroSummariesByIdRangeQueryHandlerMapper">
    <select id="executeAsync" resultType="map">
        SELECT
            [v].[PageVersionId] AS [ChildEntityId],
            [v].[PageId] AS [RootEntityId],
            [v].[Title] AS [RootEntityTitle],
            #{entityDefinitionCode} AS [EntityDefinitionCode],
            #{entityDefinitionName} AS [EntityDefinitionName],
            CASE WHEN NOT EXISTS (
                SELECT 1
                FROM [{{schema}}].[PagePublishStatusQuery] AS [q]
                WHERE [q].[PageVersionId] = [v].[PageVersionId]
            ) THEN CAST(1 AS bit) ELSE CAST(0 AS bit) END AS [IsPreviousVersion]
        FROM [{{schema}}].[PageVersion] AS [v]
        WHERE
        <choose>
            <when test="pageVersionIds != null and pageVersionIds.size > 0">
                [v].[PageVersionId] IN
                <foreach collection="pageVersionIds" item="pageVersionId" open="(" separator=", " close=")">#{pageVersionId}</foreach>
            </when>
            <otherwise>1 = 0</otherwise>
        </choose>
    </select>
</mapper>
```

FILE: GetPageVersionEntityMicroSummariesByIdRangeQueryHandlerMapper.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface GetPageVersionEntityMicroSummariesByIdRangeQueryHandlerMapper {
    List<Map<String, Object>> executeAsync(
        @Param("pageVersionIds") List<Integer> pageVersionIds,
        @Param("entityDefinitionCode") String entityDefinitionCode,
        @Param("entityDefinitionName") String entityDefinitionName);
}
```

FILE: GetPageVersionSummariesByPageIdQueryHandlerMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.GetPageVersionSummariesByPageIdQueryHandlerMapper">
    <select id="query" resultType="Cofoundry.Domain.Data.PageVersion">
        SELECT
            [v].[PageVersionId], [v].[PageId], [v].[PageTemplateId], [v].[DisplayVersion], [v].[Title],
            [v].[MetaDescription], [v].[WorkFlowStatusId], [v].[ExcludeFromSitemap], [v].[OpenGraphTitle],
            [v].[OpenGraphDescription], [v].[OpenGraphImageId], [v].[CreateDate], [v].[CreatorId]
        FROM [{{schema}}].[PageVersion] AS [v]
        INNER JOIN [{{schema}}].[PageTemplate] AS [t] ON [t].[PageTemplateId] = [v].[PageTemplateId]
        INNER JOIN [{{schema}}].[User] AS [u] ON [u].[UserId] = [v].[CreatorId]
        WHERE [t].[IsArchived] = CAST(0 AS bit)
          AND [v].[PageId] = #{id}
        ORDER BY
            CASE WHEN [v].[WorkFlowStatusId] = 1 THEN 1 ELSE 0 END DESC,
            [v].[CreateDate] DESC
    </select>
</mapper>
```

FILE: GetPageVersionSummariesByPageIdQueryHandlerMapper.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageVersionSummariesByPageIdQueryHandlerMapper {
    List<PageVersion> query(@Param("id") int id);
}
```

FILE: GetRoleDetailsByRoleCodeQueryHandlerMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.GetRoleDetailsByRoleCodeQueryHandlerMapper">
    <select id="getRoleCodesAsync" resultType="Cofoundry.Domain.Data.Role">
        SELECT
            [r].[RoleId], [r].[Title], [r].[RoleCode], [r].[UserAreaCode]
        FROM [{{schema}}].[Role] AS [r]
        WHERE [r].[RoleCode] IS NOT NULL
    </select>
</mapper>
```

FILE: GetRoleDetailsByRoleCodeQueryHandlerMapper.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.List;

public interface GetRoleDetailsByRoleCodeQueryHandlerMapper {
    List<Role> getRoleCodesAsync();
}
```

FILE: GetUpdateCurrentUserCommandByIdQueryHandlerMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.GetUpdateCurrentUserCommandByIdQueryHandlerMapper">
    <select id="executeAsync" resultType="map">
        SELECT TOP (2)
            [u].[Email] AS [Email],
            [u].[FirstName] AS [FirstName],
            [u].[LastName] AS [LastName]
        FROM [{{schema}}].[User] AS [u]
        WHERE [u].[IsSystemAccount] = CAST(0 AS bit)
          AND [u].[DeletedDate] IS NULL
          AND [u].[DeactivatedDate] IS NULL
          AND [u].[UserId] = #{userId}
    </select>
</mapper>
```

FILE: GetUpdateCurrentUserCommandByIdQueryHandlerMapper.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface GetUpdateCurrentUserCommandByIdQueryHandlerMapper {
    List<Map<String, Object>> executeAsync(@Param("userId") int userId);
}
```

FILE: GetUpdatePageAccessRuleSetCommandByIdQueryHandlerMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.GetUpdatePageAccessRuleSetCommandByIdQueryHandlerMapper">
    <select id="executeAsync" resultType="Cofoundry.Domain.Data.Page">
        SELECT TOP (2)
            [p].[PageId], [p].[PageDirectoryId], [p].[LocaleId], [p].[UrlPath], [p].[PageTypeId],
            [p].[CustomEntityDefinitionCode], [p].[PublishStatusCode], [p].[PublishDate], [p].[LastPublishDate],
            [p].[AccessRuleViolationActionId], [p].[UserAreaCodeForSignInRedirect], [p].[CreateDate], [p].[CreatorId]
        FROM [{{schema}}].[Page] AS [p]
        WHERE [p].[PageId] = #{id}
    </select>
</mapper>
```

FILE: GetUpdatePageAccessRuleSetCommandByIdQueryHandlerMapper.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetUpdatePageAccessRuleSetCommandByIdQueryHandlerMapper {
    List<Page> executeAsync(@Param("id") int id);
}
```

FILE: GetUpdatePageCommandByIdQueryHandlerMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.GetUpdatePageCommandByIdQueryHandlerMapper">
    <select id="executeAsync" resultType="Cofoundry.Domain.Data.Page">
        SELECT TOP (2)
            [p].[PageId], [p].[PageDirectoryId], [p].[LocaleId], [p].[UrlPath], [p].[PageTypeId],
            [p].[CustomEntityDefinitionCode], [p].[PublishStatusCode], [p].[PublishDate], [p].[LastPublishDate],
            [p].[AccessRuleViolationActionId], [p].[UserAreaCodeForSignInRedirect], [p].[CreateDate], [p].[CreatorId]
        FROM [{{schema}}].[Page] AS [p]
        WHERE [p].[PageId] = #{id}
    </select>
</mapper>
```

FILE: GetUpdatePageCommandByIdQueryHandlerMapper.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetUpdatePageCommandByIdQueryHandlerMapper {
    List<Page> executeAsync(@Param("id") int id);
}
```

FILE: GetUpdatePageDirectoryAccessRuleSetCommandByIdQueryHandlerMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.GetUpdatePageDirectoryAccessRuleSetCommandByIdQueryHandlerMapper">
    <select id="executeAsync" resultType="Cofoundry.Domain.Data.PageDirectory">
        SELECT TOP (2)
            [p].[PageDirectoryId], [p].[ParentPageDirectoryId], [p].[Name], [p].[UrlPath],
            [p].[AccessRuleViolationActionId], [p].[UserAreaCodeForSignInRedirect], [p].[CreateDate], [p].[CreatorId]
        FROM [{{schema}}].[PageDirectory] AS [p]
        WHERE [p].[PageDirectoryId] = #{id}
    </select>
</mapper>
```

FILE: GetUpdatePageDirectoryAccessRuleSetCommandByIdQueryHandlerMapper.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetUpdatePageDirectoryAccessRuleSetCommandByIdQueryHandlerMapper {
    List<PageDirectory> executeAsync(@Param("id") int id);
}
```

FILE: GetUpdatePageDirectoryCommandByIdQueryHandlerMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.GetUpdatePageDirectoryCommandByIdQueryHandlerMapper">
    <select id="executeAsync" resultType="Cofoundry.Domain.Data.PageDirectory">
        SELECT TOP (2)
            [p].[PageDirectoryId], [p].[ParentPageDirectoryId], [p].[Name], [p].[UrlPath],
            [p].[AccessRuleViolationActionId], [p].[UserAreaCodeForSignInRedirect], [p].[CreateDate], [p].[CreatorId]
        FROM [{{schema}}].[PageDirectory] AS [p]
        WHERE [p].[PageDirectoryId] = #{id}
    </select>
</mapper>
```

FILE: GetUpdatePageDirectoryCommandByIdQueryHandlerMapper.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetUpdatePageDirectoryCommandByIdQueryHandlerMapper {
    List<PageDirectory> executeAsync(@Param("id") int id);
}
```

FILE: GetUpdatePageDraftVersionCommandByIdQueryHandlerMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.GetUpdatePageDraftVersionCommandByIdQueryHandlerMapper">
    <select id="executeAsync" resultType="map">
        SELECT TOP (2)
            [v].[MetaDescription] AS [MetaDescription],
            [v].[OpenGraphDescription] AS [OpenGraphDescription],
            [v].[OpenGraphImageId] AS [OpenGraphImageId],
            [v].[OpenGraphTitle] AS [OpenGraphTitle],
            [v].[PageId] AS [PageId],
            ~[v].[ExcludeFromSitemap] AS [ShowInSiteMap],
            [v].[Title] AS [Title]
        FROM [{{schema}}].[PageVersion] AS [v]
        INNER JOIN [{{schema}}].[PageTemplate] AS [t] ON [t].[PageTemplateId] = [v].[PageTemplateId]
        WHERE [t].[IsArchived] = CAST(0 AS bit)
          AND [v].[PageId] = #{id}
          AND [v].[WorkFlowStatusId] = #{draft}
    </select>
</mapper>
```

FILE: GetUpdatePageDraftVersionCommandByIdQueryHandlerMapper.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface GetUpdatePageDraftVersionCommandByIdQueryHandlerMapper {
    List<Map<String, Object>> executeAsync(@Param("id") int id, @Param("draft") int draft);
}
```

FILE: GetUpdatePageVersionBlockCommandByIdQueryHandlerMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.GetUpdatePageVersionBlockCommandByIdQueryHandlerMapper">
    <select id="executeAsync" resultType="map">
        SELECT TOP (2)
            [b].[PageVersionBlockId] AS [PageVersionBlockId],
            [b].[PageVersionId] AS [PageVersionId],
            [b].[PageTemplateRegionId] AS [PageTemplateRegionId],
            [b].[PageBlockTypeId] AS [PageBlockTypeId],
            [b].[SerializedData] AS [SerializedData],
            [b].[Ordering] AS [Ordering],
            [b].[PageBlockTypeTemplateId] AS [PageBlockTypeTemplateId],
            [b].[CreateDate] AS [CreateDate],
            [b].[CreatorId] AS [CreatorId],
            [b].[UpdateDate] AS [UpdateDate],
            [t].[FileName] AS [BlockTypeFileName]
        FROM [{{schema}}].[PageVersionBlock] AS [b]
        INNER JOIN [{{schema}}].[PageBlockType] AS [t] ON [t].[PageBlockTypeId] = [b].[PageBlockTypeId]
        WHERE [b].[PageVersionBlockId] = #{id}
    </select>
</mapper>
```

FILE: GetUpdatePageVersionBlockCommandByIdQueryHandlerMapper.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface GetUpdatePageVersionBlockCommandByIdQueryHandlerMapper {
    List<Map<String, Object>> executeAsync(@Param("id") int id);
}
```

FILE: GetUpdateUserCommandByIdQueryHandlerMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.GetUpdateUserCommandByIdQueryHandlerMapper">
    <select id="executeAsync" resultType="Cofoundry.Domain.Data.User">
        SELECT TOP (2)
            [u].[UserId], [u].[FirstName], [u].[LastName], [u].[DisplayName], [u].[Email], [u].[UniqueEmail],
            [u].[Username], [u].[UniqueUsername], [u].[EmailDomainId], [u].[Password], [u].[PasswordHashVersion],
            [u].[SecurityStamp], [u].[DeletedDate], [u].[DeactivatedDate], [u].[LastPasswordChangeDate],
            [u].[LastSignInDate], [u].[PreviousSignInDate], [u].[RequirePasswordChange], [u].[RoleId],
            [u].[UserAreaCode], [u].[IsSystemAccount], [u].[AccountVerifiedDate], [u].[CreateDate], [u].[CreatorId]
        FROM [{{schema}}].[User] AS [u]
        WHERE [u].[DeletedDate] IS NULL
          AND [u].[IsSystemAccount] = CAST(0 AS bit)
          AND [u].[UserId] = #{id}
    </select>
</mapper>
```

FILE: GetUpdateUserCommandByIdQueryHandlerMapper.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetUpdateUserCommandByIdQueryHandlerMapper {
    List<User> executeAsync(@Param("id") int id);
}
```

FILE: GetUserDetailsByIdQueryHandlerMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.GetUserDetailsByIdQueryHandlerMapper">
    <select id="executeAsync" resultType="Cofoundry.Domain.Data.User">
        SELECT TOP (2)
            [u].[UserId], [u].[FirstName], [u].[LastName], [u].[DisplayName], [u].[Email], [u].[UniqueEmail],
            [u].[Username], [u].[UniqueUsername], [u].[EmailDomainId], [u].[Password], [u].[PasswordHashVersion],
            [u].[SecurityStamp], [u].[DeletedDate], [u].[DeactivatedDate], [u].[LastPasswordChangeDate],
            [u].[LastSignInDate], [u].[PreviousSignInDate], [u].[RequirePasswordChange], [u].[RoleId],
            [u].[UserAreaCode], [u].[IsSystemAccount], [u].[AccountVerifiedDate], [u].[CreateDate], [u].[CreatorId]
        FROM [{{schema}}].[User] AS [u]
        INNER JOIN [{{schema}}].[Role] AS [r] ON [r].[RoleId] = [u].[RoleId]
        WHERE [u].[UserId] = #{userId}
    </select>
</mapper>
```

FILE: GetUserDetailsByIdQueryHandlerMapper.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetUserDetailsByIdQueryHandlerMapper {
    List<User> executeAsync(@Param("userId") int userId);
}
```

FILE: GetUserMicroSummaryByEmailQueryHandlerMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.GetUserMicroSummaryByEmailQueryHandlerMapper">
    <select id="executeAsync" resultType="Cofoundry.Domain.Data.User">
        SELECT TOP (2)
            [u].[UserId], [u].[FirstName], [u].[LastName], [u].[DisplayName], [u].[Email], [u].[UniqueEmail],
            [u].[Username], [u].[UniqueUsername], [u].[EmailDomainId], [u].[Password], [u].[PasswordHashVersion],
            [u].[SecurityStamp], [u].[DeletedDate], [u].[DeactivatedDate], [u].[LastPasswordChangeDate],
            [u].[LastSignInDate], [u].[PreviousSignInDate], [u].[RequirePasswordChange], [u].[RoleId],
            [u].[UserAreaCode], [u].[IsSystemAccount], [u].[AccountVerifiedDate], [u].[CreateDate], [u].[CreatorId]
        FROM [{{schema}}].[User] AS [u]
        WHERE [u].[UserAreaCode] = CAST(#{userAreaCode} AS varchar(8000))
          AND [u].[Email] = #{email}
    </select>
</mapper>
```

FILE: GetUserMicroSummaryByEmailQueryHandlerMapper.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetUserMicroSummaryByEmailQueryHandlerMapper {
    List<User> executeAsync(@Param("userAreaCode") String userAreaCode, @Param("email") String email);
}
```

FILE: GetUserMicroSummaryByIdQueryHandlerMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.GetUserMicroSummaryByIdQueryHandlerMapper">
    <select id="query" resultType="Cofoundry.Domain.Data.User">
        SELECT TOP (2)
            [u].[UserId], [u].[FirstName], [u].[LastName], [u].[DisplayName], [u].[Email], [u].[UniqueEmail],
            [u].[Username], [u].[UniqueUsername], [u].[EmailDomainId], [u].[Password], [u].[PasswordHashVersion],
            [u].[SecurityStamp], [u].[DeletedDate], [u].[DeactivatedDate], [u].[LastPasswordChangeDate],
            [u].[LastSignInDate], [u].[PreviousSignInDate], [u].[RequirePasswordChange], [u].[RoleId],
            [u].[UserAreaCode], [u].[IsSystemAccount], [u].[AccountVerifiedDate], [u].[CreateDate], [u].[CreatorId]
        FROM [{{schema}}].[User] AS [u]
        WHERE [u].[UserId] = #{userId}
    </select>
</mapper>
```

FILE: GetUserMicroSummaryByIdQueryHandlerMapper.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetUserMicroSummaryByIdQueryHandlerMapper {
    List<User> query(@Param("userId") int userId);
}
```

FILE: GetUserMicroSummaryByUsernameQueryHandlerMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.GetUserMicroSummaryByUsernameQueryHandlerMapper">
    <select id="executeAsync" resultType="Cofoundry.Domain.Data.User">
        SELECT TOP (2)
            [u].[UserId], [u].[FirstName], [u].[LastName], [u].[DisplayName], [u].[Email], [u].[UniqueEmail],
            [u].[Username], [u].[UniqueUsername], [u].[EmailDomainId], [u].[Password], [u].[PasswordHashVersion],
            [u].[SecurityStamp], [u].[DeletedDate], [u].[DeactivatedDate], [u].[LastPasswordChangeDate],
            [u].[LastSignInDate], [u].[PreviousSignInDate], [u].[RequirePasswordChange], [u].[RoleId],
            [u].[UserAreaCode], [u].[IsSystemAccount], [u].[AccountVerifiedDate], [u].[CreateDate], [u].[CreatorId]
        FROM [{{schema}}].[User] AS [u]
        WHERE [u].[UserAreaCode] = CAST(#{userAreaCode} AS varchar(8000))
          AND [u].[UniqueUsername] = #{uniqueUsername}
    </select>
</mapper>
```

FILE: GetUserMicroSummaryByUsernameQueryHandlerMapper.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetUserMicroSummaryByUsernameQueryHandlerMapper {
    List<User> executeAsync(@Param("userAreaCode") String userAreaCode, @Param("uniqueUsername") String uniqueUsername);
}
```

FILE: GetUserSummaryByIdQueryHandlerMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.GetUserSummaryByIdQueryHandlerMapper">
    <select id="executeAsync" resultType="Cofoundry.Domain.Data.User">
        SELECT TOP (2)
            [u].[UserId], [u].[FirstName], [u].[LastName], [u].[DisplayName], [u].[Email], [u].[UniqueEmail],
            [u].[Username], [u].[UniqueUsername], [u].[EmailDomainId], [u].[Password], [u].[PasswordHashVersion],
            [u].[SecurityStamp], [u].[DeletedDate], [u].[DeactivatedDate], [u].[LastPasswordChangeDate],
            [u].[LastSignInDate], [u].[PreviousSignInDate], [u].[RequirePasswordChange], [u].[RoleId],
            [u].[UserAreaCode], [u].[IsSystemAccount], [u].[AccountVerifiedDate], [u].[CreateDate], [u].[CreatorId]
        FROM [{{schema}}].[User] AS [u]
        INNER JOIN [{{schema}}].[Role] AS [r] ON [r].[RoleId] = [u].[RoleId]
        WHERE [u].[UserId] = #{userId}
    </select>
</mapper>
```

FILE: GetUserSummaryByIdQueryHandlerMapper.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetUserSummaryByIdQueryHandlerMapper {
    List<User> executeAsync(@Param("userId") int userId);
}
```

FILE: ValidateUserAccountVerificationByEmailQueryHandlerMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.ValidateUserAccountVerificationByEmailQueryHandlerMapper">
    <select id="runAdditionalValidationAsync" resultType="map">
        SELECT TOP (2)
            [u].[Email] AS [Email]
        FROM [{{schema}}].[User] AS [u]
        WHERE [u].[UserId] = #{userId}
    </select>
</mapper>
```

FILE: ValidateUserAccountVerificationByEmailQueryHandlerMapper.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface ValidateUserAccountVerificationByEmailQueryHandlerMapper {
    List<Map<String, Object>> runAdditionalValidationAsync(@Param("userId") int userId);
}
```

REPORT:
```json
{
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "System prompt of the interface: agent role, general instructions, and environment details (working directory, operating system, shells, model name, current date). Not used for the translation.",
    "An automatically attached reminder containing the user's e-mail address. Ignored."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation was written from the message and from general knowledge only.",
    "Package: all classes and mapper interfaces are in Cofoundry.Domain.Data, the namespace of the entities, although the query handlers are in Cofoundry.Domain.Internal or Cofoundry.Domain.",
    "Naming: a mapper is named <HandlerClass>Mapper, or <HandlerClass><SourceMethod>Mapper where one handler holds several queries. The statement id is the source method that holds the query, in lower camel case.",
    "Include/ThenInclude: the required form is one select per query with resultType, so only the rows of the root entity are returned. Navigation properties exist in the classes but are not populated (references stay null, collections stay empty). Required references that EF Core would inner join are still joined, so the row set is the same.",
    "Queries that are commented out in the input (the FilterActive/FilterByStatus/FilterByPageId variants, the region query of GetPageRegionDetailsByPageVersionId, the publish-status branches of the render queries, the page count of GetPageTemplateDetailsById) are not code and were not translated. No replacement was invented.",
    "GetPageVersionSummariesByPageId: ToPagedResultAsync is not part of the input. Query(int id) is translated without paging and without the total count; the mapper returns all matching versions in the source order.",
    "WorkFlowStatus is not part of the input. Its values are taken from my knowledge of Cofoundry: Draft = 1, Published = 4. They appear as literals in the ORDER BY of GetPageDetailsById and (Draft only) GetPageVersionSummariesByPageId.",
    "Captured local variables are treated as query parameters: publishStatusQueryId (the source passes PublishStatusQuery.Latest, which I believe is 1) and draft (the source passes WorkFlowStatus.Draft, 1). The caller supplies these values.",
    "Members used as parameters carry the member name in lower camel case: query.PageId is pageId, query.Id is id, dbPage.PageDirectoryId is pageDirectoryId. definition.Name and definition.EntityDefinitionCode, which the source only copies into the projection, are the parameters entityDefinitionName and entityDefinitionCode.",
    "SingleOrDefault is written as TOP (2) and FirstOrDefault as TOP (1), as EF Core does. The exception for more than one row is left to the caller, because every method returns a list.",
    "ToDictionaryAsync and the client-side grouping, ordering and mapping are not translated; the mapper returns the rows that feed them. GetRoleCodesAsync therefore returns whole Role rows, as the EF Core query loads them.",
    "Projections that hold a whole entity are returned as a flat map: the columns of the main entity under their property names, the columns of the creator with the prefix Creator (for example CreatorUserId, CreatorCreatorId), then the computed columns.",
    "With callSettersOnNulls = false a NULL column has no key in a result map, and with returnInstanceForEmptyRow = false a row whose columns are all NULL is a null element of the list. This can occur in GetUpdateCurrentUserCommandById and ValidateUserAccountVerificationByEmail.",
    "ID lists are java.util.List<Integer>, expanded with foreach. An empty or null list returns no rows. Lists beyond the SQL Server limit of 2100 parameters per statement are not supported.",
    "userAreaCode is cast to varchar(8000), because the column is char(3) while the driver sends Unicode strings; this keeps the non-Unicode comparison of EF Core and does not truncate longer values.",
    "String parameters are expected to be non-null, as the guards in the source handlers ensure for email and uniqueUsername.",
    "Where EF Core appends key columns to the ordering because of an included collection, the same key columns were added to ORDER BY for queries that can return several rows.",
    "Renamed columns: PageGroup.ParentGroupId is column ParentPageGroupId and is aliased in the SQL. ImageAsset.DefaultAnchorLocation is column ImageCropAnchorLocationId, but no translated query reads ImageAsset, so that mapping appears in no statement.",
    "The table name of each entity is its class name, and columns without explicit configuration have the property name. The table mappings appear only in the SQL texts; entities that no query reads are supplied as classes only.",
    "The audit mapping helpers, IsUtc, IsCharType, DbConstants, SettingMap and RewriteRuleMap are not in the input. They are assumed to change no column name of the given entities. The DbContext itself has no MyBatis counterpart.",
    "DateTime is mapped to java.time.LocalDateTime without a zone; the UTC kind that IsUtc sets has no counterpart. bool properties keep their full name, for example isActive with getIsActive and setIsActive.",
    "Methods of the entities that are not properties (GetId, IsEnabled, CanSignIn, GetUniqueCode and similar) and string default values were left out, because the domain classes are to hold only fields, getters and setters."
  ]
}
```